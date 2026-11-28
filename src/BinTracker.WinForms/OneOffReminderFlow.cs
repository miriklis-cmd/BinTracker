using BinTracker.Core;
using BinTracker.Services;

namespace BinTracker.WinForms;

internal enum OneOffReminderOutcome
{
    StoppedBeforePlanning,
    NoEligibleChannel,
    Cancelled,
    Confirmed,
    ReviewChanged
}

internal interface IOneOffReminderInteraction
{
    CommunicationRecordIdentity? Review(
        IWin32Window? owner,
        IReadOnlyList<CommunicationPreview> previews);

    void ShowNoEligibleChannel(IWin32Window? owner, CommunicationRunDetail detail);
    void ShowReviewChanged(IWin32Window? owner);
    void ShowConfirmed(IWin32Window? owner, CommunicationPreview preview);
}

internal sealed class OneOffReminderFlow(
    ICommunicationService service,
    IBusinessClock clock,
    IOneOffReminderInteraction interaction)
{
    public async Task<OneOffReminderOutcome> RunAsync(
        int savedCustomerId,
        Func<Task<bool>> resolveUnsavedEdits,
        IWin32Window? owner,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(savedCustomerId);
        ArgumentNullException.ThrowIfNull(resolveUnsavedEdits);

        if (!await resolveUnsavedEdits())
            return OneOffReminderOutcome.StoppedBeforePlanning;

        var prepared = await service.PrepareAsync(new(
            Guid.NewGuid(),
            CommunicationRunKind.OneOff,
            clock.Today,
            $"customer:{savedCustomerId}",
            $"oneoff:{Guid.NewGuid():N}",
            savedCustomerId), cancellationToken);
        var detail = await service.GetRunAsync(prepared.RunId, cancellationToken);
        if (detail.Run.RunId != prepared.RunId || detail.Run.Revision != prepared.Revision ||
            detail.Run.Kind != CommunicationRunKind.OneOff)
            throw new InvalidOperationException("The prepared one-off plan identity did not match its persisted review.");

        var identities = detail.Messages
            .Where(x => x.CustomerId == savedCustomerId &&
                x.Eligibility == CommunicationEligibilityState.Eligible)
            .Select(x => new CommunicationRecordIdentity(prepared.RunId, prepared.Revision, x.MessageId))
            .ToArray();
        if (identities.Length == 0)
        {
            interaction.ShowNoEligibleChannel(owner, detail);
            return OneOffReminderOutcome.NoEligibleChannel;
        }

        var previews = new List<CommunicationPreview>(identities.Length);
        foreach (var identity in identities)
        {
            var preview = await service.GetPreviewAsync(identity, cancellationToken);
            if (preview.RunId != identity.RunId || preview.RunRevision != identity.RunRevision ||
                preview.MessageId != identity.MessageId || preview.RunKind != CommunicationRunKind.OneOff ||
                preview.CustomerId != savedCustomerId)
                throw new InvalidOperationException("The persisted one-off preview did not match the reviewed plan identity.");
            previews.Add(preview);
        }

        var reviewedIdentity = interaction.Review(owner, previews);
        if (reviewedIdentity is null)
        {
            await service.CancelAsync(new(Guid.NewGuid(), prepared.RunId, prepared.Revision), cancellationToken);
            return OneOffReminderOutcome.Cancelled;
        }

        var reviewed = previews.SingleOrDefault(x =>
            x.RunId == reviewedIdentity.Value.RunId &&
            x.RunRevision == reviewedIdentity.Value.RunRevision &&
            x.MessageId == reviewedIdentity.Value.MessageId)
            ?? throw new InvalidOperationException("Confirmation did not reference an exact reviewed one-off preview.");
        var confirmed = await service.ApproveAsync(new(
            Guid.NewGuid(), reviewed.RunId, reviewed.RunRevision, reviewed.Channel), cancellationToken);
        if (confirmed.Code == CommunicationCommandResultCode.ReviewChanged)
        {
            interaction.ShowReviewChanged(owner);
            return OneOffReminderOutcome.ReviewChanged;
        }

        if (confirmed.Code != CommunicationCommandResultCode.Applied || confirmed.RunId != reviewed.RunId ||
            confirmed.Revision != reviewed.RunRevision || !confirmed.ApprovalId.HasValue)
            throw new InvalidOperationException("The one-off confirmation result did not match the reviewed plan.");

        interaction.ShowConfirmed(owner, reviewed);
        return OneOffReminderOutcome.Confirmed;
    }
}

internal sealed class WinFormsOneOffReminderInteraction : IOneOffReminderInteraction
{
    public CommunicationRecordIdentity? Review(
        IWin32Window? owner,
        IReadOnlyList<CommunicationPreview> previews)
    {
        using var form = new OneOffReminderReviewForm(previews);
        return form.ShowDialog(owner) == DialogResult.OK ? form.ConfirmedIdentity : null;
    }

