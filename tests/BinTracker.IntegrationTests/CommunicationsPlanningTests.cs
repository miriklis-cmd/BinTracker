using BinTracker.Core;
using BinTracker.Data;
using BinTracker.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace BinTracker.IntegrationTests;

public sealed class CommunicationsPlanningTests
{
    [Fact]
    public async Task Verified_cancelled_revision_three_gap_opens_read_only_without_substituting_revision_two()
    {
        await using var fixture = await ReadyFixtureAsync(includeCredit: true);
        var (admin, _, _, _) = await SeedActorsAndPlanningDataAsync(fixture);
        await using var provider = Provider(fixture.Database.ConnectionString, admin);
        var service = provider.GetRequiredService<ICommunicationService>();
        var prepared = await service.PrepareAsync(new(Guid.NewGuid(), CommunicationRunKind.Manual,
            Task20Fixture.Today, "business-main", $"manual:{Guid.NewGuid():N}"));
        var revisionOneDetail = await service.GetRunAsync(prepared.RunId);
        var revisionOnePreview = await service.GetPreviewAsync(new(
            prepared.RunId, prepared.Revision,
            revisionOneDetail.Messages.First(x => x.Channel == CommunicationChannel.Email).MessageId));
        _ = await AddCustomerAsync(fixture, "ADDED-AFTER-REV1", CustomerType.Account);
        var refreshed = await service.RefreshAsync(new(Guid.NewGuid(), prepared.RunId, prepared.Revision));
        var revisionTwoDetail = await service.GetRunAsync(prepared.RunId);
        Assert.Equal(revisionOneDetail.Run.MessageCount + 2, revisionTwoDetail.Run.MessageCount);
        Assert.Equal(revisionOneDetail.Messages.Count + 2, revisionTwoDetail.Messages.Count);
        var approval = await service.ApproveAsync(new(
            Guid.NewGuid(), prepared.RunId, refreshed.Revision, CommunicationChannel.Email));
        var revisionTwoPreview = await service.GetPreviewAsync(new(
            prepared.RunId, refreshed.Revision,
            revisionTwoDetail.Messages.First(x => x.MessageId == revisionOnePreview.MessageId).MessageId));
        var cancelled = await service.CancelAsync(new(
            Guid.NewGuid(), prepared.RunId, refreshed.Revision));
        Assert.Equal(3, cancelled.Revision);
        await RemoveSnapshotAsync(fixture, prepared.RunId, cancelled.Revision);

        await using var observer = await ContextAsync(fixture);
        await observer.Database.OpenConnectionAsync();
        var dataVersionBefore = await DataVersionAsync(observer);

        var summary = Assert.Single(await service.GetRunsAsync(), x => x.RunId == prepared.RunId);
        Assert.Equal(CommunicationRunState.Cancelled, summary.State);
        Assert.Equal(3, summary.Revision);
        Assert.False(summary.CurrentSnapshotAvailable);
        Assert.Equal((0, 0, 0, 0),
            (summary.MessageCount, summary.EligibleCount, summary.BlockedCount, summary.SkippedCount));

        var detail = await service.GetRunAsync(prepared.RunId);
        Assert.Equal(3, detail.Run.Revision);
        Assert.False(detail.Run.CurrentSnapshotAvailable);
        Assert.Empty(detail.Messages);
        Assert.Empty(detail.Changes.Items);

        var history = await service.GetHistoryAsync();
        Assert.DoesNotContain(history, x => x.Identity.RunId == prepared.RunId && x.Identity.RunRevision == 3);
        Assert.Contains(history, x => x.Identity.RunId == prepared.RunId && x.Identity.RunRevision == 1);
        Assert.Contains(history, x => x.Identity.RunId == prepared.RunId &&
            x.Identity.RunRevision == 2 && x.State == CommunicationRecordState.ApprovedForRevision);
        _ = await service.GetNeedsAttentionAsync();
        var preservedRevisionOne = await service.GetPreviewAsync(new(
            revisionOnePreview.RunId, revisionOnePreview.RunRevision, revisionOnePreview.MessageId));
        var preserved = await service.GetPreviewAsync(new(
            revisionTwoPreview.RunId, revisionTwoPreview.RunRevision, revisionTwoPreview.MessageId));
        Assert.Equal(revisionOnePreview.ContentFingerprint, preservedRevisionOne.ContentFingerprint);
        Assert.Equal(revisionOnePreview.Body, preservedRevisionOne.Body);
        Assert.Equal(revisionOnePreview.Balances, preservedRevisionOne.Balances);
        Assert.Equal(CommunicationRunState.Cancelled, preserved.RunState);
        Assert.Equal(revisionTwoPreview.RunRevision, preserved.RunRevision);
        Assert.Equal(revisionTwoPreview.MessageId, preserved.MessageId);
        Assert.Equal(revisionTwoPreview.ContentFingerprint, preserved.ContentFingerprint);
        Assert.Equal(revisionTwoPreview.Body, preserved.Body);
        Assert.Equal(revisionTwoPreview.Balances, preserved.Balances);
        Assert.Equal(refreshed.Revision,
            (await observer.CommunicationApprovalDecisions.SingleAsync(x => x.Id == approval.ApprovalId)).RunRevision);
        Assert.Equal(dataVersionBefore, await DataVersionAsync(observer));
        Assert.Equal(0, await observer.CommunicationRunRevisions.CountAsync(x =>
            x.RunId == prepared.RunId && x.Revision == 3));
    }

    [Fact]
    public async Task Verified_cancelled_gap_does_not_make_valid_runs_unusable()
    {
        await using var fixture = await ReadyFixtureAsync();
        var (admin, _, _, _) = await SeedActorsAndPlanningDataAsync(fixture);
        await using var provider = Provider(fixture.Database.ConnectionString, admin);
        var service = provider.GetRequiredService<ICommunicationService>();
        var damaged = await service.PrepareAsync(new(Guid.NewGuid(), CommunicationRunKind.Manual,
            Task20Fixture.Today, "business-main", $"manual:{Guid.NewGuid():N}"));
        var refreshed = await service.RefreshAsync(new(Guid.NewGuid(), damaged.RunId, damaged.Revision));
        var cancelled = await service.CancelAsync(new(Guid.NewGuid(), damaged.RunId, refreshed.Revision));
        await RemoveSnapshotAsync(fixture, damaged.RunId, cancelled.Revision);
        var valid = await service.PrepareAsync(new(Guid.NewGuid(), CommunicationRunKind.Manual,
            Task20Fixture.Today, "business-secondary", $"manual:{Guid.NewGuid():N}"));

        var runs = await service.GetRunsAsync();
        Assert.False(Assert.Single(runs, x => x.RunId == damaged.RunId).CurrentSnapshotAvailable);
        Assert.True(Assert.Single(runs, x => x.RunId == valid.RunId).CurrentSnapshotAvailable);
        var validDetail = await service.GetRunAsync(valid.RunId);
        Assert.NotEmpty(validDetail.Messages);
        Assert.True(validDetail.Run.CurrentSnapshotAvailable);
    }

