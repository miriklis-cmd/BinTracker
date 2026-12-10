using BinTracker.Services;

namespace BinTracker.WinForms;

internal sealed class DeveloperDatabaseToolsView : UserControl
{
    private readonly IDeveloperDatabaseToolsService service;
    private readonly Func<Task<bool>> confirmDeparture;
    private readonly Action requestRestart;
    internal bool StagingRestart { get; private set; }

    private readonly Label activeDatabase = new()
    {
        AutoSize = true,
        MaximumSize = new Size(1020, 0),
        ForeColor = Color.FromArgb(65, 75, 90)
    };

    private readonly Label status = new()
    {
        AutoSize = true,
        MaximumSize = new Size(1020, 0),
        ForeColor = Color.FromArgb(25, 95, 190)
    };

    internal DeveloperDatabaseToolsView(
        IDeveloperDatabaseToolsService service,
        Func<Task<bool>> confirmDeparture,
        Action requestRestart)
    {
        this.service = service;
        this.confirmDeparture = confirmDeparture;
        this.requestRestart = requestRestart;

        Dock = DockStyle.Fill;
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        Font = new Font("Segoe UI", 10F);

        Build();
        Load += async (_, _) =>
        {
            try { await RefreshStatusAsync(); }
            catch (Exception ex) { status.Text = ex.Message; }
        };
    }