    public void ShowNoEligibleChannel(IWin32Window? owner, CommunicationRunDetail detail)
    {
        var reasons = string.Join(Environment.NewLine, detail.Messages
            .Where(x => x.ReasonCode is not null)
            .Select(x => $"{x.Channel}: {x.ReasonCode}")
            .Distinct(StringComparer.Ordinal));
        MessageBox.Show(owner,
            "The saved customer has no eligible one-off channel. The durable plan records:" +
            (string.IsNullOrEmpty(reasons) ? string.Empty : Environment.NewLine + Environment.NewLine + reasons) +
            Environment.NewLine + Environment.NewLine + "Nothing was approved or sent.",
            "One-off Reminder", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    public void ShowReviewChanged(IWin32Window? owner) =>
        MessageBox.Show(owner,
            "Saved data changed after review. A new persisted revision was prepared; nothing was approved or sent. Review the new revision before confirming.",
            "One-off Review Changed", MessageBoxButtons.OK, MessageBoxIcon.Information);

    public void ShowConfirmed(IWin32Window? owner, CommunicationPreview preview) =>
        MessageBox.Show(owner,
            $"The exact persisted {preview.Channel} plan at revision {preview.RunRevision} was confirmed for review. Sending is unavailable; no provider attempt or delivery result was created.",
            "One-off Plan Confirmed", MessageBoxButtons.OK, MessageBoxIcon.Information);
}

internal sealed class OneOffReminderReviewForm : BinTrackerForm
{
    private readonly IReadOnlyList<CommunicationPreview> previews;
    private readonly ComboBox channel = new() { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
    private readonly TextBox content = new()
    {
        Dock = DockStyle.Fill,
        Multiline = true,
        ReadOnly = true,
        ScrollBars = ScrollBars.Vertical,
        WordWrap = true,
        BackColor = Color.White
    };
    private readonly DataGridView balances = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        AutoGenerateColumns = false,
        RowHeadersVisible = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        BackgroundColor = Color.White
    };

    public CommunicationRecordIdentity? ConfirmedIdentity { get; private set; }

    public OneOffReminderReviewForm(IReadOnlyList<CommunicationPreview> previews)
    {
        if (previews.Count == 0) throw new ArgumentException("At least one persisted preview is required.", nameof(previews));
        this.previews = previews;
        Text = "Review Persisted One-off Plan — Sending Unavailable";
        StartPosition = FormStartPosition.CenterParent;
        AutoScaleMode = AutoScaleMode.Dpi;
        MinimumSize = new Size(820, 680);
        Size = new Size(960, 760);
        Build();
        foreach (var preview in previews) channel.Items.Add(preview.Channel);
        channel.SelectedIndex = 0;
    }

    private void Build()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(16),
            RowCount = 6,
            ColumnCount = 1
        };
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 58F));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 42F));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.Controls.Add(new Label
        {
            AutoSize = true,
            MaximumSize = new Size(900, 0),
            ForeColor = Color.Firebrick,
            Font = new Font("Segoe UI Semibold", 10F),
            Text = "Planning and review only. Confirmation records approval of this exact persisted revision; it does not send a message or create a delivery result."
        });
        root.Controls.Add(channel);
        root.Controls.Add(content);
        root.Controls.Add(new Label { Text = "Persisted positive Container Type balances", AutoSize = true });
        balances.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "ContainerType",
            HeaderText = "Container Type",
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        });
        balances.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Quantity",
            HeaderText = "Outstanding",
            Width = 120,
            ValueType = typeof(long)
        });
        root.Controls.Add(balances);
        var actions = new FlowLayoutPanel
        {
            AutoSize = true,
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false
        };
        var cancel = new Button { Text = "Cancel", AutoSize = true, MinimumSize = new Size(110, 40) };
        var confirm = new Button { Text = "Confirm Reviewed Plan", AutoSize = true, MinimumSize = new Size(190, 40) };
        cancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        confirm.Click += (_, _) =>
        {
            var preview = previews[channel.SelectedIndex];
            ConfirmedIdentity = new(preview.RunId, preview.RunRevision, preview.MessageId);
            DialogResult = DialogResult.OK;
            Close();
        };
        actions.Controls.Add(cancel);
        actions.Controls.Add(confirm);
        root.Controls.Add(actions);
        channel.SelectedIndexChanged += (_, _) => ShowPreview(previews[channel.SelectedIndex]);
        AcceptButton = confirm;
        CancelButton = cancel;
        Controls.Add(root);
    }

    private void ShowPreview(CommunicationPreview preview)
    {
        content.Text =
            $"Customer: {preview.CustomerCode} — {preview.CustomerName}\r\n" +
            $"Channel: {preview.Channel}\r\nRun: {preview.RunId}\r\nRevision: {preview.RunRevision}\r\n" +
            $"Message: {preview.MessageId}\r\nBusiness date: {preview.BusinessDate:dd/MM/yyyy}\r\n" +
            $"Prepared: {preview.PreparedUtc:u}\r\nDestination: {preview.Destination}\r\n" +
            $"Subject: {preview.Subject}\r\nTemplate: {preview.TemplateId} v{preview.TemplateVersion}\r\n" +
            $"Fingerprint: {preview.ContentFingerprint}\r\n\r\n{preview.Body}";
        balances.Rows.Clear();
        foreach (var balance in preview.Balances.Where(x => x.Quantity > 0))
            balances.Rows.Add(balance.ContainerTypeName, balance.Quantity);
    }
}