    [Fact]
    public async Task Unexplained_missing_current_revision_still_fails_closed_on_every_load_path()
    {
        await using var fixture = await ReadyFixtureAsync();
        var (admin, _, _, _) = await SeedActorsAndPlanningDataAsync(fixture);
        await using var provider = Provider(fixture.Database.ConnectionString, admin);
        var service = provider.GetRequiredService<ICommunicationService>();
        var prepared = await service.PrepareAsync(new(Guid.NewGuid(), CommunicationRunKind.Manual,
            Task20Fixture.Today, "business-main", $"manual:{Guid.NewGuid():N}"));
        await RemoveSnapshotAsync(fixture, prepared.RunId, prepared.Revision);

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.GetRunsAsync());
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.GetRunAsync(prepared.RunId));
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.GetHistoryAsync());
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.GetNeedsAttentionAsync());
    }

    [Fact]
    public async Task Conflicting_cancel_receipt_does_not_enable_the_read_only_exception()
    {
        await using var fixture = await ReadyFixtureAsync();
        var (admin, _, _, _) = await SeedActorsAndPlanningDataAsync(fixture);
        await using var provider = Provider(fixture.Database.ConnectionString, admin);
        var service = provider.GetRequiredService<ICommunicationService>();
        var prepared = await service.PrepareAsync(new(Guid.NewGuid(), CommunicationRunKind.Manual,
            Task20Fixture.Today, "business-main", $"manual:{Guid.NewGuid():N}"));
        var refreshed = await service.RefreshAsync(new(Guid.NewGuid(), prepared.RunId, prepared.Revision));
        var cancelled = await service.CancelAsync(new(Guid.NewGuid(), prepared.RunId, refreshed.Revision));
        await RemoveSnapshotAsync(fixture, prepared.RunId, cancelled.Revision);
        await MutateAsync(fixture, db => db.CommunicationCommandReceipts
            .Where(x => x.RunId == prepared.RunId && x.ResultRevision == cancelled.Revision)
            .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.ActorUsername, "conflicting-actor")));

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => service.GetRunsAsync());
        Assert.Contains("conflicting", error.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task One_off_uses_saved_data_exact_review_identity_and_never_dispatches()
    {
        await using var fixture = await ReadyFixtureAsync(includeCredit: true);
        var (admin, _, operatorAccount, viewer) = await SeedActorsAndPlanningDataAsync(fixture);
        await MutateAsync(fixture, async db =>
        {
            var customer = await db.Customers.SingleAsync(x => x.Id == fixture.CustomerId);
            customer.ReminderOptOut = true;
            customer.AllowSmsReminders = false;
            customer.Revision++;
            db.CommunicationUserPermissions.Add(new()
            {
                UserId = operatorAccount.Id,
                CanPrepareManual = true,
                CanApproveScheduled = false,
                Revision = 1,
                UpdatedByUserId = admin.Id,
                UpdatedByUsername = admin.Username,
                UpdatedUtc = new FixedClock().UtcNow
            });
            await db.SaveChangesAsync();
        });

        await using var provider = Provider(fixture.Database.ConnectionString, admin);
        var service = provider.GetRequiredService<ICommunicationService>();
        var prepared = await service.PrepareAsync(new(Guid.NewGuid(), CommunicationRunKind.OneOff,
            Task20Fixture.Today, $"customer:{fixture.CustomerId}", $"oneoff:{Guid.NewGuid():N}",
            fixture.CustomerId));
        var detail = await service.GetRunAsync(prepared.RunId);
        Assert.Equal(CommunicationRunKind.OneOff, detail.Run.Kind);
        var email = Assert.Single(detail.Messages, x => x.Channel == CommunicationChannel.Email);
        Assert.Equal(CommunicationEligibilityState.Eligible, email.Eligibility);
        Assert.Null(email.ReasonCode);
        var sms = Assert.Single(detail.Messages, x => x.Channel == CommunicationChannel.Sms);
        Assert.Equal(CommunicationEligibilityState.Skipped, sms.Eligibility);
        Assert.Equal("CHANNEL_OPT_OUT", sms.ReasonCode);
        Assert.DoesNotContain(detail.Messages, x => x.ReasonCode == "AUTOMATIC_OPT_OUT");

        var identity = new CommunicationRecordIdentity(prepared.RunId, prepared.Revision, email.MessageId);
        var preview = await service.GetPreviewAsync(identity);
        Assert.Equal(identity.RunId, preview.RunId);
        Assert.Equal(identity.RunRevision, preview.RunRevision);
        Assert.Equal(identity.MessageId, preview.MessageId);
        Assert.Contains(preview.Balances, x => x.Quantity > 0);
        Assert.Contains(preview.Balances, x => x.Quantity < 0);
        Assert.Contains("Blue Bin: 5", preview.Body);
        Assert.DoesNotContain("Small Bin: -2", preview.Body);

        var approval = await service.ApproveAsync(new(Guid.NewGuid(), identity.RunId,
            identity.RunRevision, preview.Channel));
        Assert.Equal(CommunicationCommandResultCode.Applied, approval.Code);
        Assert.NotNull(approval.ApprovalId);

        var cancelled = await service.PrepareAsync(new(Guid.NewGuid(), CommunicationRunKind.OneOff,
            Task20Fixture.Today, $"customer:{fixture.CustomerId}", $"oneoff:{Guid.NewGuid():N}",
            fixture.CustomerId));
        var cancelledDetailBefore = await service.GetRunAsync(cancelled.RunId);
        var cancelledEmail = Assert.Single(cancelledDetailBefore.Messages,
            x => x.Channel == CommunicationChannel.Email);
        var cancelledIdentity = new CommunicationRecordIdentity(
            cancelled.RunId, cancelled.Revision, cancelledEmail.MessageId);
        var historicalPreviewBefore = await service.GetPreviewAsync(cancelledIdentity);
        var cancelOperation = Guid.NewGuid();
        var cancellation = await service.CancelAsync(new(
            cancelOperation, cancelled.RunId, cancelled.Revision));
        Assert.Equal(cancelled.Revision + 1, cancellation.Revision);
        Assert.Equal(cancellation, await service.CancelAsync(new(
            cancelOperation, cancelled.RunId, cancelled.Revision)));
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CancelAsync(new(
            Guid.NewGuid(), cancelled.RunId, cancelled.Revision)));

        var cancelledDetail = await service.GetRunAsync(cancelled.RunId);
        Assert.Equal(CommunicationRunState.Cancelled, cancelledDetail.Run.State);
        Assert.Equal(cancellation.Revision, cancelledDetail.Run.Revision);
        var cancelledSummary = Assert.Single(await service.GetRunsAsync(),
            x => x.RunId == cancelled.RunId);
        Assert.Equal(CommunicationRunState.Cancelled, cancelledSummary.State);
        Assert.Equal(cancellation.Revision, cancelledSummary.Revision);
        var historicalPreviewAfter = await service.GetPreviewAsync(cancelledIdentity);
        Assert.Equal(historicalPreviewBefore.Body, historicalPreviewAfter.Body);
        Assert.Equal(historicalPreviewBefore.Subject, historicalPreviewAfter.Subject);
        Assert.Equal(historicalPreviewBefore.Destination, historicalPreviewAfter.Destination);
        Assert.Equal(historicalPreviewBefore.ContentFingerprint, historicalPreviewAfter.ContentFingerprint);
        Assert.Equal(historicalPreviewBefore.Balances, historicalPreviewAfter.Balances);

        var stale = await service.PrepareAsync(new(Guid.NewGuid(), CommunicationRunKind.OneOff,
            Task20Fixture.Today, $"customer:{fixture.CustomerId}", $"oneoff:{Guid.NewGuid():N}",
            fixture.CustomerId));
        await MutateAsync(fixture, async db =>
        {
            var customer = await db.Customers.SingleAsync(x => x.Id == fixture.CustomerId);
            customer.Email = "changed-after-review@example.test";
            customer.Revision++;
            await db.SaveChangesAsync();
        });
        var changed = await service.ApproveAsync(new(Guid.NewGuid(), stale.RunId, stale.Revision,
            CommunicationChannel.Email));
        Assert.Equal(CommunicationCommandResultCode.ReviewChanged, changed.Code);
        Assert.Equal(stale.Revision + 1, changed.Revision);

        await using var operatorProvider = Provider(fixture.Database.ConnectionString, operatorAccount);
        var operatorService = operatorProvider.GetRequiredService<ICommunicationService>();
        var operatorPlan = await operatorService.PrepareAsync(new(Guid.NewGuid(), CommunicationRunKind.OneOff,
            Task20Fixture.Today, $"customer:{fixture.CustomerId}", $"oneoff:{Guid.NewGuid():N}",
            fixture.CustomerId));
        var operatorEmail = Assert.Single((await operatorService.GetRunAsync(operatorPlan.RunId)).Messages,
            x => x.Channel == CommunicationChannel.Email);
        Assert.Equal(CommunicationCommandResultCode.Applied,
            (await operatorService.ApproveAsync(new(Guid.NewGuid(), operatorPlan.RunId,
                operatorPlan.Revision, operatorEmail.Channel))).Code);
        await MutateAsync(fixture, db => db.CommunicationUserPermissions
            .Where(x => x.UserId == operatorAccount.Id)
            .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.CanPrepareManual, false)));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => operatorService.PrepareAsync(new(
            Guid.NewGuid(), CommunicationRunKind.OneOff, Task20Fixture.Today,
            $"customer:{fixture.CustomerId}", $"oneoff:{Guid.NewGuid():N}", fixture.CustomerId)));

        await using var viewerProvider = Provider(fixture.Database.ConnectionString, viewer);
        var viewerService = viewerProvider.GetRequiredService<ICommunicationService>();
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            viewerService.PrepareAsync(new(
                Guid.NewGuid(), CommunicationRunKind.OneOff, Task20Fixture.Today,
                $"customer:{fixture.CustomerId}", $"oneoff:{Guid.NewGuid():N}", fixture.CustomerId)));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => viewerService.CancelAsync(new(
            Guid.NewGuid(), cancelled.RunId, cancellation.Revision)));

        await using var verify = await ContextAsync(fixture);
        var persistedApproval = await verify.CommunicationApprovalDecisions
            .SingleAsync(x => x.Id == approval.ApprovalId);
        Assert.Equal(identity.RunId, persistedApproval.RunId);
        Assert.Equal(identity.RunRevision, persistedApproval.RunRevision);
        Assert.Equal(preview.Channel, persistedApproval.Channel);
        Assert.Equal(1, await verify.CommunicationApprovalDecisions.CountAsync(x =>
            x.RunId == prepared.RunId || x.RunId == cancelled.RunId || x.RunId == stale.RunId));
        Assert.Equal(2, await verify.CommunicationRunRevisions.CountAsync(x => x.RunId == cancelled.RunId));
        Assert.Equal(2 * cancelledDetail.Messages.Count,
            await verify.CommunicationMessageRevisions.CountAsync(x =>
                cancelledDetail.Messages.Select(message => message.MessageId).Contains(x.MessageId)));
        Assert.Equal(0, await verify.CommunicationAttempts.CountAsync());
        Assert.Equal(0, await verify.ReminderDeliveries.CountAsync());
    }

    [Fact]
    public async Task Same_content_can_receive_fresh_authorised_approval_after_earlier_authority_is_revoked()
    {
        await using var fixture = await ReadyFixtureAsync();
        var (a, b, _, _) = await SeedActorsAndPlanningDataAsync(fixture);
        await using var providerA = Provider(fixture.Database.ConnectionString, a);
        await using var providerB = Provider(fixture.Database.ConnectionString, b);
        var serviceA = providerA.GetRequiredService<ICommunicationService>();
        var serviceB = providerB.GetRequiredService<ICommunicationService>();

        var prepared = await serviceA.PrepareAsync(new(
            Guid.NewGuid(), CommunicationRunKind.Manual, Task20Fixture.Today,
            "business-main", $"manual:{Guid.NewGuid():N}"));
        var firstOperation = Guid.NewGuid();
        var first = await serviceA.ApproveAsync(new(
            firstOperation, prepared.RunId, prepared.Revision, CommunicationChannel.Email));
        Assert.NotNull(first.ApprovalId);

        await MutateAsync(fixture, db => db.UserAccounts.Where(x => x.Id == a.Id)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.IsActive, false)
                .SetProperty(x => x.AuthorizationRevision, x => x.AuthorizationRevision + 1)));

        var held = await serviceB.GetRunAsync(prepared.RunId);
        Assert.Contains(held.Messages, x => x.Channel == CommunicationChannel.Email &&
            x.Eligibility == CommunicationEligibilityState.Eligible && !x.HasCurrentlyValidApproval);

        var secondOperation = Guid.NewGuid();
        var second = await serviceB.ApproveAsync(new(
            secondOperation, prepared.RunId, prepared.Revision, CommunicationChannel.Email));
        var replay = await serviceB.ApproveAsync(new(
            secondOperation, prepared.RunId, prepared.Revision, CommunicationChannel.Email));
        Assert.Equal(second.ApprovalId, replay.ApprovalId);

        await using var verify = await ContextAsync(fixture);
        var decisions = await verify.CommunicationApprovalDecisions
            .Where(x => x.RunId == prepared.RunId && x.Channel == CommunicationChannel.Email)
            .OrderBy(x => x.ApprovedUtc).ToListAsync();
        Assert.Equal(2, decisions.Count);
        Assert.Equal(new[] { a.Id, b.Id }, decisions.Select(x => x.ApprovedByUserId));
        var bindings = await verify.CommunicationMessageApprovalBindings
            .Where(x => decisions.Select(d => d.Id).Contains(x.ApprovalId)).ToListAsync();
        Assert.Equal(2, bindings.Count);
        Assert.Single(bindings.Select(x => x.ContentFingerprint).Distinct());
    }

    [Fact]
    public async Task Active_cycle_guard_blocks_same_and_different_date_overlap_then_terminal_release_allows_retry()
    {
        await using var fixture = await ReadyFixtureAsync();
        var (admin, _, _, _) = await SeedActorsAndPlanningDataAsync(fixture);
        await using var provider = Provider(fixture.Database.ConnectionString, admin);
        var service = provider.GetRequiredService<ICommunicationService>();
        var scope = "weekly-main";
        var first = await service.PrepareAsync(new(Guid.NewGuid(), CommunicationRunKind.Scheduled,
            Task20Fixture.Today, scope, "2026-W36"));

        await Assert.ThrowsAnyAsync<DbUpdateException>(() => service.PrepareAsync(new(
            Guid.NewGuid(), CommunicationRunKind.Scheduled, Task20Fixture.Today, scope, "2026-W36")));
        await Assert.ThrowsAnyAsync<DbUpdateException>(() => service.PrepareAsync(new(
            Guid.NewGuid(), CommunicationRunKind.Scheduled, Task20Fixture.Today.AddDays(7), scope, "2026-W37")));

        await service.CancelAsync(new(Guid.NewGuid(), first.RunId, first.Revision));
        var next = await service.PrepareAsync(new(Guid.NewGuid(), CommunicationRunKind.Scheduled,
            Task20Fixture.Today.AddDays(7), scope, "2026-W37"));
        Assert.NotEqual(first.RunId, next.RunId);

        var manualA = await service.PrepareAsync(new(Guid.NewGuid(), CommunicationRunKind.Manual,
            Task20Fixture.Today, scope, $"manual:{Guid.NewGuid():N}"));
        var manualB = await service.PrepareAsync(new(Guid.NewGuid(), CommunicationRunKind.Manual,
            Task20Fixture.Today, scope, $"manual:{Guid.NewGuid():N}"));
        Assert.NotEqual(manualA.RunId, manualB.RunId);
    }

    [Fact]
    public async Task Scheduled_approval_review_uses_explicit_inclusive_Friday_cutoff_and_default_settings()
    {
        await using var fixture = await ReadyFixtureAsync();
        var (admin, _, _, _) = await SeedActorsAndPlanningDataAsync(fixture);
        var friday = new DateOnly(2026, 9, 4);
        await fixture.Movements.SaveSingleAsync(fixture.Single(7, friday));

        await using var provider = Provider(fixture.Database.ConnectionString, admin);
        var settings = await provider.GetRequiredService<ICommunicationSettingsService>().GetAsync();
        Assert.Equal(CommunicationMode.ScheduledApproval, settings.Mode);
        Assert.Equal(DayOfWeek.Friday, settings.ScheduleDay);
        Assert.Equal(new TimeOnly(13, 0), settings.ScheduleLocalTime);
        Assert.Equal("Australia/Melbourne", settings.TimeZoneId);

        var service = provider.GetRequiredService<ICommunicationService>();
        var prepared = await service.PrepareAsync(new(Guid.NewGuid(), CommunicationRunKind.Scheduled,
            friday, "weekly-main", "scheduled:2026-09-04"));
        var review = await service.GetRunAsync(prepared.RunId);
        Assert.Equal(CommunicationRunKind.Scheduled, review.Run.Kind);
        Assert.Equal(CommunicationRunState.ReviewRequired, review.Run.State);
        Assert.Equal(friday, review.Run.BusinessDate);
        var email = Assert.Single(review.Messages, x => x.CustomerId == fixture.CustomerId &&
            x.Channel == CommunicationChannel.Email);
        Assert.Equal(7, Assert.Single(email.Balances).Quantity);
        Assert.False(email.HasCurrentlyValidApproval);

        var approved = await service.ApproveAsync(new(Guid.NewGuid(), prepared.RunId,
            prepared.Revision, CommunicationChannel.Email));
        Assert.NotNull(approved.ApprovalId);
        var afterApproval = await service.GetRunAsync(prepared.RunId);
        Assert.Equal(CommunicationRunState.Approved, afterApproval.Run.State);
        Assert.True(Assert.Single(afterApproval.Messages, x => x.MessageId == email.MessageId)
            .HasCurrentlyValidApproval);

        await using var verify = await ContextAsync(fixture);
        Assert.Equal(1, await verify.CommunicationRunRevisions.CountAsync(x => x.RunId == prepared.RunId));
        Assert.Equal(1, await verify.CommunicationApprovalDecisions.CountAsync(x => x.RunId == prepared.RunId));
        Assert.Equal(0, await verify.CommunicationAttempts.CountAsync());
        Assert.Equal(0, await verify.ReminderDeliveries.CountAsync());
    }

    [Fact]
    public async Task Planning_uses_signed_structured_balances_but_renders_positive_email_items_only_and_creates_no_attempt()
    {
        await using var fixture = await ReadyFixtureAsync(includeCredit: true);
        var (admin, _, _, _) = await SeedActorsAndPlanningDataAsync(fixture);
        await using var provider = Provider(fixture.Database.ConnectionString, admin);
        var service = provider.GetRequiredService<ICommunicationService>();

        var run = await service.PrepareAsync(new(Guid.NewGuid(), CommunicationRunKind.Manual,
            Task20Fixture.Today, "business-main", $"manual:{Guid.NewGuid():N}"));
        var detail = await service.GetRunAsync(run.RunId);
        var email = Assert.Single(detail.Messages, x => x.Channel == CommunicationChannel.Email &&
            x.CustomerId == fixture.CustomerId);
        Assert.Contains(email.Balances, x => x.Quantity > 0);
        Assert.Contains(email.Balances, x => x.Quantity < 0);
        var preview = await service.GetPreviewAsync(new(run.RunId, run.Revision, email.MessageId));
        Assert.Contains("DRAFT / TEST CONTENT", preview.Body);
        Assert.Contains("Blue Bin: 5", preview.Body);
        Assert.DoesNotContain("Small Bin: -2", preview.Body);

        await using var verify = await ContextAsync(fixture);
        Assert.Equal(0, await verify.CommunicationAttempts.CountAsync());
        Assert.Equal(0, await verify.ReminderDeliveries.CountAsync());
    }

    [Fact]
    public async Task Whole_list_refresh_publishes_exact_persisted_changes_and_never_creates_delivery_evidence()
    {
        await using var fixture = await ReadyFixtureAsync(includeCredit: true);
        var (admin, _, _, _) = await SeedActorsAndPlanningDataAsync(fixture);
        await using var provider = Provider(fixture.Database.ConnectionString, admin);
        var service = provider.GetRequiredService<ICommunicationService>();
        var prepared = await service.PrepareAsync(new(Guid.NewGuid(), CommunicationRunKind.Manual,
            Task20Fixture.Today, "business-main", $"manual:{Guid.NewGuid():N}"));
        await service.ApproveAsync(new(Guid.NewGuid(), prepared.RunId, prepared.Revision,
            CommunicationChannel.Email));

        await MutateAsync(fixture, async db =>
        {
            var customer = await db.Customers.SingleAsync(x => x.Id == fixture.CustomerId);
            customer.Email = "changed@example.test";
            customer.IsActive = false;
            customer.Revision++;
            var settings = await db.CommunicationSettings.SingleAsync();
            settings.EmailProvider = CommunicationEmailProviderKind.None;
            settings.Revision++;
            await db.SaveChangesAsync();
        });

        var refreshed = await service.RefreshAsync(new(Guid.NewGuid(), prepared.RunId, prepared.Revision));
        var detail = await service.GetRunAsync(refreshed.RunId);
        Assert.Equal(prepared.Revision, detail.Changes.PreviousRevision);
        Assert.Equal(detail.Changes.Items.Count(x => x.EligibilityChanged),
            detail.Changes.EligibilityChangedCount);
        Assert.Equal(detail.Changes.Items.Count(x => x.ContentChanged),
            detail.Changes.ContentChangedCount);
        Assert.True(detail.Changes.EligibilityChangedCount > 0);
        Assert.True(detail.Changes.ContentChangedCount > 0);
        Assert.Equal(0, detail.Changes.AddedCount);
        Assert.Equal(0, detail.Changes.RemovedCount);
        Assert.Contains(detail.Changes.Items, x => x.Channel == CommunicationChannel.Email &&
            x.ChangeKind == "CONTENT_AND_ELIGIBILITY_CHANGED" && x.ContentChanged && x.EligibilityChanged &&
            x.PreviousReasonCode is null && x.CurrentReasonCode == "PROVIDER_SUPPRESSED");
        Assert.Contains(detail.Changes.Items, x => x.Channel == CommunicationChannel.Sms &&
            x.ChangeKind == "CONTENT_CHANGED");
        Assert.DoesNotContain(detail.Messages, x => x.Channel == CommunicationChannel.Email &&
            x.HasCurrentlyValidApproval);

        var sms = Assert.Single(detail.Messages, x => x.Channel == CommunicationChannel.Sms &&
            x.CustomerId == fixture.CustomerId);
        var preview = await service.GetPreviewAsync(new(refreshed.RunId, refreshed.Revision, sms.MessageId));
        await using var verify = await ContextAsync(fixture);
        var persisted = await verify.CommunicationMessageRevisions.SingleAsync(x =>
            x.MessageId == sms.MessageId && x.RunRevision == refreshed.Revision);
        Assert.Equal(persisted.Body, preview.Body);
        Assert.Equal(persisted.ContentFingerprint, preview.ContentFingerprint);
        Assert.Equal(0, await verify.CommunicationAttempts.CountAsync());
        Assert.Equal(0, await verify.ReminderDeliveries.CountAsync());
    }

    [Fact]
    public async Task Inactive_sms_preview_is_persisted_and_template_changing_status_requires_fresh_approval()
    {
        await using var fixture = await ReadyFixtureAsync();
        var (admin, _, _, _) = await SeedActorsAndPlanningDataAsync(fixture);
        await MutateAsync(fixture, async db =>
        {
            var customer = await db.Customers.SingleAsync(x => x.Id == fixture.CustomerId);
            customer.IsActive = false;
            customer.Revision++;
            await db.SaveChangesAsync();
        });

        await using var provider = Provider(fixture.Database.ConnectionString, admin);
        var service = provider.GetRequiredService<ICommunicationService>();
        var prepared = await service.PrepareAsync(new(Guid.NewGuid(), CommunicationRunKind.Scheduled,
            Task20Fixture.Today, "inactive-template", $"scheduled:{Guid.NewGuid():N}"));
        var initial = await service.GetRunAsync(prepared.RunId);
        var initialSms = Assert.Single(initial.Messages, x => x.CustomerId == fixture.CustomerId &&
            x.Channel == CommunicationChannel.Sms);
        Assert.Equal(CommunicationEligibilityState.Eligible, initialSms.Eligibility);
        Assert.Null(initialSms.ReasonCode);
        var initialSmsIdentity = new CommunicationRecordIdentity(
            prepared.RunId, prepared.Revision, initialSms.MessageId);
        var initialSmsPreview = await service.GetPreviewAsync(initialSmsIdentity);
        Assert.Equal("draft-sms-inactive-v1", initialSmsPreview.TemplateId);
        Assert.Contains("Inactive customer", initialSmsPreview.Body);

        await using (var persisted = await ContextAsync(fixture))
        {
            var revision = await persisted.CommunicationMessageRevisions.SingleAsync(x =>
                x.MessageId == initialSms.MessageId && x.RunRevision == prepared.Revision);
            Assert.False(revision.CustomerIsActive);
            Assert.Equal(revision.TemplateId, initialSmsPreview.TemplateId);
            Assert.Equal(revision.Body, initialSmsPreview.Body);
            Assert.Equal(revision.ContentFingerprint, initialSmsPreview.ContentFingerprint);
        }

        var initialEmailApproval = await service.ApproveAsync(new(Guid.NewGuid(), prepared.RunId,
            prepared.Revision, CommunicationChannel.Email));
        var initialSmsApproval = await service.ApproveAsync(new(Guid.NewGuid(), prepared.RunId,
            prepared.Revision, CommunicationChannel.Sms));

        var unchangedRefresh = await service.RefreshAsync(new(
            Guid.NewGuid(), prepared.RunId, prepared.Revision));
        var unchanged = await service.GetRunAsync(unchangedRefresh.RunId);
        Assert.Equal((0, 0, 0, 0, unchanged.Messages.Count), (unchanged.Changes.AddedCount, unchanged.Changes.RemovedCount,
            unchanged.Changes.ContentChangedCount, unchanged.Changes.EligibilityChangedCount,
            unchanged.Changes.UnchangedCount));
        Assert.All(unchanged.Messages.Where(x => x.CustomerId == fixture.CustomerId),
            message => Assert.True(message.HasCurrentlyValidApproval));

        await MutateAsync(fixture, async db =>
        {
            var customer = await db.Customers.SingleAsync(x => x.Id == fixture.CustomerId);
            customer.IsActive = true;
            customer.Revision++;
            await db.SaveChangesAsync();
        });

        var changedRefresh = await service.RefreshAsync(new(
            Guid.NewGuid(), unchangedRefresh.RunId, unchangedRefresh.Revision));
        var changed = await service.GetRunAsync(changedRefresh.RunId);
        var changedEmail = Assert.Single(changed.Messages, x => x.CustomerId == fixture.CustomerId &&
            x.Channel == CommunicationChannel.Email);
        var changedSms = Assert.Single(changed.Messages, x => x.CustomerId == fixture.CustomerId &&
            x.Channel == CommunicationChannel.Sms);
        Assert.True(changedEmail.HasCurrentlyValidApproval);
        Assert.False(changedSms.HasCurrentlyValidApproval);
        var smsChange = Assert.Single(changed.Changes.Items, x => x.MessageId == changedSms.MessageId);
        Assert.Equal("CONTENT_CHANGED", smsChange.ChangeKind);
        Assert.True(smsChange.ContentChanged);
        Assert.False(smsChange.EligibilityChanged);

        var changedSmsPreview = await service.GetPreviewAsync(new(
            changedRefresh.RunId, changedRefresh.Revision, changedSms.MessageId));
        Assert.Equal("draft-sms-active-v1", changedSmsPreview.TemplateId);
        Assert.DoesNotContain("Inactive customer", changedSmsPreview.Body);
        Assert.NotEqual(initialSmsPreview.ContentFingerprint, changedSmsPreview.ContentFingerprint);

        var historicalPreview = await service.GetPreviewAsync(initialSmsIdentity);
        Assert.Equal(initialSmsPreview.TemplateId, historicalPreview.TemplateId);
        Assert.Equal(initialSmsPreview.Body, historicalPreview.Body);
        Assert.Equal(initialSmsPreview.ContentFingerprint, historicalPreview.ContentFingerprint);

        var freshSmsApproval = await service.ApproveAsync(new(Guid.NewGuid(), changedRefresh.RunId,
            changedRefresh.Revision, CommunicationChannel.Sms));
        Assert.True(Assert.Single((await service.GetRunAsync(changedRefresh.RunId)).Messages,
            x => x.MessageId == changedSms.MessageId).HasCurrentlyValidApproval);

        await using var verify = await ContextAsync(fixture);
        var decisions = await verify.CommunicationApprovalDecisions
            .Where(x => x.RunId == prepared.RunId)
            .OrderBy(x => x.RunRevision).ThenBy(x => x.Channel).ToListAsync();
        Assert.Equal(3, decisions.Count);
        Assert.Contains(decisions, x => x.Id == initialEmailApproval.ApprovalId &&
            x.RunRevision == prepared.Revision && x.Channel == CommunicationChannel.Email);
        Assert.Contains(decisions, x => x.Id == initialSmsApproval.ApprovalId &&
            x.RunRevision == prepared.Revision && x.Channel == CommunicationChannel.Sms);
        Assert.Contains(decisions, x => x.Id == freshSmsApproval.ApprovalId &&
            x.RunRevision == changedRefresh.Revision && x.Channel == CommunicationChannel.Sms);
        Assert.Equal(0, await verify.CommunicationAttempts.CountAsync());
        Assert.Equal(0, await verify.ReminderDeliveries.CountAsync());
    }

    [Fact]
    public async Task Eligibility_matrix_persists_exact_reasons_counts_positive_items_additions_and_unchanged_refresh()
    {
        await using var fixture = await ReadyFixtureAsync(includeCredit: true);
        var (admin, _, _, _) = await SeedActorsAndPlanningDataAsync(fixture);
        var cashInactive = await AddCustomerAsync(fixture, "COMM-CASH", CustomerType.CashCod);
        var zero = await AddCustomerAsync(fixture, "COMM-ZERO", CustomerType.Account);
        var creditOnly = await AddCustomerAsync(fixture, "COMM-CREDIT", CustomerType.CashCod);
        var automaticOptOut = await AddCustomerAsync(fixture, "COMM-AUTO-OUT", CustomerType.Account,
            reminderOptOut: true);
        var channelOptOut = await AddCustomerAsync(fixture, "COMM-CHANNEL-OUT", CustomerType.CashCod,
            allowEmail: false);
        await RecordAsync(fixture, cashInactive, 1, MovementType.Out, 4);
        await RecordAsync(fixture, zero, 1, MovementType.Out, 3);
        await RecordAsync(fixture, zero, 1, MovementType.In, 3);
        await RecordAsync(fixture, creditOnly, 1, MovementType.In, 8);
        await RecordAsync(fixture, automaticOptOut, 1, MovementType.Out, 2);
        await RecordAsync(fixture, channelOptOut, 1, MovementType.Out, 6);
        await MutateAsync(fixture, async db =>
        {
            var customer = await db.Customers.SingleAsync(x => x.Id == cashInactive);
            customer.IsActive = false;
            customer.Revision++;
            await db.SaveChangesAsync();
        });

        await using var provider = Provider(fixture.Database.ConnectionString, admin);
        var service = provider.GetRequiredService<ICommunicationService>();
        var prepared = await service.PrepareAsync(new(Guid.NewGuid(), CommunicationRunKind.Scheduled,
            Task20Fixture.Today, "eligibility-main", $"scheduled:{Guid.NewGuid():N}"));
        var detail = await service.GetRunAsync(prepared.RunId);

        Assert.Equal((14, 5, 0, 9), (detail.Run.MessageCount, detail.Run.EligibleCount,
            detail.Run.BlockedCount, detail.Run.SkippedCount));
        AssertCustomerReasons(detail, fixture.CustomerId, null, null);
        AssertCustomerReasons(detail, cashInactive, null, null);
        AssertCustomerReasons(detail, zero, "NO_POSITIVE_OUTSTANDING", "NO_POSITIVE_OUTSTANDING");
        AssertCustomerReasons(detail, creditOnly, "NO_POSITIVE_OUTSTANDING", "NO_POSITIVE_OUTSTANDING");
        AssertCustomerReasons(detail, automaticOptOut, "AUTOMATIC_OPT_OUT", "AUTOMATIC_OPT_OUT");
        AssertCustomerReasons(detail, channelOptOut, "CHANNEL_OPT_OUT", null);

        var mixedEmail = Assert.Single(detail.Messages, x => x.CustomerId == fixture.CustomerId &&
            x.Channel == CommunicationChannel.Email);
        var mixedPreview = await service.GetPreviewAsync(new(prepared.RunId, prepared.Revision, mixedEmail.MessageId));
        Assert.Equal(new long[] { 5, -2 }, mixedPreview.Balances.Select(x => x.Quantity));
        Assert.Contains("Blue Bin: 5", mixedPreview.Body);
        Assert.DoesNotContain("Small Bin: -2", mixedPreview.Body);
        var inactiveSms = Assert.Single(detail.Messages, x => x.CustomerId == cashInactive &&
            x.Channel == CommunicationChannel.Sms);
        Assert.Contains("Inactive customer", (await service.GetPreviewAsync(
            new(prepared.RunId, prepared.Revision, inactiveSms.MessageId))).Body);

        var addedCustomer = await AddCustomerAsync(fixture, "COMM-ADDED", CustomerType.Account);
        await MutateAsync(fixture, async db =>
        {
            var settings = await db.CommunicationSettings.SingleAsync();
            settings.SmsProvider = CommunicationSmsProviderKind.None;
            settings.Revision++;
            await db.SaveChangesAsync();
        });
        var refreshed = await service.RefreshAsync(new(Guid.NewGuid(), prepared.RunId, prepared.Revision));
        var changed = await service.GetRunAsync(refreshed.RunId);
        Assert.Equal(2, changed.Changes.AddedCount);
        Assert.Equal(0, changed.Changes.RemovedCount);
        Assert.Equal(3, changed.Changes.EligibilityChangedCount);
        Assert.All(changed.Changes.Items.Where(x => x.EligibilityChanged),
            x => Assert.Equal("PROVIDER_SUPPRESSED", x.CurrentReasonCode));
        AssertCustomerReasons(changed, addedCustomer, "NO_POSITIVE_OUTSTANDING", "NO_POSITIVE_OUTSTANDING");

        var repeated = await service.RefreshAsync(new(Guid.NewGuid(), refreshed.RunId, refreshed.Revision));
        var unchanged = await service.GetRunAsync(repeated.RunId);
        Assert.Equal((0, 0, 0, 0, 16), (unchanged.Changes.AddedCount, unchanged.Changes.RemovedCount,
            unchanged.Changes.ContentChangedCount, unchanged.Changes.EligibilityChangedCount,
            unchanged.Changes.UnchangedCount));
        await using var verify = await ContextAsync(fixture);
        Assert.Equal(0, await verify.CommunicationAttempts.CountAsync());
        Assert.Equal(0, await verify.ReminderDeliveries.CountAsync());
    }

    [Fact]
    public async Task Read_contract_enforces_roles_and_fails_closed_on_inconsistent_persisted_revision()
    {
        await using var fixture = await ReadyFixtureAsync();
        var (admin, _, operatorAccount, viewer) = await SeedActorsAndPlanningDataAsync(fixture);
        await using var adminProvider = Provider(fixture.Database.ConnectionString, admin);
        var service = adminProvider.GetRequiredService<ICommunicationService>();
        var prepared = await service.PrepareAsync(new(Guid.NewGuid(), CommunicationRunKind.Manual,
            Task20Fixture.Today, "business-main", $"manual:{Guid.NewGuid():N}"));

        var adminHistory = await service.GetHistoryAsync();
        _ = await service.GetNeedsAttentionAsync();
        var persisted = Assert.Single(adminHistory, x =>
            x.Identity.RunId == prepared.RunId && x.CustomerId == fixture.CustomerId &&
            x.Channel == CommunicationChannel.Email);
        _ = await service.GetPreviewAsync(persisted.Identity);

        await using var operatorProvider = Provider(fixture.Database.ConnectionString, operatorAccount);
        var operatorService = operatorProvider.GetRequiredService<ICommunicationService>();
        _ = await operatorService.GetHistoryAsync();
        _ = await operatorService.GetNeedsAttentionAsync();
        _ = await operatorService.GetPreviewAsync(persisted.Identity);

        await using (var verifyViewer = await ContextAsync(fixture))
            Assert.Equal(UserRole.Viewer, (await verifyViewer.UserAccounts.SingleAsync(x => x.Id == viewer.Id)).Role);
        await using var viewerProvider = Provider(fixture.Database.ConnectionString, viewer);
        var viewerService = viewerProvider.GetRequiredService<ICommunicationService>();
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => viewerService.GetRunsAsync());
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => viewerService.GetHistoryAsync());
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => viewerService.GetNeedsAttentionAsync());
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => viewerService.GetPreviewAsync(persisted.Identity));
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.GetPreviewAsync(
            persisted.Identity with { RunId = Guid.NewGuid() }));

        await MutateAsync(fixture, db => db.CommunicationRunRevisions
            .Where(x => x.RunId == prepared.RunId && x.Revision == prepared.Revision)
            .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.MessageCount, x => x.MessageCount + 1)));
        var failure = await Assert.ThrowsAsync<InvalidOperationException>(() => service.GetRunAsync(prepared.RunId));
        Assert.Contains("incomplete or inconsistent", failure.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Persisted_held_evidence_is_readable_while_revision_aggregate_corruption_still_fails_closed()
    {
        await using var fixture = await ReadyFixtureAsync();
        var (admin, _, _, _) = await SeedActorsAndPlanningDataAsync(fixture);
        await using var provider = Provider(fixture.Database.ConnectionString, admin);
        var service = provider.GetRequiredService<ICommunicationService>();
        var prepared = await service.PrepareAsync(new(Guid.NewGuid(), CommunicationRunKind.Manual,
            Task20Fixture.Today, "held-main", $"manual:{Guid.NewGuid():N}"));

        Guid heldMessageId;
        await using (var db = await ContextAsync(fixture))
        {
            heldMessageId = await db.CommunicationMessages
                .Where(x => x.RunId == prepared.RunId && x.CustomerId == fixture.CustomerId &&
                    x.Channel == CommunicationChannel.Email)
                .Select(x => x.Id).SingleAsync();
            await db.CommunicationMessageRevisions
                .Where(x => x.MessageId == heldMessageId && x.RunRevision == prepared.Revision)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.Eligibility, CommunicationEligibilityState.Held)
                    .SetProperty(x => x.ReasonCode, "APPROVAL_REVALIDATION_REQUIRED"));
            await db.CommunicationRunRevisions
                .Where(x => x.RunId == prepared.RunId && x.Revision == prepared.Revision)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.EligibleCount, x => x.EligibleCount - 1));
        }

        var identity = new CommunicationRecordIdentity(prepared.RunId, prepared.Revision, heldMessageId);
        var heldHistory = Assert.Single(await service.GetHistoryAsync(), x => x.Identity == identity);
        Assert.Equal(CommunicationRecordState.Held, heldHistory.State);
        Assert.Equal(CommunicationEligibilityState.Held, heldHistory.Eligibility);
        Assert.Equal(identity, Assert.Single(await service.GetNeedsAttentionAsync(), x => x.Identity == identity).Identity);
        Assert.Equal(CommunicationEligibilityState.Held, (await service.GetPreviewAsync(identity)).Eligibility);

        await MutateAsync(fixture, db => db.CommunicationRunRevisions
            .Where(x => x.RunId == prepared.RunId && x.Revision == prepared.Revision)
            .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.SkippedCount, x => x.SkippedCount + 1)));
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.GetHistoryAsync());
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.GetNeedsAttentionAsync());
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.GetPreviewAsync(identity));
    }

    [Theory]
    [InlineData("cross-channel")]
    [InlineData("incomplete-bindings")]
    [InlineData("list-fingerprint")]
    public async Task History_accepts_valid_approval_evidence_and_rejects_malformed_bindings(string corruption)
    {
        await using var fixture = await ReadyFixtureAsync();
        var (admin, _, _, _) = await SeedActorsAndPlanningDataAsync(fixture);
        await using var provider = Provider(fixture.Database.ConnectionString, admin);
        var service = provider.GetRequiredService<ICommunicationService>();
        var prepared = await service.PrepareAsync(new(Guid.NewGuid(), CommunicationRunKind.Manual,
            Task20Fixture.Today, "approval-history", $"manual:{Guid.NewGuid():N}"));
        var approved = await service.ApproveAsync(new(Guid.NewGuid(), prepared.RunId, prepared.Revision,
            CommunicationChannel.Email));
        var approvalId = Assert.IsType<Guid>(approved.ApprovalId);

        Assert.Contains(await service.GetHistoryAsync(), x => x.Identity.RunId == prepared.RunId &&
            x.Channel == CommunicationChannel.Email &&
            x.State == CommunicationRecordState.ApprovedForRevision);

        await MutateAsync(fixture, db => corruption switch
        {
            "cross-channel" => db.CommunicationApprovalDecisions.Where(x => x.Id == approvalId)
                .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.Channel, CommunicationChannel.Sms)),
            "incomplete-bindings" => db.CommunicationMessageApprovalBindings
                .Where(x => x.ApprovalId == approvalId).ExecuteDeleteAsync(),
            "list-fingerprint" => db.CommunicationApprovalDecisions.Where(x => x.Id == approvalId)
                .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.ListFingerprint, new string('F', 64))),
            _ => throw new ArgumentOutOfRangeException(nameof(corruption))
        });

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.GetHistoryAsync());
    }

    [Fact]
    public async Task History_and_attention_preserve_exact_revisions_use_semantic_ties_and_create_no_attempts()
    {
        await using var fixture = await ReadyFixtureAsync(includeCredit: true);
        var (admin, _, _, _) = await SeedActorsAndPlanningDataAsync(fixture);
        var alpha = await AddCustomerAsync(fixture, "AAA-COMM", CustomerType.Account);
        var optedOut = await AddCustomerAsync(fixture, "BBB-COMM", CustomerType.CashCod,
            reminderOptOut: true);
        await RecordAsync(fixture, alpha, 1, MovementType.Out, 2);
        await RecordAsync(fixture, optedOut, 1, MovementType.Out, 3);

        await using var provider = Provider(fixture.Database.ConnectionString, admin);
        var service = provider.GetRequiredService<ICommunicationService>();
        var prepared = await service.PrepareAsync(new(Guid.NewGuid(), CommunicationRunKind.Scheduled,
            Task20Fixture.Today, "history-main", $"scheduled:{Guid.NewGuid():N}"));
        await service.ApproveAsync(new(Guid.NewGuid(), prepared.RunId, prepared.Revision,
            CommunicationChannel.Email));

        var before = await service.GetHistoryAsync();
        var original = Assert.Single(before, x => x.Identity.RunId == prepared.RunId &&
            x.Identity.RunRevision == prepared.Revision && x.CustomerId == fixture.CustomerId &&
            x.Channel == CommunicationChannel.Email);
        Assert.Equal(CommunicationRecordState.ApprovedForRevision, original.State);
        var originalPreview = await service.GetPreviewAsync(original.Identity);

        await MutateAsync(fixture, async db =>
        {
            var customer = await db.Customers.SingleAsync(x => x.Id == fixture.CustomerId);
            customer.Name = "Changed after historical revision";
            customer.Email = "changed-after-history@example.test";
            customer.MobileNumber = string.Empty;
            customer.Revision++;
            var settings = await db.CommunicationSettings.SingleAsync();
            settings.EmailProvider = CommunicationEmailProviderKind.None;
            settings.Revision++;
            await db.SaveChangesAsync();
        });
        await RecordAsync(fixture, fixture.CustomerId, 1, MovementType.Out, 4);
        var refreshed = await service.RefreshAsync(new(Guid.NewGuid(), prepared.RunId, prepared.Revision));

        var history = await service.GetHistoryAsync();
        var runHistory = history.Where(x => x.Identity.RunId == prepared.RunId).ToArray();
        Assert.Equal(16, runHistory.Length);
        Assert.All(runHistory.Take(8), x => Assert.Equal(refreshed.Revision, x.Identity.RunRevision));
        Assert.Equal(
            runHistory.Take(8).OrderBy(x => x.CustomerCode, StringComparer.OrdinalIgnoreCase)
                .ThenBy(x => x.CustomerCode, StringComparer.Ordinal)
                .ThenBy(x => x.CustomerId).ThenBy(x => x.Channel).Select(x => x.Identity),
            runHistory.Take(8).Select(x => x.Identity));

        var persistedOriginal = await service.GetPreviewAsync(original.Identity);
        Assert.Equal(originalPreview.CustomerName, persistedOriginal.CustomerName);
        Assert.Equal(originalPreview.Destination, persistedOriginal.Destination);
        Assert.Equal(originalPreview.Body, persistedOriginal.Body);
        Assert.Equal(originalPreview.ContentFingerprint, persistedOriginal.ContentFingerprint);
        var current = Assert.Single(runHistory, x => x.Identity.RunRevision == refreshed.Revision &&
            x.CustomerId == fixture.CustomerId && x.Channel == CommunicationChannel.Email);
        var currentPreview = await service.GetPreviewAsync(current.Identity);
        Assert.Equal("Changed after historical revision", currentPreview.CustomerName);
        Assert.Equal("changed-after-history@example.test", currentPreview.Destination);
        Assert.NotEqual(originalPreview.Body, currentPreview.Body);

        var attention = await service.GetNeedsAttentionAsync();
        Assert.NotEmpty(attention);
        Assert.All(attention, x => Assert.Contains(x.Eligibility,
            new[] { CommunicationEligibilityState.Blocked, CommunicationEligibilityState.Held }));
        Assert.Contains(attention, x => x.Identity.RunId == prepared.RunId &&
            x.Identity.RunRevision == refreshed.Revision && x.ReasonCode == "PROVIDER_SUPPRESSED");
        Assert.Contains(attention, x => x.Identity.RunId == prepared.RunId &&
            x.Identity.RunRevision == refreshed.Revision && x.CustomerId == fixture.CustomerId &&
            x.Channel == CommunicationChannel.Sms && x.ReasonCode == "DESTINATION_MISSING");
        Assert.DoesNotContain(attention, x => x.ReasonCode is
            "NO_POSITIVE_OUTSTANDING" or "AUTOMATIC_OPT_OUT" or "CHANNEL_OPT_OUT");
        Assert.Contains(history, x => x.CustomerId == optedOut && x.ReasonCode == "AUTOMATIC_OPT_OUT" &&
            x.State == CommunicationRecordState.Excluded);

        await using var verify = await ContextAsync(fixture);
        Assert.Equal(0, await verify.CommunicationAttempts.CountAsync());
        Assert.Equal(0, await verify.ReminderDeliveries.CountAsync());
    }

    [Fact]
    public async Task Prepare_and_settings_commands_replay_exactly_and_reject_changed_payloads()
    {
        await using var fixture = await ReadyFixtureAsync();
        var (admin, _, _, _) = await SeedActorsAndPlanningDataAsync(fixture);
        await using var provider = Provider(fixture.Database.ConnectionString, admin);
        var communications = provider.GetRequiredService<ICommunicationService>();
        var operation = Guid.NewGuid();
        var request = new PrepareCommunicationRunRequest(operation, CommunicationRunKind.Manual,
            Task20Fixture.Today, "business-main", $"manual:{Guid.NewGuid():N}");
        var firstRun = await communications.PrepareAsync(request);
        var replayRun = await communications.PrepareAsync(request);
        Assert.Equal(firstRun, replayRun);
        await Assert.ThrowsAsync<InvalidOperationException>(() => communications.PrepareAsync(
            request with { ScopeKey = "changed-scope" }));

        var settings = provider.GetRequiredService<ICommunicationSettingsService>();
        var before = await settings.GetAsync();
        var settingsOperation = Guid.NewGuid();
        var save = new SaveCommunicationSettingsRequest(settingsOperation, before.Revision,
            CommunicationDefaultChannels.Sms, before.Mode, before.ScheduleDay,
            before.ScheduleLocalTime, before.TimeZoneId, before.EmailProvider, before.SmsProvider);
        var firstSettings = await settings.SaveAsync(save);
        var replaySettings = await settings.SaveAsync(save);
        Assert.Equal(firstSettings, replaySettings);
        await Assert.ThrowsAsync<InvalidOperationException>(() => settings.SaveAsync(
            save with { DefaultChannels = CommunicationDefaultChannels.Email }));
    }

    [Fact]
    public async Task Operator_permissions_default_on_are_independent_idempotent_and_absence_fails_closed()
    {
        await using var fixture = await ReadyFixtureAsync();
        var (admin, _, _, _) = await SeedActorsAndPlanningDataAsync(fixture);
        await using var provider = Provider(fixture.Database.ConnectionString, admin);
        await provider.GetRequiredService<IUserService>().CreateUserAsync(
            "comm-operator", "Communications Operator", "Temporary!42", UserRole.Operator);
        var settings = provider.GetRequiredService<ICommunicationSettingsService>();
        var initial = Assert.Single(await settings.GetPermissionsAsync(), x => x.Username == "comm-operator");
        Assert.True(initial.CanPrepareManual);
        Assert.True(initial.CanApproveScheduled);

        var operation = Guid.NewGuid();
        var request = new SaveCommunicationPermissionRequest(operation, initial.UserId, initial.Revision,
            CanPrepareManual: false, CanApproveScheduled: true);
        var changed = await settings.SavePermissionAsync(request);
        var replay = await settings.SavePermissionAsync(request);
        Assert.Equal(changed, replay);
        Assert.False(changed.CanPrepareManual);
        Assert.True(changed.CanApproveScheduled);
        await Assert.ThrowsAsync<InvalidOperationException>(() => settings.SavePermissionAsync(
            request with { CanApproveScheduled = false }));

        UserAccount missing;
        await using (var db = await ContextAsync(fixture))
        {
            missing = Actor("comm-operator-missing");
            missing.Role = UserRole.Operator;
            db.UserAccounts.Add(missing);
            await db.SaveChangesAsync();
        }
        await using var missingProvider = Provider(fixture.Database.ConnectionString, missing);
        _ = await missingProvider.GetRequiredService<ICommunicationService>().GetRunsAsync();
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            missingProvider.GetRequiredService<ICommunicationService>().PrepareAsync(new(
                Guid.NewGuid(), CommunicationRunKind.Manual, Task20Fixture.Today,
                "business-main", $"manual:{Guid.NewGuid():N}")));
        await Assert.ThrowsAsync<Microsoft.Data.Sqlite.SqliteException>(() => fixture.ExecuteAsync(
            $"UPDATE CommunicationUserPermissions SET CanPrepareManual=2 WHERE UserId={initial.UserId};"));
    }

    [Fact]
    public async Task Concurrent_scheduled_cycle_creation_has_one_owner_and_exact_retry_is_safe()
    {
        await using var fixture = await ReadyFixtureAsync();
        var (admin, _, _, _) = await SeedActorsAndPlanningDataAsync(fixture);
        await using var providerA = Provider(fixture.Database.ConnectionString, admin);
        await using var providerB = Provider(fixture.Database.ConnectionString, admin);
        var operationA = Guid.NewGuid();
        var operationB = Guid.NewGuid();
        var cycle = $"scheduled:{Guid.NewGuid():N}";
        var attempts = await Task.WhenAll(
            CaptureAsync(() => providerA.GetRequiredService<ICommunicationService>().PrepareAsync(new(
                operationA, CommunicationRunKind.Scheduled, Task20Fixture.Today, "weekly-main", cycle))),
            CaptureAsync(() => providerB.GetRequiredService<ICommunicationService>().PrepareAsync(new(
                operationB, CommunicationRunKind.Scheduled, Task20Fixture.Today, "weekly-main", cycle))));
        var winner = Assert.Single(attempts, x => x.Result is not null).Result!;
        Assert.Single(attempts, x => x.Error is not null);
        var winningOperation = winner == attempts[0].Result ? operationA : operationB;
        var winningProvider = winner == attempts[0].Result ? providerA : providerB;
        var replay = await winningProvider.GetRequiredService<ICommunicationService>().PrepareAsync(new(
            winningOperation, CommunicationRunKind.Scheduled, Task20Fixture.Today, "weekly-main", cycle));
        Assert.Equal(winner.RunId, replay.RunId);
        await using var verify = await ContextAsync(fixture);
        Assert.Equal(1, await verify.CommunicationActiveCycles.CountAsync(x => x.ScopeKey == "weekly-main"));
    }

    private static async Task<(CommunicationCommandResult? Result, Exception? Error)> CaptureAsync(
        Func<Task<CommunicationCommandResult>> action)
    {
        try { return (await action(), null); }
        catch (Exception exception) { return (null, exception); }
    }

    private static async Task<Task20Fixture> ReadyFixtureAsync(bool includeCredit = false)
    {
        var fixture = await Task20Fixture.CreateAsync();
        using (var ready = await fixture.Coordinator().StartAsync()) Assert.Equal(19, ready.SchemaVersion);
        await fixture.Movements.SaveSingleAsync(fixture.Single(5));
        if (includeCredit)
            await fixture.Movements.SaveSingleAsync(new(Guid.NewGuid(), Task20Fixture.Today,
                MovementType.In, fixture.CustomerId, 2, 2, "credit", null));
        return fixture;
    }

    private static async Task<(UserAccount A, UserAccount B, UserAccount Operator, UserAccount Viewer)>
        SeedActorsAndPlanningDataAsync(Task20Fixture fixture)
    {
        await using var db = await ContextAsync(fixture);
        var customer = await db.Customers.SingleAsync(x => x.Id == fixture.CustomerId);
        customer.Email = "customer@example.test";
        customer.MobileNumber = "0400000000";
        customer.AllowEmailReminders = true;
        customer.AllowSmsReminders = true;
        var settings = await db.CommunicationSettings.SingleAsync();
        settings.EmailProvider = CommunicationEmailProviderKind.SecureSmtp;
        settings.SmsProvider = CommunicationSmsProviderKind.Texto;
        var a = Actor("comm-admin-a");
        var b = Actor("comm-admin-b");
        var operatorAccount = Actor("comm-operator-reader");
        operatorAccount.Role = UserRole.Operator;
        var viewer = Actor("comm-viewer");
        viewer.Role = UserRole.Viewer;
        db.UserAccounts.AddRange(a, b, operatorAccount, viewer);
        await db.SaveChangesAsync();
        return (a, b, operatorAccount, viewer);
    }

    private static UserAccount Actor(string username) => new()
    {
        Username = username, DisplayName = username, PasswordHash = "x", PasswordSalt = "x",
        Role = UserRole.Administrator, IsActive = true, AuthorizationRevision = 1
    };

    private static ServiceProvider Provider(string connectionString, UserAccount actor)
    {
        var services = new ServiceCollection();
        services.AddDbContextFactory<BinTrackerDbContext>(options => options.UseSqlite(connectionString)
            .AddInterceptors(SqliteUtf16Length.ConnectionInterceptor.Instance));
        services.AddSingleton<IBusinessClock>(new FixedClock());
        services.AddSingleton<IClientContext>(new Client());
        services.AddSingleton<ITransactionalOperationalMovementProjectionAuthority>(
            new SqliteOperationalMovementProjectionAuthority(connectionString));
        services.AddSingleton<IOperationalMovementProjectionAuthority>(sp =>
            sp.GetRequiredService<ITransactionalOperationalMovementProjectionAuthority>());
        services.AddBinTrackerServices();
        var provider = services.BuildServiceProvider();
        provider.GetRequiredService<UserSession>().SignIn(actor);
        return provider;
    }

    private static async Task<BinTrackerDbContext> ContextAsync(Task20Fixture fixture)
    {
        var options = new DbContextOptionsBuilder<BinTrackerDbContext>()
            .UseSqlite(fixture.Database.ConnectionString)
            .AddInterceptors(SqliteUtf16Length.ConnectionInterceptor.Instance).Options;
        var db = new BinTrackerDbContext(options);
        await db.Database.OpenConnectionAsync();
        return db;
    }

    private static async Task MutateAsync(Task20Fixture fixture,
        Func<BinTrackerDbContext, Task> mutation)
    {
        await using var db = await ContextAsync(fixture);
        await mutation(db);
    }

    private static async Task RemoveSnapshotAsync(
        Task20Fixture fixture, Guid runId, long revision)
    {
        await using var db = await ContextAsync(fixture);
        var messageIds = await db.CommunicationMessages.Where(x => x.RunId == runId)
            .Select(x => x.Id).ToListAsync();
        await db.CommunicationMessageBalances
            .Where(x => messageIds.Contains(x.MessageId) && x.RunRevision == revision)
            .ExecuteDeleteAsync();
        await db.CommunicationMessageRevisions
            .Where(x => messageIds.Contains(x.MessageId) && x.RunRevision == revision)
            .ExecuteDeleteAsync();
        await db.CommunicationRunRevisions
            .Where(x => x.RunId == runId && x.Revision == revision)
            .ExecuteDeleteAsync();
    }

    private static async Task<long> DataVersionAsync(BinTrackerDbContext db)
    {
        await using var command = db.Database.GetDbConnection().CreateCommand();
        command.CommandText = "PRAGMA data_version";
        return Convert.ToInt64(await command.ExecuteScalarAsync());
    }

    private static async Task<int> AddCustomerAsync(Task20Fixture fixture, string code, CustomerType type,
        bool isActive = true, bool reminderOptOut = false, bool allowEmail = true, bool allowSms = true)
    {
        await using var db = await ContextAsync(fixture);
        var customer = new Customer
        {
            CustomerCode = code, Name = code, CustomerType = type, IsActive = isActive,
            ReminderOptOut = reminderOptOut, AllowEmailReminders = allowEmail,
            AllowSmsReminders = allowSms, Email = $"{code.ToLowerInvariant()}@example.test",
            MobileNumber = "0400000000"
        };
        db.Customers.Add(customer);
        await db.SaveChangesAsync();
        return customer.Id;
    }

    private static async Task RecordAsync(Task20Fixture fixture, int customerId, int containerTypeId,
        MovementType type, int quantity) =>
        _ = await fixture.Movements.SaveSingleAsync(new(Guid.NewGuid(), Task20Fixture.Today, type,
            customerId, containerTypeId, quantity, "communications-eligibility", null));

    private static void AssertCustomerReasons(CommunicationRunDetail detail, int customerId,
        string? emailReason, string? smsReason)
    {
        var messages = detail.Messages.Where(x => x.CustomerId == customerId).ToArray();
        Assert.Equal(2, messages.Length);
        Assert.Equal(emailReason, Assert.Single(messages, x => x.Channel == CommunicationChannel.Email).ReasonCode);
        Assert.Equal(smsReason, Assert.Single(messages, x => x.Channel == CommunicationChannel.Sms).ReasonCode);
    }

    private sealed class FixedClock : IBusinessClock
    {
        public DateTime UtcNow => new(2026, 9, 5, 3, 4, 5, DateTimeKind.Utc);
        public DateTime LocalNow => UtcNow;
        public DateOnly Today => Task20Fixture.Today;
        public string TimeZoneId => "UTC";
    }

    private sealed class Client : IClientContext
    {
        public string ClientInstanceId => "communications-tests";
        public string DeviceName => "communications-test-device";
    }
}