    private void Build()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 1,
            Padding = new Padding(18)
        };
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var scroller = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            Margin = Padding.Empty
        };

        var content = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            RowCount = 3,
            Margin = Padding.Empty
        };
        content.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        content.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        content.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        content.Controls.Add(HeaderCard(), 0, 0);
        content.Controls.Add(CurrentDatabaseCard(), 0, 1);
        content.Controls.Add(ActionsCard(), 0, 2);

        scroller.Controls.Add(content);

        root.Controls.Add(scroller, 0, 0);

        Controls.Add(root);
    }

    private Control HeaderCard()
    {
        var card = Card();

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 1,
            RowCount = 2
        };

        layout.Controls.Add(new Label
        {
            Text = "Developer Database Tools",
            AutoSize = true,
            Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold)
        }, 0, 0);

        layout.Controls.Add(new Label
        {
            Text =
                "Switch between clean import testing and an existing merge-test database. " +
                "Load/Fresh operations are applied safely on restart.",
            AutoSize = true,
            MaximumSize = new Size(1020, 0),
            ForeColor = Color.DimGray,
            Margin = new Padding(0, 6, 0, 0)
        }, 0, 1);

        card.Controls.Add(layout);
        return card;
    }

    private Control CurrentDatabaseCard()
    {
        var card = Card();

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 1,
            RowCount = 3
        };

        layout.Controls.Add(Heading("Current database"), 0, 0);
        layout.Controls.Add(activeDatabase, 0, 1);
        status.Margin = new Padding(0, 8, 0, 0);
        layout.Controls.Add(status, 0, 2);

        card.Controls.Add(layout);
        return card;
    }

    private Control ActionsCard()
    {
        var card = Card();
        card.Dock = DockStyle.Fill;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 1,
            RowCount = 4
        };

        layout.Controls.Add(Heading("Test database actions"), 0, 0);

        var backup = ActionRow(
            "Backup Database",
            "Save a consistent copy of the currently active SQLite database.",
            BackupAsync);

        var load = ActionRow(
            "Load Database",
            "Choose a previous BinTracker database. The current database is automatically backed up, then BinTracker restarts into the selected database.",
            LoadAsync);

        var fresh = ActionRow(
            "Start Fresh Test Database",
            "Automatically back up the current database, restart BinTracker, and create a brand-new empty database for clean import testing.",
            FreshAsync);

        layout.Controls.Add(backup, 0, 1);
        layout.Controls.Add(load, 0, 2);
        layout.Controls.Add(fresh, 0, 3);

        card.Controls.Add(layout);
        return card;
    }

    private Control ActionRow(
        string caption,
        string description,
        Func<Task> action)
    {
        var row = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 2,
            Margin = new Padding(0, 10, 0, 0)
        };
        row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        row.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 300F));

        row.Controls.Add(new Label
        {
            Text = description,
            AutoSize = true,
            MaximumSize = new Size(720, 0),
            ForeColor = Color.FromArgb(70, 80, 95),
            Margin = new Padding(0, 8, 16, 8)
        }, 0, 0);

        var button = new Button
        {
            Text = caption,
            Dock = DockStyle.Fill,
            Height = 44,
            MinimumSize = new Size(270, 44),
            Margin = new Padding(0, 4, 0, 4),
            TextAlign = ContentAlignment.MiddleCenter
        };

        button.Click += async (_, _) =>
        {
            try
            {
                button.Enabled = false;
                await action();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    ex.Message,
                    "Developer Database Tools",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed)
                    button.Enabled = true;
            }
        };

        row.Controls.Add(button, 1, 0);
        return row;
    }

    private async Task BackupAsync()
    {
        using var dialog = new SaveFileDialog
        {
            Title = "Backup BinTracker database",
            Filter = "BinTracker SQLite database (*.db)|*.db|All files (*.*)|*.*",
            FileName = $"BinTracker-backup-{DateTime.Now:yyyyMMdd-HHmmss}.db",
            AddExtension = true,
            DefaultExt = "db"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        await service.BackupAsync(dialog.FileName);

        status.ForeColor = Color.ForestGreen;
        status.Text = $"Backup created: {dialog.FileName}";
    }

    private async Task LoadAsync()
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Load BinTracker database",
            Filter = "BinTracker SQLite database (*.db)|*.db|All files (*.*)|*.*",
            CheckFileExists = true,
            Multiselect = false
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        var confirm = MessageBox.Show(
            this,
            $"Load this database on restart?\n\n{dialog.FileName}\n\n" +
            "The current database will be automatically backed up first.",
            "Load Developer Database",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (confirm != DialogResult.Yes)
            return;

        await StageAndRestartAsync(
            () => service.StageLoadAsync(dialog.FileName),
            backup => ShowRestartNotice(backup, "Database staged successfully.", "Load Developer Database"));
    }

    private async Task FreshAsync()
    {
        var confirm = MessageBox.Show(
            this,
            "Start with a completely fresh BinTracker database?\n\n" +
            "Your current database will be automatically backed up first. " +
            "After restart you will go through first-run Administrator setup again.",
            "Start Fresh Test Database",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (confirm != DialogResult.Yes)
            return;

        await StageAndRestartAsync(
            () => service.StageFreshAsync(),
            backup => ShowRestartNotice(backup, "Fresh database staged.", "Start Fresh Test Database"));
    }

    internal async Task StageAndRestartAsync(Func<Task<string>> stage, Action<string> showNotice)
    {
        if (StagingRestart || !await confirmDeparture()) return;
        var owner = FindForm();
        var ownerWasEnabled = owner?.Enabled == true;
        StagingRestart = true;
        if (owner is not null) owner.Enabled = false;
        try
        {
            var backup = await stage();
            try { showNotice(backup); }
            finally { requestRestart(); }
        }
        finally
        {
            StagingRestart = false;
            if (owner is { IsDisposed: false }) owner.Enabled = ownerWasEnabled;
        }
    }

    private void ShowRestartNotice(string backup, string summary, string title) => MessageBox.Show(
        this, $"{summary}\n\nCurrent database backup:\n{backup}\n\nBinTracker will restart now.",
        title, MessageBoxButtons.OK, MessageBoxIcon.Information);

    private async Task RefreshStatusAsync()
    {
        var value = await service.GetStatusAsync();
        activeDatabase.Text = value.ActiveDatabasePath;
        status.Text = value.PendingRestart
            ? "A database switch is staged and will apply on restart."
            : $"Automatic developer backups: {value.BackupFolder}";
    }


    private static Label Heading(string text) => new()
    {
        Text = text,
        AutoSize = true,
        Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold)
    };

    private static Panel Card() => new()
    {
        Dock = DockStyle.Top,
        AutoSize = true,
        AutoSizeMode = AutoSizeMode.GrowAndShrink,
        BackColor = Color.White,
        Padding = new Padding(18),
        Margin = new Padding(0, 0, 0, 8)
    };
}
