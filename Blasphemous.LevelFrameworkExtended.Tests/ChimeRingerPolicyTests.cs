using Blasphemous.LevelFrameworkExtended.Components;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace Blasphemous.LevelFrameworkExtended.ChimeRingerPolicyTests;

/// <summary>
/// Drives the Unity-free Chime policy through its production activation and bell entry points.
/// The recording port is the game-facing boundary; no Unity object or Harmony patch runs here.
/// </summary>
public class ChimeRingerPolicyTests
{
    private const string Scene = "D03Z02S01_LOGIC";

    [Fact]
    public void SupportedPlacementInstallsAndVerifiesGuardBeforeActivationAndStaysQuiet()
    {
        RecordingChimePort port = new();

        EnemyActivationPlan plan = Activate(port);

        Assert.Equal(EnemyActivationDecision.Activate, plan.Decision);
        Assert.Equal(new[] { "install", "verify", "activate" }, port.Events);
        Assert.NotNull(port.ActiveGuard);
        Assert.Equal(1, port.AnimatorObservationCount);
        Assert.Empty(port.Diagnostics);

        Ring(port);

        Assert.Equal(1, port.DispatchCount);
        Assert.Equal(new[] { "dispatch:SHOCK:instance-1", "call-audio" }, port.BellEvents);
        Assert.Empty(port.Diagnostics);
    }

    [Fact]
    public void SupportedOriginalRunsExactlyOncePerBellAndLeavesCallerAudioAfterDispatch()
    {
        RecordingChimePort port = new();
        Activate(port);

        Ring(port);
        Ring(port);
        Ring(port);

        Assert.Equal(3, port.DispatchCount);
        Assert.Equal(
            new[]
            {
                "dispatch:SHOCK:instance-1", "call-audio",
                "dispatch:SHOCK:instance-1", "call-audio",
                "dispatch:SHOCK:instance-1", "call-audio",
            },
            port.BellEvents);
        Assert.Equal(3, port.ObservationCount);
        Assert.Empty(port.Diagnostics);
    }

    [Fact]
    public void OriginalNullReferenceFromSupportedPathIsNotCaughtOrTurnedIntoSuppression()
    {
        RecordingChimePort port = new();
        Activate(port);
        NullReferenceException defect = new("defect inside original trap dispatch");

        bool allowed = port.ActiveGuard!.ShouldDispatch();
        Exception? observed = Record.Exception(() =>
        {
            if (allowed)
                throw defect;
        });

        Assert.True(allowed);
        Assert.Same(defect, observed);
        Assert.Empty(port.Diagnostics);
    }

    [Fact]
    public void InitializedEmptyOrNonMatchingTrapListIsAHarmlessSupportedOriginalCall()
    {
        RecordingChimePort port = new();
        port.Linkage.Traps = new[]
        {
            Target("OTHER", targetUsable: false, facilitiesUsable: false),
        };
        Activate(port);

        Ring(port);

        Assert.Equal(1, port.DispatchCount);
        Assert.Equal(new[] { "dispatch:SHOCK:instance-1", "call-audio" }, port.BellEvents);
        Assert.Empty(port.Diagnostics);

        port.Linkage.Traps = Array.Empty<ChimeTrapTargetObservation>();
        Ring(port);

        Assert.Equal(2, port.DispatchCount);
        Assert.Empty(port.Diagnostics);
    }

    [Fact]
    public void AnyUnusableMatchingTrapSuppressesWholeDispatchWhileNonMatchingDefectsAreIrrelevant()
    {
        RecordingChimePort port = new();
        port.Linkage.Traps = new[]
        {
            Target("SHOCK", targetUsable: true, facilitiesUsable: true),
            Target("OTHER", targetUsable: false, facilitiesUsable: false),
        };
        Activate(port);
        Ring(port);
        Assert.Equal(1, port.DispatchCount);

        port.Linkage.Traps = new[]
        {
            Target("SHOCK", targetUsable: true, facilitiesUsable: true),
            Target("SHOCK", targetUsable: false, facilitiesUsable: true),
        };
        port.BellEvents.Clear();
        Ring(port);

        Assert.Equal(1, port.DispatchCount);
        Assert.Equal(new[] { "call-audio" }, port.BellEvents);
        ChimeDiagnostic warning = Assert.Single(port.Diagnostics);
        Assert.Equal(ChimeDiagnosticCategory.TrapTargetUnavailable, warning.Category);
    }

    [Fact]
    public void MissingMatchingTrapEntryAndUnusableFacilitiesHaveDistinctSuppressionCategories()
    {
        RecordingChimePort port = new();
        port.Linkage.Traps = new ChimeTrapTargetObservation[] { null! };
        Activate(port);

        Ring(port);

        Assert.Equal(0, port.DispatchCount);
        Assert.Equal(new[] { "call-audio" }, port.BellEvents);
        Assert.Equal(ChimeDiagnosticCategory.TrapTargetUnavailable, Assert.Single(port.Diagnostics).Category);

        port.Linkage.Traps = new[]
        {
            Target("SHOCK", targetUsable: true, facilitiesUsable: false),
        };
        Ring(port);

        Assert.Equal(0, port.DispatchCount);
        ChimeDiagnostic second = port.Diagnostics[1];
        Assert.Equal(ChimeDiagnosticCategory.TrapFacilitiesUnavailable, second.Category);
        Assert.Equal(TrapProviderState.Ready, second.ProviderState);
    }

    [Theory]
    [InlineData((int)ProviderFault.MissingTriggerer, (int)ChimeDiagnosticCategory.MissingTriggerer, (int)TrapProviderState.Missing)]
    [InlineData((int)ProviderFault.MissingManager, (int)ChimeDiagnosticCategory.MissingManager, (int)TrapProviderState.Missing)]
    [InlineData((int)ProviderFault.TriggererDisabled, (int)ChimeDiagnosticCategory.ProviderDisabled, (int)TrapProviderState.Disabled)]
    [InlineData((int)ProviderFault.ManagerDisabled, (int)ChimeDiagnosticCategory.ProviderDisabled, (int)TrapProviderState.Disabled)]
    [InlineData((int)ProviderFault.TriggererInactive, (int)ChimeDiagnosticCategory.ProviderInactive, (int)TrapProviderState.Inactive)]
    [InlineData((int)ProviderFault.ManagerInactive, (int)ChimeDiagnosticCategory.ProviderInactive, (int)TrapProviderState.Inactive)]
    [InlineData((int)ProviderFault.ManagerWrongScene, (int)ChimeDiagnosticCategory.WrongSceneScope, (int)TrapProviderState.WrongScene)]
    [InlineData((int)ProviderFault.TriggererWrongScene, (int)ChimeDiagnosticCategory.WrongSceneScope, (int)TrapProviderState.WrongScene)]
    [InlineData((int)ProviderFault.ManagerSceneUnknown, (int)ChimeDiagnosticCategory.WrongSceneScope, (int)TrapProviderState.WrongScene)]
    [InlineData((int)ProviderFault.UninitializedList, (int)ChimeDiagnosticCategory.UninitializedProvider, (int)TrapProviderState.Uninitialized)]
    [InlineData((int)ProviderFault.UnreadableList, (int)ChimeDiagnosticCategory.ObservationUnavailable, (int)TrapProviderState.Unknown)]
    [InlineData((int)ProviderFault.OwnerDestroyed, (int)ChimeDiagnosticCategory.OwnerUnavailable, (int)TrapProviderState.Unknown)]
    public void UnavailableLinkageSuppressesOnlyTrapDispatchWithWarn(
        int faultValue,
        int categoryValue,
        int stateValue)
    {
        ProviderFault fault = (ProviderFault)faultValue;
        ChimeDiagnosticCategory category = (ChimeDiagnosticCategory)categoryValue;
        TrapProviderState state = (TrapProviderState)stateValue;
        RecordingChimePort port = new();
        Activate(port);
        ProviderFaultExtensions.Apply(fault, port.Linkage);

        Ring(port);

        Assert.Equal(0, port.DispatchCount);
        Assert.Equal(new[] { "call-audio" }, port.BellEvents);
        ChimeDiagnostic warning = Assert.Single(port.Diagnostics);
        Assert.Equal(ChimeDiagnosticSeverity.Warning, warning.Severity);
        Assert.Equal(ChimeDiagnosticMode.TrapDispatchSkipped, warning.Mode);
        Assert.Equal(category, warning.Category);
        Assert.Equal(state, warning.ProviderState);
        Assert.Equal("bell-1", warning.Identity);
        Assert.Equal("enemy-brassRinger", warning.TypeId);
        Assert.Equal(Scene, warning.ActiveScene);
        Assert.Equal(1, warning.Count);
        Assert.False(warning.IsRepeatSummary);
    }

    [Fact]
    public void MissingOrThrowingObservationSuppressesWithoutReachingOriginalOrThrowing()
    {
        RecordingChimePort port = new();
        Activate(port);
        port.ThrowsWhileObserving = true;

        Ring(port);

        Assert.Equal(0, port.DispatchCount);
        Assert.Equal(new[] { "call-audio" }, port.BellEvents);
        Assert.Equal(ChimeDiagnosticCategory.ObservationUnavailable, Assert.Single(port.Diagnostics).Category);

        port.ThrowsWhileObserving = false;
        port.ObservationIsNull = true;
        Ring(port);

        Assert.Equal(0, port.DispatchCount);
        Assert.Equal(2, port.Diagnostics.Count);
        Assert.All(port.Diagnostics, d => Assert.Equal(ChimeDiagnosticCategory.ObservationUnavailable, d.Category));
    }

    [Fact]
    public void LateReadinessRecoversWithoutPermanentNegativeCacheAndLossWarnsAgain()
    {
        RecordingChimePort port = new();
        port.Linkage.ManagerPresent = false;
        Activate(port);

        Ring(port);
        Ring(port);
        Assert.Equal(0, port.DispatchCount);
        Assert.Equal(2, port.Diagnostics.Count);
        Assert.True(port.Diagnostics[1].IsRepeatSummary);
        Assert.Equal(ChimeTrapGuard.RepeatSummaryAt, port.Diagnostics[1].Count);

        port.Linkage.ManagerPresent = true;
        Ring(port);
        Ring(port);
        Assert.Equal(2, port.DispatchCount);
        Assert.Equal(2, port.Diagnostics.Count);
        Assert.Equal(4, port.ObservationCount);

        port.Linkage.ManagerPresent = false;
        Ring(port);
        Assert.Equal(2, port.DispatchCount);
        Assert.Equal(3, port.Diagnostics.Count);
        Assert.Equal(ChimeDiagnosticCategory.MissingManager, port.Diagnostics[2].Category);
    }

    [Fact]
    public void PositiveToNegativeDisableAndNegativeToPositiveReenableReevaluateEachBell()
    {
        RecordingChimePort port = new();
        Activate(port);
        Ring(port);
        Assert.Equal(1, port.DispatchCount);

        port.Linkage.ManagerEnabled = false;
        Ring(port);
        Ring(port);
        Assert.Equal(1, port.DispatchCount);
        Assert.Equal(2, port.Diagnostics.Count);
        Assert.Equal(ChimeDiagnosticCategory.ProviderDisabled, port.Diagnostics[0].Category);

        port.Linkage.ManagerEnabled = true;
        Ring(port);
        Assert.Equal(2, port.DispatchCount);
        Assert.Equal(2, port.Diagnostics.Count);

        port.Linkage.ManagerEnabled = false;
        Ring(port);
        Assert.Equal(2, port.DispatchCount);
        Assert.Equal(3, port.Diagnostics.Count);
        Assert.Equal(ChimeDiagnosticCategory.ProviderDisabled, port.Diagnostics[2].Category);
    }

    [Fact]
    public void StreamingListGrowthIsReevaluatedWithoutLosingEarlierPositiveObservation()
    {
        RecordingChimePort port = new();
        Activate(port);
        Ring(port);
        Assert.Equal(1, port.DispatchCount);

        port.Linkage.Traps = new[]
        {
            Target("SHOCK", targetUsable: true, facilitiesUsable: true),
            Target("SHOCK", targetUsable: true, facilitiesUsable: false),
        };
        Ring(port);
        Assert.Equal(1, port.DispatchCount);
        Assert.Equal(ChimeDiagnosticCategory.TrapFacilitiesUnavailable, Assert.Single(port.Diagnostics).Category);

        port.Linkage.Traps![1]!.FacilitiesUsable = true;
        Ring(port);
        Assert.Equal(2, port.DispatchCount);
        Assert.Single(port.Diagnostics);
    }

    [Fact]
    public void ManyBellsInOneUnavailableStateAreBoundedToFirstWarningAndOneSummary()
    {
        RecordingChimePort port = new();
        port.Linkage.Traps = new[]
        {
            Target("SHOCK", targetUsable: true, facilitiesUsable: false),
        };
        Activate(port);

        for (int i = 0; i < 200; i++)
            Ring(port);

        Assert.Equal(0, port.DispatchCount);
        Assert.Equal(200, port.BellEvents.FindAll(e => e == "call-audio").Count);
        Assert.Equal(200, port.ObservationCount);
        Assert.Equal(2, port.Diagnostics.Count);
        Assert.Equal(1, port.Diagnostics[0].Count);
        Assert.False(port.Diagnostics[0].IsRepeatSummary);
        Assert.Equal(ChimeTrapGuard.RepeatSummaryAt, port.Diagnostics[1].Count);
        Assert.True(port.Diagnostics[1].IsRepeatSummary);
        Assert.All(port.Diagnostics, d =>
        {
            Assert.Equal(ChimeDiagnosticSeverity.Warning, d.Severity);
            Assert.Equal(ChimeDiagnosticCategory.TrapFacilitiesUnavailable, d.Category);
            Assert.Equal(TrapProviderState.Ready, d.ProviderState);
        });
    }

    [Fact]
    public void GenuineProviderStateTransitionsEachLogOnceAcrossCategories()
    {
        RecordingChimePort port = new();
        port.Linkage.TrapListInitialized = false;
        port.Linkage.Traps = null!;
        Activate(port);

        Ring(port);
        Ring(port);
        Ring(port);
        Assert.Equal(2, port.Diagnostics.Count);
        Assert.Equal(ChimeDiagnosticCategory.UninitializedProvider, port.Diagnostics[0].Category);

        port.Linkage.TrapListInitialized = true;
        port.Linkage.Traps = Array.Empty<ChimeTrapTargetObservation>();
        port.Linkage.ManagerEnabled = false;
        Ring(port);
        Ring(port);
        Assert.Equal(4, port.Diagnostics.Count);
        Assert.Equal(ChimeDiagnosticCategory.ProviderDisabled, port.Diagnostics[2].Category);
        Assert.Equal(TrapProviderState.Disabled, port.Diagnostics[2].ProviderState);
        Assert.True(port.Diagnostics[3].IsRepeatSummary);
        Assert.Equal(ChimeTrapGuard.RepeatSummaryAt, port.Diagnostics[3].Count);

        port.Linkage.ManagerEnabled = true;
        port.Linkage.Traps = new[] { Target("SHOCK", true, false) };
        Ring(port);
        Assert.Equal(5, port.Diagnostics.Count);
        Assert.Equal(ChimeDiagnosticCategory.TrapFacilitiesUnavailable, port.Diagnostics[4].Category);
        Assert.Equal(TrapProviderState.Ready, port.Diagnostics[4].ProviderState);
    }

    [Fact]
    public void MultipleChimeRingersSharingProviderHaveIndependentGuardsAndDiagnosticStates()
    {
        RecordingChimePort first = new("bell-1");
        RecordingChimePort second = new("bell-2");
        Activate(first);
        Activate(second);

        Ring(first);
        Ring(second);
        Assert.Equal(1, first.DispatchCount);
        Assert.Equal(1, second.DispatchCount);
        Assert.Empty(first.Diagnostics);
        Assert.Empty(second.Diagnostics);

        first.Linkage.Traps![0]!.IsUsable = false;
        Ring(first);
        Ring(first);
        Ring(second);

        Assert.Equal(1, first.DispatchCount);
        Assert.Equal(2, second.DispatchCount);
        Assert.Equal(2, first.Diagnostics.Count);
        Assert.Empty(second.Diagnostics);
        Assert.NotSame(first.ActiveGuard, second.ActiveGuard);
    }

    [Fact]
    public void GuardIsOwnerScopedAndRetirementIsPermanentButDoesNotAffectRespawn()
    {
        RecordingChimePort first = new("bell-1");
        Activate(first);
        ChimeTrapGuard oldGuard = first.ActiveGuard!;
        Ring(first);
        Assert.Equal(1, first.DispatchCount);

        first.RetireActiveGuard();

        Assert.False(oldGuard.ShouldDispatch());
        Assert.Equal(1, first.DispatchCount);
        Assert.Empty(first.Diagnostics);

        RecordingChimePort respawn = new("bell-1-respawn");
        Activate(respawn);
        Ring(respawn);
        Ring(first);

        Assert.Equal(1, respawn.DispatchCount);
        Assert.Equal(1, first.DispatchCount);
        Assert.Empty(respawn.Diagnostics);
        Assert.Empty(first.Diagnostics);
        Assert.NotSame(oldGuard, respawn.ActiveGuard);
    }

    [Fact]
    public void LiveCachedManagerAllowsTrapProtectedActivationEvenIfTrapsAreDisabledOrUninitialized()
    {
        RecordingChimePort port = new();
        port.Linkage.ManagerEnabled = false;
        port.Linkage.TrapListInitialized = false;
        port.Linkage.Traps = null!;

        EnemyActivationPlan plan = Activate(port);

        Assert.Equal(EnemyActivationDecision.Activate, plan.Decision);
        Assert.Equal(new[] { "install", "verify", "activate" }, port.Events);
        Assert.Empty(port.Diagnostics);

        Ring(port);

        Assert.Equal(0, port.DispatchCount);
        ChimeDiagnostic warning = Assert.Single(port.Diagnostics);
        Assert.Equal(ChimeDiagnosticCategory.ProviderDisabled, warning.Category);
        Assert.Equal(TrapProviderState.Disabled, warning.ProviderState);
        Assert.Equal(new[] { "call-audio" }, port.BellEvents);
    }

    [Fact]
    public void MissingManagerIsEstablishedAsPrivateFallbackAndRevalidatedBeforeGuardInstallation()
    {
        RecordingChimePort port = new();
        port.Startup.HasLiveManager = false;

        EnemyActivationPlan plan = Activate(port);

        Assert.Equal(EnemyActivationDecision.Activate, plan.Decision);
        Assert.Equal(
            new[] { "establish-startup-manager", "install", "verify", "activate" },
            port.Events);
        Assert.Equal(1, port.EstablishmentAttempts);
        Assert.Equal(2, port.StartupObservationCount);
        Assert.True(port.Linkage.ManagerPresent);
        Assert.True(port.Linkage.ManagerEnabled);
        Assert.False(port.Linkage.ManagerActiveInHierarchy);
        Assert.True(port.Linkage.ManagerIsOwnerPrivateFallback);
        Assert.Empty(port.Diagnostics);
        Assert.NotNull(port.ActiveGuard);

        Ring(port);

        Assert.Equal(1, port.DispatchCount);
        Assert.Equal(new[] { "dispatch:SHOCK:instance-1", "call-audio" }, port.BellEvents);
        Assert.Empty(port.Diagnostics);
    }

    [Fact]
    public void UnavailableManagerPreparationIsTerminalAndInstallsNoGuard()
    {
        RecordingChimePort port = new() { EstablishReturns = false };
        port.Startup.HasLiveManager = false;

        EnemyActivationPlan plan = Activate(port);

        Assert.Equal(EnemyActivationDecision.TerminalSkip, plan.Decision);
        Assert.Equal(
            new[] { "establish-startup-manager", "deactivate", "destroy", "error" },
            port.Events);
        Assert.Equal(1, port.EstablishmentAttempts);
        Assert.Equal(1, port.StartupObservationCount);
        Assert.Empty(port.RegisteredGuards);
        Assert.Equal(ChimeDiagnosticCategory.MissingManager, Assert.Single(port.Diagnostics).Category);
        Assert.Equal(0, port.DispatchCount);
    }

    [Fact]
    public void ThrowingManagerPreparationIsContainedAsPlacementProbeFailure()
    {
        RecordingChimePort port = new() { EstablishmentThrows = true };
        port.Startup.HasLiveManager = false;

        EnemyActivationPlan plan = Activate(port);

        Assert.Equal(EnemyActivationDecision.TerminalSkip, plan.Decision);
        Assert.Equal(
            new[] { "establish-startup-manager", "deactivate", "destroy", "error" },
            port.Events);
        Assert.Empty(port.RegisteredGuards);
        ChimeDiagnostic error = Assert.Single(port.Diagnostics);
        Assert.Equal(ChimeDiagnosticMode.TerminalSkip, error.Mode);
        Assert.Equal(ChimeDiagnosticCategory.PlacementProbeFailed, error.Category);
    }

    [Fact]
    public void PreparationClaimStillRequiresManagerInFreshStartupObservation()
    {
        RecordingChimePort port = new() { EstablishmentCompletesStartup = false };
        port.Startup.HasLiveManager = false;

        EnemyActivationPlan plan = Activate(port);

        Assert.Equal(EnemyActivationDecision.TerminalSkip, plan.Decision);
        Assert.Equal(
            new[] { "establish-startup-manager", "deactivate", "destroy", "error" },
            port.Events);
        Assert.Equal(2, port.StartupObservationCount);
        Assert.Empty(port.RegisteredGuards);
        Assert.Equal(ChimeDiagnosticCategory.MissingManager, Assert.Single(port.Diagnostics).Category);
    }

    [Fact]
    public void ThrowingReobservationAfterPreparationBecomesPlacementProbeFailure()
    {
        RecordingChimePort port = new() { ThrowsOnReobservedStartup = true };
        port.Startup.HasLiveManager = false;

        EnemyActivationPlan plan = Activate(port);

        Assert.Equal(EnemyActivationDecision.TerminalSkip, plan.Decision);
        Assert.Equal(
            new[] { "establish-startup-manager", "deactivate", "destroy", "error" },
            port.Events);
        Assert.Equal(2, port.StartupObservationCount);
        Assert.Empty(port.RegisteredGuards);
        Assert.Equal(ChimeDiagnosticCategory.PlacementProbeFailed, Assert.Single(port.Diagnostics).Category);
    }

    [Fact]
    public void PrivateFallbackExceptionCannotExcuseDisabledManager()
    {
        RecordingChimePort port = new();
        port.Linkage.ManagerEnabled = false;
        port.Linkage.ManagerActiveInHierarchy = false;
        port.Linkage.ManagerIsOwnerPrivateFallback = true;
        Activate(port);

        Ring(port);

        Assert.Equal(0, port.DispatchCount);
        ChimeDiagnostic warning = Assert.Single(port.Diagnostics);
        Assert.Equal(ChimeDiagnosticCategory.ProviderDisabled, warning.Category);
        Assert.Equal(TrapProviderState.Disabled, warning.ProviderState);
    }

    [Theory]
    [InlineData((int)ActivationFault.MissingTriggerer, (int)ChimeDiagnosticCategory.MissingTriggerer)]
    [InlineData((int)ActivationFault.MissingManager, (int)ChimeDiagnosticCategory.MissingManager)]
    [InlineData((int)ActivationFault.UnexpectedType, (int)ChimeDiagnosticCategory.UnexpectedPlacement)]
    [InlineData((int)ActivationFault.DeadOwner, (int)ChimeDiagnosticCategory.PlacementUnavailable)]
    [InlineData((int)ActivationFault.AlreadyActive, (int)ChimeDiagnosticCategory.PlacementAlreadyActive)]
    public void UnsafePlacementIsNeverActivatedAndGetsSingleTerminalError(
        int faultValue,
        int expectedValue)
    {
        ActivationFault fault = (ActivationFault)faultValue;
        ChimeDiagnosticCategory expected = (ChimeDiagnosticCategory)expectedValue;
        RecordingChimePort port = new();
        ActivationFaultExtensions.Apply(fault, port.Startup);
        if (fault == ActivationFault.MissingManager)
            port.EstablishReturns = false;

        EnemyActivationPlan plan = Activate(port);

        Assert.Equal(EnemyActivationDecision.TerminalSkip, plan.Decision);
        Assert.Equal(
            fault == ActivationFault.MissingManager
                ? new[] { "establish-startup-manager", "deactivate", "destroy", "error" }
                : new[] { "deactivate", "destroy", "error" },
            port.Events);
        Assert.Null(port.ActiveGuard);
        Assert.Equal(0, port.DispatchCount);
        Assert.Empty(port.BellEvents);
        ChimeDiagnostic error = Assert.Single(port.Diagnostics);
        Assert.Equal(ChimeDiagnosticSeverity.Error, error.Severity);
        Assert.Equal(ChimeDiagnosticMode.TerminalSkip, error.Mode);
        Assert.Equal(expected, error.Category);
        Assert.Equal("bell-1", error.Identity);
        Assert.Equal("enemy-brassRinger", error.TypeId);
        Assert.Equal(Scene, error.ActiveScene);
    }

    [Fact]
    public void InstallFailureRollsBackPartialRegistrationBeforeDestroyingNeverActivatedClone()
    {
        RecordingChimePort port = new() { InstallReturns = false, RegisterEvenWhenInstallFails = true };

        EnemyActivationPlan plan = Activate(port);

        Assert.Equal(EnemyActivationDecision.TerminalSkip, plan.Decision);
        Assert.Equal(
            new[] { "install", "rollback", "deactivate", "destroy", "error" },
            port.Events);
        Assert.Null(port.ActiveGuard);
        Assert.Empty(port.Registry);
        ChimeDiagnostic error = Assert.Single(port.Diagnostics);
        Assert.Equal(ChimeDiagnosticCategory.GuardInstallFailed, error.Category);
        Assert.Equal(ChimeDiagnosticMode.TerminalSkip, error.Mode);
    }

    [Fact]
    public void VerificationFailureRollsBackInstalledGuardAndNeverWakesClone()
    {
        RecordingChimePort port = new() { VerificationSucceeds = false };

        EnemyActivationPlan plan = Activate(port);

        Assert.Equal(EnemyActivationDecision.TerminalSkip, plan.Decision);
        Assert.Equal(
            new[] { "install", "verify", "rollback", "deactivate", "destroy", "error" },
            port.Events);
        Assert.Empty(port.Registry);
        Assert.False(Assert.Single(port.RegisteredGuards).IsActive);
        Assert.Single(port.Diagnostics);
        Assert.Equal(ChimeDiagnosticCategory.GuardVerificationFailed, port.Diagnostics[0].Category);
    }

    [Fact]
    public void ThrowingPlacementProbeBecomesOneTerminalErrorWithoutInstallingAProtection()
    {
        RecordingChimePort port = new() { ThrowsWhilePreparingStartup = true };

        EnemyActivationPlan plan = Activate(port);

        Assert.Equal(EnemyActivationDecision.TerminalSkip, plan.Decision);
        Assert.Equal(
            new[] { "deactivate", "destroy", "error" },
            port.Events);
        Assert.Empty(port.RegisteredGuards);
        ChimeDiagnostic error = Assert.Single(port.Diagnostics);
        Assert.Equal(ChimeDiagnosticCategory.PlacementProbeFailed, error.Category);
        Assert.Equal(ChimeDiagnosticSeverity.Error, error.Severity);
    }

    [Fact]
    public void ThrowingPartialInstallIsRolledBackAndReportsAnInstallFailure()
    {
        RecordingChimePort port = new() { InstallThrows = true };

        EnemyActivationPlan plan = Activate(port);

        Assert.Equal(EnemyActivationDecision.TerminalSkip, plan.Decision);
        Assert.Equal(
            new[] { "install", "rollback", "deactivate", "destroy", "error" },
            port.Events);
        Assert.Empty(port.Registry);
        Assert.False(Assert.Single(port.RegisteredGuards).IsActive);
        ChimeDiagnostic error = Assert.Single(port.Diagnostics);
        Assert.Equal(ChimeDiagnosticCategory.GuardInstallFailed, error.Category);
    }

    [Fact]
    public void ThrowingVerificationIsTreatedAsUnverifiedAndRollsBackTheGuard()
    {
        RecordingChimePort port = new() { VerificationThrows = true };

        EnemyActivationPlan plan = Activate(port);

        Assert.Equal(EnemyActivationDecision.TerminalSkip, plan.Decision);
        Assert.Equal(
            new[] { "install", "verify", "rollback", "deactivate", "destroy", "error" },
            port.Events);
        Assert.Empty(port.Registry);
        Assert.False(Assert.Single(port.RegisteredGuards).IsActive);
        ChimeDiagnostic error = Assert.Single(port.Diagnostics);
        Assert.Equal(ChimeDiagnosticCategory.GuardVerificationFailed, error.Category);
    }

    [Fact]
    public void TerminalCleanupIsIdempotentAndRepeatedWakeOrReenableCannotActivateOrRelog()
    {
        RecordingChimePort port = new();
        port.Startup.HasLiveManager = false;
        port.EstablishReturns = false;

        EnemyActivationPlan plan = Activate(port);
        string[] afterFirst = port.Events.ToArray();

        plan.EnsureCleanedUp();
        plan.EnsureCleanedUp();
        // A later generic wake pass can only observe the same terminal plan and run its idempotent cleanup.
        port.ReconsiderWakeOrReenable(plan);

        Assert.Equal(EnemyActivationDecision.TerminalSkip, plan.Decision);
        Assert.Equal(afterFirst, port.Events);
        Assert.Equal(1, port.DeactivateCount);
        Assert.Equal(1, port.DestroyCount);
        Assert.Equal(1, port.ActiveAndGoneCount);
        Assert.Single(port.Diagnostics);
        Assert.Empty(port.RegisteredGuards);
    }

    [Fact]
    public void PoolReuseEligibilityRequiresEveryStrictAncestorButNotTheQueuedRootItself()
    {
        // The pooled root is deliberately absent from both inputs: reuse enables that root itself.
        // The first array runs from the animator's component GameObject up to, excluding, the pooled
        // root. The second runs from the pooled root's immediate parent (the pool container) outward.
        Assert.True(ChimePoolReusePolicy.IsEligibleAfterReusedRootEnabled(
            Array.Empty<bool>(),
            Array.Empty<bool>()));
        Assert.True(ChimePoolReusePolicy.IsEligibleAfterReusedRootEnabled(
            Array.Empty<bool>(),
            new[] { true, true }));
        Assert.True(ChimePoolReusePolicy.IsEligibleAfterReusedRootEnabled(
            new[] { true, true },
            new[] { true, true }));

        // A root or descendant animator is unusable when its strict ancestor, including the
        // native "prefab pool" container, has activeSelf == false. Enabling the pooled root does
        // not repair any ancestor outside that root.
        Assert.False(ChimePoolReusePolicy.IsEligibleAfterReusedRootEnabled(
            Array.Empty<bool>(),
            new[] { false, true }));
        Assert.False(ChimePoolReusePolicy.IsEligibleAfterReusedRootEnabled(
            new[] { true, true },
            new[] { true, false }));
    }

    [Fact]
    public void PoolReuseEligibilityRejectsDisabledDescendantsAndMissingHierarchyFacts()
    {
        Assert.False(ChimePoolReusePolicy.IsEligibleAfterReusedRootEnabled(
            new[] { false, true },
            new[] { true, true }));
        Assert.False(ChimePoolReusePolicy.IsEligibleAfterReusedRootEnabled(
            new[] { true, false },
            new[] { true, true }));
        Assert.False(ChimePoolReusePolicy.IsEligibleAfterReusedRootEnabled(
            null,
            new[] { true }));
        Assert.False(ChimePoolReusePolicy.IsEligibleAfterReusedRootEnabled(
            new[] { true },
            null));
    }

    [Fact]
    public void RollbackFailureIsContainedWhileRetirementAndRemainingTerminalCleanupContinue()
    {
        RecordingChimePort port = new() { VerificationSucceeds = false, RollbackThrows = true };

        EnemyActivationPlan plan = Activate(port);

        Assert.Equal(EnemyActivationDecision.TerminalSkip, plan.Decision);
        Assert.Equal(
            new[] { "install", "verify", "rollback", "deactivate", "destroy", "error" },
            port.Events);
        ChimeTrapGuard attempted = Assert.Single(port.RegisteredGuards);
        Assert.False(attempted.IsActive);
        Assert.False(attempted.ShouldDispatch());
        Assert.Empty(port.Registry);
        Assert.Equal(1, port.DeactivateCount);
        Assert.Equal(1, port.DestroyCount);
        Assert.Equal(1, port.ReportCount);
        ChimeDiagnostic error = Assert.Single(port.Diagnostics);
        Assert.Equal(ChimeDiagnosticSeverity.Error, error.Severity);
        Assert.Equal(ChimeDiagnosticCategory.GuardVerificationFailed, error.Category);

        string[] afterFirstCleanup = port.Events.ToArray();
        plan.EnsureCleanedUp();
        port.ReconsiderWakeOrReenable(plan);
        Assert.Equal(afterFirstCleanup, port.Events);
        Assert.Equal(1, port.DeactivateCount);
        Assert.Equal(1, port.DestroyCount);
        Assert.Equal(1, port.ReportCount);
        Assert.Single(port.Diagnostics);
    }

    [Fact]
    public void DeactivateFailureIsContainedAndDestroyAndTerminalErrorStillRun()
    {
        RecordingChimePort port = new() { DeactivateThrows = true };
        port.Startup.HasLiveManager = false;
        port.EstablishReturns = false;

        EnemyActivationPlan plan = Activate(port);

        Assert.Equal(EnemyActivationDecision.TerminalSkip, plan.Decision);
        Assert.Equal(
            new[] { "establish-startup-manager", "deactivate", "destroy", "error" },
            port.Events);
        Assert.Empty(port.RegisteredGuards);
        Assert.Equal(1, port.DeactivateCount);
        Assert.Equal(1, port.DestroyCount);
        Assert.Equal(1, port.ReportCount);
        ChimeDiagnostic error = Assert.Single(port.Diagnostics);
        Assert.Equal(ChimeDiagnosticSeverity.Error, error.Severity);
        Assert.Equal(ChimeDiagnosticMode.TerminalSkip, error.Mode);
        Assert.Equal(ChimeDiagnosticCategory.MissingManager, error.Category);
        Assert.Equal("bell-1", error.Identity);
        Assert.Equal("enemy-brassRinger", error.TypeId);

        string[] afterFirstCleanup = port.Events.ToArray();
        plan.EnsureCleanedUp();
        port.ReconsiderWakeOrReenable(plan);
        Assert.Equal(afterFirstCleanup, port.Events);
        Assert.Equal(1, port.DeactivateCount);
        Assert.Equal(1, port.DestroyCount);
        Assert.Equal(1, port.ReportCount);
        Assert.Single(port.Diagnostics);
    }

    [Fact]
    public void DestroyFailureIsContainedAndTerminalErrorIsStillReported()
    {
        RecordingChimePort port = new() { VerificationSucceeds = false, DestroyThrows = true };

        EnemyActivationPlan plan = Activate(port);

        Assert.Equal(EnemyActivationDecision.TerminalSkip, plan.Decision);
        Assert.Equal(
            new[] { "install", "verify", "rollback", "deactivate", "destroy", "error" },
            port.Events);
        ChimeTrapGuard attempted = Assert.Single(port.RegisteredGuards);
        Assert.False(attempted.IsActive);
        Assert.Empty(port.Registry);
        Assert.Equal(1, port.DeactivateCount);
        Assert.Equal(1, port.DestroyCount);
        Assert.Equal(1, port.ReportCount);
        ChimeDiagnostic error = Assert.Single(port.Diagnostics);
        Assert.Equal(ChimeDiagnosticSeverity.Error, error.Severity);
        Assert.Equal(ChimeDiagnosticCategory.GuardVerificationFailed, error.Category);

        string[] afterFirstCleanup = port.Events.ToArray();
        plan.EnsureCleanedUp();
        port.ReconsiderWakeOrReenable(plan);
        Assert.Equal(afterFirstCleanup, port.Events);
        Assert.Equal(1, port.DeactivateCount);
        Assert.Equal(1, port.DestroyCount);
        Assert.Equal(1, port.ReportCount);
        Assert.Single(port.Diagnostics);
    }

    [Fact]
    public void DiagnosticFailureIsContainedWithoutMaskingFailureOrRetryingCleanup()
    {
        RecordingChimePort port = new() { ReportThrows = true };
        port.Startup.HasLiveTriggerer = false;

        EnemyActivationPlan plan = Activate(port);

        Assert.Equal(EnemyActivationDecision.TerminalSkip, plan.Decision);
        Assert.Equal(new[] { "deactivate", "destroy", "error" }, port.Events);
        Assert.Empty(port.RegisteredGuards);
        Assert.Equal(1, port.DeactivateCount);
        Assert.Equal(1, port.DestroyCount);
        Assert.Equal(1, port.ReportCount);
        ChimeDiagnostic error = Assert.Single(port.Diagnostics);
        Assert.Equal(ChimeDiagnosticSeverity.Error, error.Severity);
        Assert.Equal(ChimeDiagnosticMode.TerminalSkip, error.Mode);
        Assert.Equal(ChimeDiagnosticCategory.MissingTriggerer, error.Category);
        Assert.Equal(1, error.Count);

        string[] afterFirstCleanup = port.Events.ToArray();
        plan.EnsureCleanedUp();
        port.ReconsiderWakeOrReenable(plan);
        Assert.Equal(afterFirstCleanup, port.Events);
        Assert.Equal(1, port.DeactivateCount);
        Assert.Equal(1, port.DestroyCount);
        Assert.Equal(1, port.ReportCount);
        Assert.Single(port.Diagnostics);
    }

    [Fact]
    public void DefaultNonParticipatingPlanActivatesWithoutCleanupOrDiagnostics()
    {
        EnemyActivationPlan plan = EnemyActivationPlan.Activate;

        plan.EnsureCleanedUp();
        plan.EnsureCleanedUp();

        Assert.Equal(EnemyActivationDecision.Activate, plan.Decision);
        Assert.Same(plan, EnemyActivationPlan.Activate);
    }

    [Fact]
    public void RepeatedPreparationCannotInstallOrLeaveASecondGuardOnTheOwner()
    {
        RecordingChimePort port = new();
        EnemyActivationPlan first = ChimeRingerPolicy.PrepareActivation(port.Identity, port);
        ChimeTrapGuard original = Assert.Single(port.RegisteredGuards);

        EnemyActivationPlan second = ChimeRingerPolicy.PrepareActivation(port.Identity, port);

        Assert.Equal(EnemyActivationDecision.Activate, first.Decision);
        Assert.Equal(EnemyActivationDecision.TerminalSkip, second.Decision);
        Assert.Single(port.RegisteredGuards);
        Assert.Same(original, port.RegisteredGuards[0]);
        Assert.False(original.IsActive);
        Assert.False(original.ShouldDispatch());
        Assert.Empty(port.Registry);
        Assert.Equal(1, port.DeactivateCount);
        Assert.Equal(1, port.DestroyCount);
        ChimeDiagnostic error = Assert.Single(port.Diagnostics);
        Assert.Equal(ChimeDiagnosticCategory.GuardInstallFailed, error.Category);

        string[] cleanupEvents = port.Events.ToArray();
        second.EnsureCleanedUp();
        Assert.Equal(cleanupEvents, port.Events);
    }

    [Fact]
    public void MissingAnimatorIsTerminallySkippedBeforeAnyGuardInstallation()
    {
        RecordingChimePort port = new();
        port.Animator.AnimatorPresent = false;
        port.Animator.AnimatorRunnable = false;
        port.Animator.InjectorPresent = false;
        port.Animator.ControllerPresent = false;
        port.Animator.Layers = null;
        port.Animator.Parameters = null;
        port.Animator.States = null;
        port.Animator.DeathBehaviourTypePresent = false;

        EnemyActivationPlan plan = Activate(port);

        Assert.Equal(EnemyActivationDecision.TerminalSkip, plan.Decision);
        Assert.Equal(new[] { "deactivate", "destroy", "error" }, port.Events);
        Assert.Empty(port.RegisteredGuards);
        Assert.Null(port.ActiveGuard);
        ChimeDiagnostic error = Assert.Single(port.Diagnostics);
        Assert.Equal(ChimeDiagnosticSeverity.Error, error.Severity);
        Assert.Equal(ChimeDiagnosticMode.TerminalSkip, error.Mode);
        Assert.Equal(ChimeDiagnosticCategory.MissingAnimator, error.Category);
        Assert.Equal("Animator", error.CapabilityDetail);
        Assert.Equal("bell-1", error.Identity);
        Assert.Equal("enemy-brassRinger", error.TypeId);
        Assert.Equal(Scene, error.ActiveScene);
    }

    [Fact]
    public void DisabledOrUnreachableAnimatorIsNotMistakenForAHealthyController()
    {
        RecordingChimePort port = new();
        port.Animator.AnimatorRunnable = false;
        port.Animator.InjectorEnabled = false;
        port.Animator.InjectorReachableAfterRootEnabled = false;

        EnemyActivationPlan plan = Activate(port);

        Assert.Equal(EnemyActivationDecision.TerminalSkip, plan.Decision);
        Assert.Equal(new[] { "deactivate", "destroy", "error" }, port.Events);
        Assert.Empty(port.RegisteredGuards);
        ChimeDiagnostic error = Assert.Single(port.Diagnostics);
        Assert.Equal(ChimeDiagnosticSeverity.Error, error.Severity);
        Assert.Equal(ChimeDiagnosticCategory.AnimatorDisabled, error.Category);
        Assert.Equal("Animator", error.CapabilityDetail);
        Assert.Equal(ChimeDiagnosticMode.TerminalSkip, error.Mode);
    }

    [Fact]
    public void MissingAnimatorInyectorIsItsOwnRequiredStartupCapability()
    {
        RecordingChimePort port = new();
        port.Animator.InjectorPresent = false;
        port.Animator.InjectorOwnerLinked = false;
        port.Animator.InjectorEnabled = false;
        port.Animator.InjectorReachableAfterRootEnabled = false;

        EnemyActivationPlan plan = Activate(port);

        Assert.Equal(EnemyActivationDecision.TerminalSkip, plan.Decision);
        Assert.Equal(new[] { "deactivate", "destroy", "error" }, port.Events);
        ChimeDiagnostic error = Assert.Single(port.Diagnostics);
        Assert.Equal(ChimeDiagnosticSeverity.Error, error.Severity);
        Assert.Equal(ChimeDiagnosticMode.TerminalSkip, error.Mode);
        Assert.Equal(ChimeDiagnosticCategory.MissingAnimatorInyector, error.Category);
        Assert.Equal("ChimeRingerAnimatorInyector", error.CapabilityDetail);
    }

    [Fact]
    public void DisabledInyectorCannotInitializeItsAnimatorDriverAndIsTerminallySkipped()
    {
        RecordingChimePort port = new();
        port.Animator.InjectorEnabled = false;

        EnemyActivationPlan plan = Activate(port);

        Assert.Equal(EnemyActivationDecision.TerminalSkip, plan.Decision);
        Assert.Equal(new[] { "deactivate", "destroy", "error" }, port.Events);
        Assert.Empty(port.RegisteredGuards);
        Assert.Null(port.ActiveGuard);
        Assert.Equal(0, port.DispatchCount);
        ChimeDiagnostic error = Assert.Single(port.Diagnostics);
        Assert.Equal(ChimeDiagnosticSeverity.Error, error.Severity);
        Assert.Equal(ChimeDiagnosticMode.TerminalSkip, error.Mode);
        Assert.Equal(ChimeDiagnosticCategory.AnimatorInyectorDisabled, error.Category);
        Assert.Equal("ChimeRingerAnimatorInyector", error.CapabilityDetail);
        Assert.Equal("bell-1", error.Identity);
        Assert.Equal("enemy-brassRinger", error.TypeId);
        Assert.Equal(Scene, error.ActiveScene);
        Assert.Equal(1, error.Count);
        Assert.False(error.IsRepeatSummary);
    }

    [Fact]
    public void UnreachableInyectorCannotInitializeItsAnimatorDriverAndIsTerminallySkipped()
    {
        RecordingChimePort port = new();
        port.Animator.InjectorReachableAfterRootEnabled = false;

        EnemyActivationPlan plan = Activate(port);

        Assert.Equal(EnemyActivationDecision.TerminalSkip, plan.Decision);
        Assert.Equal(new[] { "deactivate", "destroy", "error" }, port.Events);
        Assert.Empty(port.RegisteredGuards);
        Assert.Null(port.ActiveGuard);
        Assert.Equal(0, port.DispatchCount);
        ChimeDiagnostic error = Assert.Single(port.Diagnostics);
        Assert.Equal(ChimeDiagnosticSeverity.Error, error.Severity);
        Assert.Equal(ChimeDiagnosticMode.TerminalSkip, error.Mode);
        Assert.Equal(ChimeDiagnosticCategory.AnimatorInyectorUnreachable, error.Category);
        Assert.Equal("ChimeRingerAnimatorInyector", error.CapabilityDetail);
        Assert.Equal("bell-1", error.Identity);
        Assert.Equal("enemy-brassRinger", error.TypeId);
        Assert.Equal(Scene, error.ActiveScene);
        Assert.Equal(1, error.Count);
        Assert.False(error.IsRepeatSummary);
    }

    [Fact]
    public void PresentInyectorWithoutItsOwnerLinkCannotSupplyTheChimeAnimator()
    {
        RecordingChimePort port = new();
        port.Animator.InjectorOwnerLinked = false;

        EnemyActivationPlan plan = Activate(port);

        Assert.Equal(EnemyActivationDecision.TerminalSkip, plan.Decision);
        Assert.Equal(new[] { "deactivate", "destroy", "error" }, port.Events);
        Assert.Empty(port.RegisteredGuards);
        ChimeDiagnostic error = Assert.Single(port.Diagnostics);
        Assert.Equal(ChimeDiagnosticSeverity.Error, error.Severity);
        Assert.Equal(ChimeDiagnosticMode.TerminalSkip, error.Mode);
        Assert.Equal(ChimeDiagnosticCategory.MissingAnimatorInyectorOwner, error.Category);
        Assert.Equal("OwnerEntity", error.CapabilityDetail);
        Assert.Equal("enemy-brassRinger", error.TypeId);
    }

    [Fact]
    public void CoherentProofReportsDisconnectedInyectorWithoutRepeatingItOnBell()
    {
        RecordingChimePort port = new();
        port.Animator.InjectorOwnerLinked = false;

        EnemyActivationPlan plan = Activate(port, ChimeAnimationProofOutcome.LimitedCombatCoherent);

        Assert.Equal(EnemyActivationDecision.Activate, plan.Decision);
        Assert.Equal(new[] { "install", "verify", "warn", "activate" }, port.Events);
        Assert.NotNull(port.ActiveGuard);
        Assert.True(port.ActiveGuard!.IsActive);
        ChimeDiagnostic warning = Assert.Single(port.Diagnostics);
        Assert.Equal(ChimeDiagnosticSeverity.Warning, warning.Severity);
        Assert.Equal(ChimeDiagnosticMode.LimitedCombat, warning.Mode);
        Assert.Equal(ChimeDiagnosticCategory.MissingAnimatorInyectorOwner, warning.Category);
        Assert.Equal("OwnerEntity", warning.CapabilityDetail);

        Ring(port);

        Assert.Equal(1, port.DispatchCount);
        Assert.Single(port.Diagnostics);
        Assert.Equal(0, port.DeactivateCount);
        Assert.Equal(0, port.DestroyCount);
    }

    [Fact]
    public void MissingControllerIsOneTerminalCapabilityWithoutDerivedUnknownWarnings()
    {
        RecordingChimePort port = new();
        port.Animator.ControllerPresent = false;
        port.Animator.Layers = null;
        port.Animator.Parameters = null;
        port.Animator.States = null;
        port.Animator.DeathBehaviourTypePresent = false;

        EnemyActivationPlan plan = Activate(port);

        Assert.Equal(EnemyActivationDecision.TerminalSkip, plan.Decision);
        Assert.Equal(new[] { "deactivate", "destroy", "error" }, port.Events);
        ChimeDiagnostic error = Assert.Single(port.Diagnostics);
        Assert.Equal(ChimeDiagnosticSeverity.Error, error.Severity);
        Assert.Equal(ChimeDiagnosticMode.TerminalSkip, error.Mode);
        Assert.Equal(ChimeDiagnosticCategory.MissingController, error.Category);
        Assert.Equal("RuntimeAnimatorController", error.CapabilityDetail);
    }

    [Fact]
    public void MissingBaseLayerIsRejectedWithoutQueryingDerivedStatesAsSeparateRootCauses()
    {
        RecordingChimePort port = new();
        port.Animator.Layers = new string?[] { "Unrelated Layer" };
        port.Animator.States = null;

        EnemyActivationPlan plan = Activate(port);

        Assert.Equal(EnemyActivationDecision.TerminalSkip, plan.Decision);
        Assert.Equal(new[] { "deactivate", "destroy", "error" }, port.Events);
        ChimeDiagnostic error = Assert.Single(port.Diagnostics);
        Assert.Equal(ChimeDiagnosticCategory.MissingLayer, error.Category);
        Assert.Equal("Base Layer", error.CapabilityDetail);
    }

    [Fact]
    public void BaseLayerAtAnotherIndexDoesNotReplaceTheRequiredFirstLayer()
    {
        RecordingChimePort port = new();
        port.Animator.Layers = new string?[] { "Unrelated Layer", "Base Layer" };
        port.Animator.States = null;

        EnemyActivationPlan plan = Activate(port);

        Assert.Equal(EnemyActivationDecision.TerminalSkip, plan.Decision);
        Assert.Equal(new[] { "deactivate", "destroy", "error" }, port.Events);
        Assert.Empty(port.RegisteredGuards);
        ChimeDiagnostic error = Assert.Single(port.Diagnostics);
        Assert.Equal(ChimeDiagnosticSeverity.Error, error.Severity);
        Assert.Equal(ChimeDiagnosticMode.TerminalSkip, error.Mode);
        Assert.Equal(ChimeDiagnosticCategory.MissingLayer, error.Category);
        Assert.Equal("Base Layer", error.CapabilityDetail);
    }

    [Fact]
    public void UninitializedNativeAnimatorDefersShapeToAuthenticAssetInsteadOfReportingMissingLayer()
    {
        RecordingChimePort port = new();
        // The exact shape a never-enabled clone returned in the Real-profile probe: the native
        // controller is assigned, but Unity has not populated runtime tables yet.
        port.Animator.AnimatorInitialized = false;
        port.Animator.ControllerIsNativeRuntimeController = true;
        port.Animator.Layers = Array.Empty<string?>();
        port.Animator.Parameters = Array.Empty<ChimeAnimatorParameterObservation?>();
        port.Animator.States = null;
        port.Animator.DeathBehaviourTypePresent = false;

        ChimeAnimatorCapabilityAssessment assessment =
            ChimeRingerPolicy.EvaluateAnimatorCapability(port.Animator);

        Assert.False(assessment.ProbeFailed);
        Assert.False(assessment.HasRequiredObservableShape);
        Assert.True(assessment.ShapeAwaitsRuntimeInitialization);
        Assert.Empty(assessment.Missing);

        EnemyActivationPlan plan = Activate(port);

        Assert.Equal(EnemyActivationDecision.Activate, plan.Decision);
        Assert.Equal(new[] { "install", "verify", "activate" }, port.Events);
        Assert.NotNull(port.ActiveGuard);
        Assert.True(port.ActiveGuard!.IsActive);
        Assert.Empty(port.Diagnostics);

        Ring(port);

        Assert.Equal(1, port.DispatchCount);
        Assert.Equal(new[] { "dispatch:SHOCK:instance-1", "call-audio" }, port.BellEvents);
        Assert.Empty(port.Diagnostics);
    }

    [Fact]
    public void InitializedAnimatorStillRejectsAnEmptyOrWrongSerializedShape()
    {
        ChimeAnimatorObservation observation = SupportedAnimator();
        observation.Layers = Array.Empty<string?>();
        observation.Parameters = Array.Empty<ChimeAnimatorParameterObservation?>();
        observation.States = null;

        ChimeAnimatorCapabilityAssessment assessment =
            ChimeRingerPolicy.EvaluateAnimatorCapability(observation);

        Assert.False(assessment.ProbeFailed);
        Assert.False(assessment.HasRequiredObservableShape);
        Assert.False(assessment.ShapeAwaitsRuntimeInitialization);
        Assert.Equal(
            new[]
            {
                ChimeDiagnosticCategory.MissingLayer,
                ChimeDiagnosticCategory.MissingTrigger,
                ChimeDiagnosticCategory.MissingTrigger,
                ChimeDiagnosticCategory.MissingTrigger,
            },
            assessment.Missing.Select(missing => missing.Category));
    }

    [Fact]
    public void UninitializedControllerOverrideIsNotTrustedAsTheAuthenticNativeController()
    {
        RecordingChimePort port = new();
        port.Animator.AnimatorInitialized = false;
        port.Animator.ControllerIsNativeRuntimeController = false;
        port.Animator.Layers = null;
        port.Animator.Parameters = null;
        port.Animator.States = null;

        ChimeAnimatorCapabilityAssessment assessment =
            ChimeRingerPolicy.EvaluateAnimatorCapability(port.Animator);
        EnemyActivationPlan plan = Activate(port);

        Assert.True(assessment.ProbeFailed);
        Assert.False(assessment.HasRequiredObservableShape);
        Assert.False(assessment.ShapeAwaitsRuntimeInitialization);
        Assert.Equal(EnemyActivationDecision.TerminalSkip, plan.Decision);
        Assert.Equal(new[] { "deactivate", "destroy", "error" }, port.Events);
        Assert.Empty(port.RegisteredGuards);
        ChimeDiagnostic error = Assert.Single(port.Diagnostics);
        Assert.Equal(ChimeDiagnosticSeverity.Error, error.Severity);
        Assert.Equal(ChimeDiagnosticMode.TerminalSkip, error.Mode);
        Assert.Equal(ChimeDiagnosticCategory.AnimatorProbeFailed, error.Category);
    }

    [Fact]
    public void UninitializedAnimatorCannotDeferAConfirmedMissingInjectorOwner()
    {
        RecordingChimePort port = new();
        port.Animator.AnimatorInitialized = false;
        port.Animator.ControllerIsNativeRuntimeController = true;
        port.Animator.InjectorOwnerLinked = false;
        port.Animator.Layers = Array.Empty<string?>();
        port.Animator.Parameters = Array.Empty<ChimeAnimatorParameterObservation?>();
        port.Animator.States = null;
        port.Animator.DeathBehaviourTypePresent = false;

        EnemyActivationPlan plan = Activate(port);

        Assert.Equal(EnemyActivationDecision.TerminalSkip, plan.Decision);
        Assert.Equal(new[] { "deactivate", "destroy", "error" }, port.Events);
        Assert.Empty(port.RegisteredGuards);
        ChimeDiagnostic error = Assert.Single(port.Diagnostics);
        Assert.Equal(ChimeDiagnosticCategory.MissingAnimatorInyectorOwner, error.Category);
        Assert.Equal("OwnerEntity", error.CapabilityDetail);
    }

    [Fact]
    public void UninitializedAnimatorWithoutAControllerStillReportsMissingController()
    {
        RecordingChimePort port = new();
        port.Animator.AnimatorInitialized = false;
        port.Animator.ControllerPresent = false;
        port.Animator.ControllerIsNativeRuntimeController = false;
        port.Animator.Layers = null;
        port.Animator.Parameters = null;
        port.Animator.States = null;

        EnemyActivationPlan plan = Activate(port);

        Assert.Equal(EnemyActivationDecision.TerminalSkip, plan.Decision);
        Assert.Equal(new[] { "deactivate", "destroy", "error" }, port.Events);
        Assert.Empty(port.RegisteredGuards);
        ChimeDiagnostic error = Assert.Single(port.Diagnostics);
        Assert.Equal(ChimeDiagnosticCategory.MissingController, error.Category);
    }

    [Theory]
    [InlineData("CAST")]
    [InlineData("DEATH")]
    [InlineData("HURT")]
    public void MissingRequiredTriggerIsATerminalCapability(string triggerName)
    {
        RecordingChimePort port = new();
        RemoveParameter(port.Animator, triggerName);

        EnemyActivationPlan plan = Activate(port);

        Assert.Equal(EnemyActivationDecision.TerminalSkip, plan.Decision);
        Assert.Equal(new[] { "deactivate", "destroy", "error" }, port.Events);
        ChimeDiagnostic error = Assert.Single(port.Diagnostics);
        Assert.Equal(ChimeDiagnosticSeverity.Error, error.Severity);
        Assert.Equal(ChimeDiagnosticCategory.MissingTrigger, error.Category);
        Assert.Equal(triggerName, error.CapabilityDetail);
    }

    [Fact]
    public void WrongParameterKindCannotSatisfyARequiredTrigger()
    {
        RecordingChimePort port = new();
        SetParameterKind(port.Animator, "CAST", ChimeAnimatorParameterKind.Bool);

        EnemyActivationPlan plan = Activate(port);

        Assert.Equal(EnemyActivationDecision.TerminalSkip, plan.Decision);
        ChimeDiagnostic error = Assert.Single(port.Diagnostics);
        Assert.Equal(ChimeDiagnosticCategory.MissingTrigger, error.Category);
        Assert.Equal("CAST", error.CapabilityDetail);
    }

    [Theory]
    [InlineData("Idle")]
    [InlineData("Cast")]
    [InlineData("Hurt")]
    [InlineData("Death")]
    public void MissingRequiredControllerStateIsATerminalCapability(string stateName)
    {
        RecordingChimePort port = new();
        SetStateExists(port.Animator, stateName, false);
        // A cleanup behaviour type observable somewhere cannot make a missing Death state usable.
        port.Animator.DeathBehaviourTypePresent = true;

        EnemyActivationPlan plan = Activate(port);

        Assert.Equal(EnemyActivationDecision.TerminalSkip, plan.Decision);
        Assert.Equal(new[] { "deactivate", "destroy", "error" }, port.Events);
        ChimeDiagnostic error = Assert.Single(port.Diagnostics);
        Assert.Equal(ChimeDiagnosticSeverity.Error, error.Severity);
        Assert.Equal(ChimeDiagnosticCategory.MissingState, error.Category);
        Assert.Equal(stateName, error.CapabilityDetail);
    }

    [Fact]
    public void AbsentCleanupBehaviourTypeIsNotConsideredSupported()
    {
        RecordingChimePort port = new();
        port.Animator.DeathBehaviourTypePresent = false;

        EnemyActivationPlan plan = Activate(port);

        Assert.Equal(EnemyActivationDecision.TerminalSkip, plan.Decision);
        Assert.Equal(new[] { "deactivate", "destroy", "error" }, port.Events);
        Assert.Empty(port.RegisteredGuards);
        ChimeDiagnostic error = Assert.Single(port.Diagnostics);
        Assert.Equal(ChimeDiagnosticSeverity.Error, error.Severity);
        Assert.Equal(ChimeDiagnosticMode.TerminalSkip, error.Mode);
        Assert.Equal(ChimeDiagnosticCategory.MissingDeathBehaviourType, error.Category);
        Assert.Equal("ChimeRingerDeathBehaviour", error.CapabilityDetail);
    }

    [Fact]
    public void RecordedProofTerminalisesPartialProfileWithOnlyOneErrorAndNoWarnings()
    {
        RecordingChimePort port = new();
        ApplyPartialAnimatorFaults(port.Animator);

        EnemyActivationPlan plan = Activate(port);

        Assert.Equal(EnemyActivationDecision.TerminalSkip, plan.Decision);
        Assert.Equal(new[] { "deactivate", "destroy", "error" }, port.Events);
        Assert.Empty(port.RegisteredGuards);
        ChimeDiagnostic error = Assert.Single(port.Diagnostics);
        Assert.Equal(ChimeDiagnosticSeverity.Error, error.Severity);
        Assert.Equal(ChimeDiagnosticMode.TerminalSkip, error.Mode);
        Assert.Equal(ChimeDiagnosticCategory.MissingTrigger, error.Category);
        Assert.Equal("HURT", error.CapabilityDetail);
    }

    [Fact]
    public void CoherentLimitedProofActivatesWithGuardAndOneWarningPerMissingCapability()
    {
        RecordingChimePort port = new();
        ApplyPartialAnimatorFaults(port.Animator);

        EnemyActivationPlan plan = Activate(port, ChimeAnimationProofOutcome.LimitedCombatCoherent);

        Assert.Equal(EnemyActivationDecision.Activate, plan.Decision);
        Assert.Equal(new[] { "install", "verify", "warn", "warn", "warn", "warn", "activate" }, port.Events);
        Assert.NotNull(port.ActiveGuard);
        Assert.True(port.ActiveGuard!.IsActive);
        Assert.Empty(port.Registry.Where(guard => !ReferenceEquals(guard, port.ActiveGuard)));
        Assert.Equal(4, port.Diagnostics.Count);
        Assert.All(port.Diagnostics, diagnostic =>
        {
            Assert.Equal(ChimeDiagnosticSeverity.Warning, diagnostic.Severity);
            Assert.Equal(ChimeDiagnosticMode.LimitedCombat, diagnostic.Mode);
            Assert.Equal("bell-1", diagnostic.Identity);
            Assert.Equal("enemy-brassRinger", diagnostic.TypeId);
            Assert.Equal(Scene, diagnostic.ActiveScene);
            Assert.Equal(1, diagnostic.Count);
            Assert.False(diagnostic.IsRepeatSummary);
        });
        Assert.Equal(
            new[]
            {
                "MissingTrigger:HURT",
                "MissingState:Cast",
                "MissingState:Hurt",
                "MissingDeathBehaviourType:ChimeRingerDeathBehaviour",
            },
            port.Diagnostics.Select(diagnostic => diagnostic.Category + ":" + diagnostic.CapabilityDetail));

        Ring(port);
        Ring(port);

        Assert.Equal(2, port.DispatchCount);
        Assert.Equal(4, port.Diagnostics.Count);
        Assert.Equal(0, port.DeactivateCount);
        Assert.Equal(0, port.DestroyCount);
    }

    [Theory]
    [InlineData((int)ChimeAnimationProofOutcome.LimitedCombatNotCoherent)]
    [InlineData((int)ChimeAnimationProofOutcome.LimitedCombatCoherent)]
    public void ThrowingAnimatorProbeCannotAuthorizeEitherOutcomeAndCleansUpOnce(int proofValue)
    {
        RecordingChimePort port = new() { ThrowsWhileProbingAnimator = true };

        EnemyActivationPlan plan = Activate(port, (ChimeAnimationProofOutcome)proofValue);
        string[] afterFirst = port.Events.ToArray();

        plan.EnsureCleanedUp();
        port.ReconsiderWakeOrReenable(plan);

        Assert.Equal(EnemyActivationDecision.TerminalSkip, plan.Decision);
        Assert.Equal(new[] { "deactivate", "destroy", "error" }, port.Events);
        Assert.Equal(afterFirst, port.Events);
        Assert.Empty(port.RegisteredGuards);
        Assert.Equal(1, port.AnimatorObservationCount);
        Assert.Equal(1, port.DeactivateCount);
        Assert.Equal(1, port.DestroyCount);
        Assert.Equal(1, port.ActiveAndGoneCount);
        Assert.Single(port.Diagnostics);
        ChimeDiagnostic error = port.Diagnostics[0];
        Assert.Equal(ChimeDiagnosticSeverity.Error, error.Severity);
        Assert.Equal(ChimeDiagnosticMode.TerminalSkip, error.Mode);
        Assert.Equal(ChimeDiagnosticCategory.AnimatorProbeFailed, error.Category);
        Assert.Equal("bell-1", error.Identity);
        Assert.Equal("enemy-brassRinger", error.TypeId);
        Assert.Equal(Scene, error.ActiveScene);
    }

    [Fact]
    public void NullAnimatorObservationFailsClosedAsProbeFailure()
    {
        RecordingChimePort port = new() { AnimatorObservationIsNull = true };

        EnemyActivationPlan plan = Activate(port);

        Assert.Equal(EnemyActivationDecision.TerminalSkip, plan.Decision);
        Assert.Equal(new[] { "deactivate", "destroy", "error" }, port.Events);
        Assert.Empty(port.RegisteredGuards);
        ChimeDiagnostic error = Assert.Single(port.Diagnostics);
        Assert.Equal(ChimeDiagnosticCategory.AnimatorProbeFailed, error.Category);
        Assert.Equal(ChimeDiagnosticSeverity.Error, error.Severity);
        Assert.Equal(ChimeDiagnosticMode.TerminalSkip, error.Mode);
    }

    [Fact]
    public void IncompleteControllerObservationFailsClosedInsteadOfBeingTrustedAsSupported()
    {
        RecordingChimePort port = new();
        port.Animator.Layers = null;
        port.Animator.Parameters = null;
        port.Animator.States = null;

        EnemyActivationPlan plan = Activate(port, ChimeAnimationProofOutcome.LimitedCombatCoherent);

        Assert.Equal(EnemyActivationDecision.TerminalSkip, plan.Decision);
        Assert.Equal(new[] { "deactivate", "destroy", "error" }, port.Events);
        Assert.Empty(port.RegisteredGuards);
        ChimeDiagnostic error = Assert.Single(port.Diagnostics);
        Assert.Equal(ChimeDiagnosticCategory.AnimatorProbeFailed, error.Category);
        Assert.Equal(ChimeDiagnosticMode.TerminalSkip, error.Mode);
    }

    [Fact]
    public void CoherentProofStillRequiresVerifiedTrapGuardBeforeDegradedActivation()
    {
        RecordingChimePort port = new() { VerificationSucceeds = false };
        RemoveParameter(port.Animator, "CAST");

        EnemyActivationPlan plan = Activate(port, ChimeAnimationProofOutcome.LimitedCombatCoherent);

        Assert.Equal(EnemyActivationDecision.TerminalSkip, plan.Decision);
        Assert.Equal(
            new[] { "install", "verify", "rollback", "deactivate", "destroy", "error" },
            port.Events);
        ChimeTrapGuard attempted = Assert.Single(port.RegisteredGuards);
        Assert.False(attempted.IsActive);
        Assert.False(attempted.ShouldDispatch());
        Assert.Empty(port.Registry);
        ChimeDiagnostic error = Assert.Single(port.Diagnostics);
        Assert.Equal(ChimeDiagnosticSeverity.Error, error.Severity);
        Assert.Equal(ChimeDiagnosticMode.TerminalSkip, error.Mode);
        Assert.Equal(ChimeDiagnosticCategory.GuardVerificationFailed, error.Category);
        Assert.Equal(1, port.AnimatorObservationCount);
    }

    [Fact]
    public void LimitedCombatWithUnavailableTrapLinkageKeepsGuardSuppressingOnlyDispatch()
    {
        RecordingChimePort port = new();
        RemoveParameter(port.Animator, "CAST");
        ChimeTrapTargetObservation[] traps = port.Linkage.Traps!;
        traps[0].IsUsable = false;

        EnemyActivationPlan plan = Activate(port, ChimeAnimationProofOutcome.LimitedCombatCoherent);

        Assert.Equal(EnemyActivationDecision.Activate, plan.Decision);
        Assert.Equal(new[] { "install", "verify", "warn", "activate" }, port.Events);
        Assert.NotNull(port.ActiveGuard);
        Assert.True(port.ActiveGuard!.IsActive);
        ChimeDiagnostic activationWarning = Assert.Single(port.Diagnostics);
        Assert.Equal(ChimeDiagnosticSeverity.Warning, activationWarning.Severity);
        Assert.Equal(ChimeDiagnosticMode.LimitedCombat, activationWarning.Mode);
        Assert.Equal(ChimeDiagnosticCategory.MissingTrigger, activationWarning.Category);
        Assert.Equal("CAST", activationWarning.CapabilityDetail);

        Ring(port);

        Assert.Equal(0, port.DispatchCount);
        Assert.Equal(new[] { "call-audio" }, port.BellEvents);
        Assert.Equal(2, port.Diagnostics.Count);
        ChimeDiagnostic trapWarning = port.Diagnostics[1];
        Assert.Equal(ChimeDiagnosticSeverity.Warning, trapWarning.Severity);
        Assert.Equal(ChimeDiagnosticMode.TrapDispatchSkipped, trapWarning.Mode);
        Assert.Equal(ChimeDiagnosticCategory.TrapTargetUnavailable, trapWarning.Category);
        Assert.Equal("bell-1", trapWarning.Identity);
        Assert.Equal("enemy-brassRinger", trapWarning.TypeId);
        Assert.Equal(Scene, trapWarning.ActiveScene);
        Assert.Equal(1, trapWarning.Count);

        traps[0].IsUsable = true;
        Ring(port);

        Assert.Equal(1, port.DispatchCount);
        Assert.Equal(new[] { "call-audio", "dispatch:SHOCK:instance-1", "call-audio" }, port.BellEvents);
        Assert.Equal(2, port.Diagnostics.Count);

        traps[0].IsUsable = false;
        Ring(port);

        Assert.Equal(1, port.DispatchCount);
        Assert.Equal(3, port.Diagnostics.Count);
        Assert.Equal(ChimeDiagnosticMode.TrapDispatchSkipped, port.Diagnostics[2].Mode);
        Assert.Equal(ChimeDiagnosticCategory.TrapTargetUnavailable, port.Diagnostics[2].Category);
        Assert.Equal(1, port.Diagnostics.Count(diagnostic => diagnostic.Mode == ChimeDiagnosticMode.LimitedCombat));
    }

    [Fact]
    public void BothCapabilitiesUnavailableUnderRecordedProofTerminalSkipsWithoutGuardOrBellCallback()
    {
        RecordingChimePort port = new();
        port.Animator.ControllerPresent = false;
        port.Animator.Layers = null;
        port.Animator.Parameters = null;
        port.Animator.States = null;
        port.Animator.DeathBehaviourTypePresent = false;
        ChimeTrapTargetObservation[] traps = port.Linkage.Traps!;
        traps[0].IsUsable = false;
        traps[0].FacilitiesUsable = false;

        EnemyActivationPlan plan = Activate(port);

        Assert.Equal(EnemyActivationDecision.TerminalSkip, plan.Decision);
        Assert.Equal(new[] { "deactivate", "destroy", "error" }, port.Events);
        Assert.Empty(port.RegisteredGuards);
        Assert.Null(port.ActiveGuard);
        Assert.Equal(0, port.ObservationCount);
        Assert.Equal(0, port.DispatchCount);
        Assert.Empty(port.BellEvents);
        ChimeDiagnostic error = Assert.Single(port.Diagnostics);
        Assert.Equal(ChimeDiagnosticSeverity.Error, error.Severity);
        Assert.Equal(ChimeDiagnosticMode.TerminalSkip, error.Mode);
        Assert.Equal(ChimeDiagnosticCategory.MissingController, error.Category);

        plan.EnsureCleanedUp();
        port.ReconsiderWakeOrReenable(plan);

        Assert.Equal(1, port.DeactivateCount);
        Assert.Equal(1, port.DestroyCount);
        Assert.Equal(1, port.ActiveAndGoneCount);
        Assert.Single(port.Diagnostics);
        Assert.Equal(0, port.DispatchCount);
        Assert.Empty(port.BellEvents);
    }

    [Fact]
    public void AnimationTerminalOutcomeIsIdempotentAndLaterWakeOrReenableCannotUndoIt()
    {
        RecordingChimePort port = new();
        RemoveParameter(port.Animator, "HURT");

        EnemyActivationPlan plan = Activate(port);
        string[] afterFirst = port.Events.ToArray();

        plan.EnsureCleanedUp();
        plan.EnsureCleanedUp();
        port.ReconsiderWakeOrReenable(plan);
        port.Startup.HasLiveManager = true;
        port.Startup.IsInactive = true;
        port.Animator = SupportedAnimator();

        Assert.Equal(EnemyActivationDecision.TerminalSkip, plan.Decision);
        Assert.Equal(afterFirst, port.Events);
        Assert.Equal(new[] { "deactivate", "destroy", "error" }, port.Events);
        Assert.Equal(1, port.DeactivateCount);
        Assert.Equal(1, port.DestroyCount);
        Assert.Equal(1, port.ActiveAndGoneCount);
        Assert.Equal(1, port.AnimatorObservationCount);
        Assert.Empty(port.RegisteredGuards);
        Assert.Null(port.ActiveGuard);
        Assert.Equal(0, port.DispatchCount);
        Assert.Empty(port.BellEvents);
        ChimeDiagnostic error = Assert.Single(port.Diagnostics);
        Assert.Equal(ChimeDiagnosticSeverity.Error, error.Severity);
        Assert.Equal(ChimeDiagnosticMode.TerminalSkip, error.Mode);
        Assert.Equal(ChimeDiagnosticCategory.MissingTrigger, error.Category);
        Assert.Equal("HURT", error.CapabilityDetail);
    }

    [Fact]
    public void CapabilityEvaluationIsFreshForEachPlacementWithTheSameIdentity()
    {
        RecordingChimePort first = new();
        RemoveParameter(first.Animator, "DEATH");
        EnemyActivationPlan firstPlan = Activate(first);

        RecordingChimePort second = new();
        EnemyActivationPlan secondPlan = Activate(second);

        RecordingChimePort third = new();
        SetStateExists(third.Animator, "Death", false);
        EnemyActivationPlan thirdPlan = Activate(third);

        Assert.Equal(EnemyActivationDecision.TerminalSkip, firstPlan.Decision);
        Assert.Equal(ChimeDiagnosticCategory.MissingTrigger, first.Diagnostics[0].Category);
        Assert.Equal(EnemyActivationDecision.Activate, secondPlan.Decision);
        Assert.Empty(second.Diagnostics);
        Assert.Equal(EnemyActivationDecision.TerminalSkip, thirdPlan.Decision);
        Assert.Equal(ChimeDiagnosticCategory.MissingState, third.Diagnostics[0].Category);
        Assert.Equal("Death", third.Diagnostics[0].CapabilityDetail);
        Assert.Equal(1, first.AnimatorObservationCount);
        Assert.Equal(1, second.AnimatorObservationCount);
        Assert.Equal(1, third.AnimatorObservationCount);
    }

    [Fact]
    public void ChangedAnimatorIsNotMaskedByAnEarlierSupportedDecisionForTheSamePort()
    {
        RecordingChimePort port = new();
        EnemyActivationPlan first = ChimeRingerPolicy.PrepareActivation(port.Identity, port);
        port.AuthorizeActivation();

        port.Animator = SupportedAnimator();
        RemoveParameter(port.Animator, "HURT");
        EnemyActivationPlan second = ChimeRingerPolicy.PrepareActivation(port.Identity, port);

        Assert.Equal(EnemyActivationDecision.Activate, first.Decision);
        Assert.Equal(EnemyActivationDecision.TerminalSkip, second.Decision);
        Assert.Equal(2, port.AnimatorObservationCount);
        ChimeDiagnostic error = Assert.Single(port.Diagnostics);
        Assert.Equal(ChimeDiagnosticSeverity.Error, error.Severity);
        Assert.Equal(ChimeDiagnosticMode.TerminalSkip, error.Mode);
        Assert.Equal(ChimeDiagnosticCategory.MissingTrigger, error.Category);
        Assert.Equal("HURT", error.CapabilityDetail);
        Assert.Equal(1, port.DeactivateCount);
        Assert.Equal(1, port.DestroyCount);
        Assert.Empty(port.Registry);
    }

    [Fact]
    public void CoherentProofDoesNotDowngradeAnAlreadySupportedAnimator()
    {
        RecordingChimePort port = new();

        EnemyActivationPlan plan = Activate(port, ChimeAnimationProofOutcome.LimitedCombatCoherent);

        Assert.Equal(EnemyActivationDecision.Activate, plan.Decision);
        Assert.Equal(new[] { "install", "verify", "activate" }, port.Events);
        Assert.Empty(port.Diagnostics);
        Assert.Equal(1, port.AnimatorObservationCount);
    }

    [Theory]
    [InlineData(false, false, false, false)]
    [InlineData(true, true, false, true)]
    [InlineData(true, true, true, false)]
    public void CoherentProofReportsEachUnavailableInyectorOnceWithoutRepeatingOnBells(
        bool injectorPresent,
        bool ownerLinked,
        bool injectorEnabled,
        bool injectorReachable)
    {
        ChimeDiagnosticCategory expected = !injectorPresent
            ? ChimeDiagnosticCategory.MissingAnimatorInyector
            : !injectorEnabled
                ? ChimeDiagnosticCategory.AnimatorInyectorDisabled
                : ChimeDiagnosticCategory.AnimatorInyectorUnreachable;
        RecordingChimePort port = new();
        port.Animator.InjectorPresent = injectorPresent;
        port.Animator.InjectorOwnerLinked = ownerLinked;
        port.Animator.InjectorEnabled = injectorEnabled;
        port.Animator.InjectorReachableAfterRootEnabled = injectorReachable;

        EnemyActivationPlan plan = Activate(port, ChimeAnimationProofOutcome.LimitedCombatCoherent);

        Assert.Equal(EnemyActivationDecision.Activate, plan.Decision);
        Assert.Equal(new[] { "install", "verify", "warn", "activate" }, port.Events);
        Assert.NotNull(port.ActiveGuard);
        Assert.True(port.ActiveGuard!.IsActive);
        ChimeDiagnostic warning = Assert.Single(port.Diagnostics);
        Assert.Equal(ChimeDiagnosticSeverity.Warning, warning.Severity);
        Assert.Equal(ChimeDiagnosticMode.LimitedCombat, warning.Mode);
        Assert.Equal(expected, warning.Category);
        Assert.Equal("ChimeRingerAnimatorInyector", warning.CapabilityDetail);
        Assert.Equal("bell-1", warning.Identity);
        Assert.Equal("enemy-brassRinger", warning.TypeId);
        Assert.Equal(Scene, warning.ActiveScene);
        Assert.Equal(1, warning.Count);
        Assert.False(warning.IsRepeatSummary);

        Ring(port);
        Ring(port);

        Assert.Equal(2, port.DispatchCount);
        Assert.Single(port.Diagnostics);
        Assert.Equal(0, port.DeactivateCount);
        Assert.Equal(0, port.DestroyCount);
    }

    [Fact]
    public void CoherentProofReportsDisabledAndUnreachableInyectorAsIndependentCapabilities()
    {
        RecordingChimePort port = new();
        port.Animator.InjectorEnabled = false;
        port.Animator.InjectorReachableAfterRootEnabled = false;

        EnemyActivationPlan plan = Activate(port, ChimeAnimationProofOutcome.LimitedCombatCoherent);

        Assert.Equal(EnemyActivationDecision.Activate, plan.Decision);
        Assert.Equal(new[] { "install", "verify", "warn", "warn", "activate" }, port.Events);
        Assert.NotNull(port.ActiveGuard);
        Assert.Equal(2, port.Diagnostics.Count);
        Assert.All(port.Diagnostics, diagnostic =>
        {
            Assert.Equal(ChimeDiagnosticSeverity.Warning, diagnostic.Severity);
            Assert.Equal(ChimeDiagnosticMode.LimitedCombat, diagnostic.Mode);
            Assert.Equal("ChimeRingerAnimatorInyector", diagnostic.CapabilityDetail);
            Assert.Equal(1, diagnostic.Count);
            Assert.False(diagnostic.IsRepeatSummary);
        });
        Assert.Equal(
            new[]
            {
                ChimeDiagnosticCategory.AnimatorInyectorDisabled,
                ChimeDiagnosticCategory.AnimatorInyectorUnreachable,
            },
            port.Diagnostics.Select(diagnostic => diagnostic.Category));

        Ring(port);

        Assert.Equal(1, port.DispatchCount);
        Assert.Equal(2, port.Diagnostics.Count);
    }

    [Fact]
    public void CoherentProofReportsAnimatorAndInyectorFaultsSeparatelyBeforeGuardedActivation()
    {
        RecordingChimePort port = new();
        port.Animator.AnimatorRunnable = false;
        port.Animator.InjectorEnabled = false;
        port.Animator.InjectorReachableAfterRootEnabled = false;

        EnemyActivationPlan plan = Activate(port, ChimeAnimationProofOutcome.LimitedCombatCoherent);

        Assert.Equal(EnemyActivationDecision.Activate, plan.Decision);
        Assert.Equal(new[] { "install", "verify", "warn", "warn", "warn", "activate" }, port.Events);
        Assert.NotNull(port.ActiveGuard);
        Assert.True(port.ActiveGuard!.IsActive);
        Assert.Equal(
            new[]
            {
                "AnimatorDisabled:Animator",
                "AnimatorInyectorDisabled:ChimeRingerAnimatorInyector",
                "AnimatorInyectorUnreachable:ChimeRingerAnimatorInyector",
            },
            port.Diagnostics.Select(diagnostic => diagnostic.Category + ":" + diagnostic.CapabilityDetail));
        Assert.All(port.Diagnostics, diagnostic =>
        {
            Assert.Equal(ChimeDiagnosticSeverity.Warning, diagnostic.Severity);
            Assert.Equal(ChimeDiagnosticMode.LimitedCombat, diagnostic.Mode);
            Assert.Equal("bell-1", diagnostic.Identity);
            Assert.Equal("enemy-brassRinger", diagnostic.TypeId);
            Assert.Equal(Scene, diagnostic.ActiveScene);
            Assert.Equal(1, diagnostic.Count);
            Assert.False(diagnostic.IsRepeatSummary);
        });

        Ring(port);
        Ring(port);

        Assert.Equal(2, port.DispatchCount);
        Assert.Equal(3, port.Diagnostics.Count);
    }

    [Fact]
    public void TerminalDiagnosticFormatLabelsConfirmedMissingAnimatorCapabilitySeparately()
    {
        ChimeDiagnostic diagnostic = TerminalDiagnostic(
            ChimeDiagnosticCategory.MissingController,
            "RuntimeAnimatorController");

        ChimeFormattedDiagnostic formatted = ChimeDiagnosticFormatter.Format(diagnostic);

        Assert.Equal(ChimeDiagnosticSeverity.Error, formatted.Severity);
        Assert.Contains("[enemy-brassRinger]", formatted.Message);
        Assert.Contains("mode=TerminalSkip", formatted.Message);
        Assert.Contains("edit='bell-format'", formatted.Message);
        Assert.Contains($"scene='{Scene}'", formatted.Message);
        Assert.Contains(
            "missingCapability=MissingController capability='RuntimeAnimatorController'",
            formatted.Message);
        Assert.DoesNotContain("failure=", formatted.Message);
    }

    [Fact]
    public void TerminalDiagnosticFormatLabelsAbsentCleanupBehaviourTypeAsAMissingType()
    {
        ChimeDiagnostic diagnostic = TerminalDiagnostic(
            ChimeDiagnosticCategory.MissingDeathBehaviourType,
            "ChimeRingerDeathBehaviour");

        ChimeFormattedDiagnostic formatted = ChimeDiagnosticFormatter.Format(diagnostic);

        Assert.Equal(ChimeDiagnosticSeverity.Error, formatted.Severity);
        Assert.Contains("[enemy-brassRinger]", formatted.Message);
        Assert.Contains("mode=TerminalSkip", formatted.Message);
        Assert.Contains("edit='bell-format'", formatted.Message);
        Assert.Contains($"scene='{Scene}'", formatted.Message);
        Assert.Contains(
            "missingCapability=MissingDeathBehaviourType capability='ChimeRingerDeathBehaviour'",
            formatted.Message);
        Assert.DoesNotContain("failure=", formatted.Message);
    }

    [Fact]
    public void TerminalDiagnosticFormatDoesNotCallAnUnknownAnimatorProbeFailureMissing()
    {
        ChimeDiagnostic diagnostic = TerminalDiagnostic(
            ChimeDiagnosticCategory.AnimatorProbeFailed,
            capabilityDetail: null);

        ChimeFormattedDiagnostic formatted = ChimeDiagnosticFormatter.Format(diagnostic);

        Assert.Equal(ChimeDiagnosticSeverity.Error, formatted.Severity);
        Assert.Contains("[enemy-brassRinger]", formatted.Message);
        Assert.Contains("mode=TerminalSkip", formatted.Message);
        Assert.Contains("edit='bell-format'", formatted.Message);
        Assert.Contains($"scene='{Scene}'", formatted.Message);
        Assert.Contains("failure=AnimatorProbeFailed", formatted.Message);
        Assert.DoesNotContain("missingCapability", formatted.Message);
        Assert.DoesNotContain("capability='", formatted.Message);
    }

    [Fact]
    public void TerminalDiagnosticFormatKeepsGenericGuardFailureOutOfAnimatorCapabilities()
    {
        ChimeDiagnostic diagnostic = TerminalDiagnostic(
            ChimeDiagnosticCategory.GuardInstallFailed,
            capabilityDetail: null);

        ChimeFormattedDiagnostic formatted = ChimeDiagnosticFormatter.Format(diagnostic);

        Assert.Equal(ChimeDiagnosticSeverity.Error, formatted.Severity);
        Assert.Contains("[enemy-brassRinger]", formatted.Message);
        Assert.Contains("mode=TerminalSkip", formatted.Message);
        Assert.Contains("edit='bell-format'", formatted.Message);
        Assert.Contains($"scene='{Scene}'", formatted.Message);
        Assert.Contains("failure=GuardInstallFailed", formatted.Message);
        Assert.DoesNotContain("missingCapability", formatted.Message);
        Assert.DoesNotContain("capability='", formatted.Message);
    }

    [Theory]
    [InlineData((int)ChimeDiagnosticCategory.AnimatorInyectorDisabled)]
    [InlineData((int)ChimeDiagnosticCategory.AnimatorInyectorUnreachable)]
    public void LimitedProofWarningFormatKeepsUnrunnableInyectorAsAMissingCapability(
        int categoryValue)
    {
        ChimeDiagnosticCategory category = (ChimeDiagnosticCategory)categoryValue;
        ChimeDiagnostic diagnostic = new ChimeDiagnostic(
            ChimeDiagnosticSeverity.Warning,
            ChimeDiagnosticMode.LimitedCombat,
            category,
            TrapProviderState.Unknown,
            "bell-format",
            ChimeRingerPolicy.TypeId,
            Scene,
            1,
            false,
            "ChimeRingerAnimatorInyector");

        ChimeFormattedDiagnostic formatted = ChimeDiagnosticFormatter.Format(diagnostic);

        Assert.Equal(ChimeDiagnosticSeverity.Warning, formatted.Severity);
        Assert.Contains("[enemy-brassRinger]", formatted.Message);
        Assert.Contains("mode=LimitedCombat", formatted.Message);
        Assert.Contains("edit='bell-format'", formatted.Message);
        Assert.Contains($"scene='{Scene}'", formatted.Message);
        Assert.Contains(
            $"missingCapability={category} capability='ChimeRingerAnimatorInyector'",
            formatted.Message);
        Assert.DoesNotContain("failure=", formatted.Message);
        Assert.DoesNotContain("linkage=", formatted.Message);
    }

    private static ChimeDiagnostic TerminalDiagnostic(
        ChimeDiagnosticCategory category,
        string? capabilityDetail)
    {
        return new ChimeDiagnostic(
            ChimeDiagnosticSeverity.Error,
            ChimeDiagnosticMode.TerminalSkip,
            category,
            TrapProviderState.Unknown,
            "bell-format",
            ChimeRingerPolicy.TypeId,
            Scene,
            1,
            false,
            capabilityDetail);
    }

    private static ChimeAnimatorObservation SupportedAnimator()
    {
        return new ChimeAnimatorObservation
        {
            AnimatorPresent = true,
            AnimatorRunnable = true,
            InjectorPresent = true,
            InjectorOwnerLinked = true,
            InjectorEnabled = true,
            InjectorReachableAfterRootEnabled = true,
            ControllerPresent = true,
            AnimatorInitialized = true,
            ControllerIsNativeRuntimeController = true,
            Layers = new string?[] { ChimeRingerAnimationProfile.BaseLayer, "Unused Extra Layer" },
            Parameters = new[]
            {
                Parameter(ChimeRingerAnimationProfile.CastTrigger, ChimeAnimatorParameterKind.Trigger),
                Parameter(ChimeRingerAnimationProfile.DeathTrigger, ChimeAnimatorParameterKind.Trigger),
                Parameter(ChimeRingerAnimationProfile.HurtTrigger, ChimeAnimatorParameterKind.Trigger),
                Parameter("UnrelatedBool", ChimeAnimatorParameterKind.Bool),
            },
            States = new[]
            {
                State(ChimeRingerAnimationProfile.IdleState, true),
                State(ChimeRingerAnimationProfile.CastState, true),
                State(ChimeRingerAnimationProfile.HurtState, true),
                State(ChimeRingerAnimationProfile.DeathState, true),
            },
            DeathBehaviourTypePresent = true,
        };
    }

    private static ChimeAnimatorParameterObservation Parameter(string name, ChimeAnimatorParameterKind kind)
    {
        return new ChimeAnimatorParameterObservation { Name = name, Kind = kind };
    }

    private static ChimeAnimatorStateObservation State(string name, bool exists)
    {
        return new ChimeAnimatorStateObservation { Name = name, Exists = exists };
    }

    private static void RemoveParameter(ChimeAnimatorObservation observation, string name)
    {
        List<ChimeAnimatorParameterObservation?> kept = new();
        foreach (ChimeAnimatorParameterObservation? parameter in observation.Parameters!)
        {
            if (parameter != null && !string.Equals(parameter.Name, name, StringComparison.Ordinal))
                kept.Add(parameter);
        }

        observation.Parameters = kept.ToArray();
    }

    private static void SetParameterKind(
        ChimeAnimatorObservation observation,
        string name,
        ChimeAnimatorParameterKind kind)
    {
        foreach (ChimeAnimatorParameterObservation? parameter in observation.Parameters!)
        {
            if (parameter != null && string.Equals(parameter.Name, name, StringComparison.Ordinal))
                parameter.Kind = kind;
        }
    }

    private static void SetStateExists(ChimeAnimatorObservation observation, string name, bool exists)
    {
        foreach (ChimeAnimatorStateObservation? state in observation.States!)
        {
            if (state != null && string.Equals(state.Name, name, StringComparison.Ordinal))
                state.Exists = exists;
        }
    }

    private static void ApplyPartialAnimatorFaults(ChimeAnimatorObservation observation)
    {
        RemoveParameter(observation, "HURT");
        // Duplicate unusable parameter/state entries must not multiply warnings for one capability.
        List<ChimeAnimatorParameterObservation?> parameters = new(observation.Parameters!);
        parameters.Add(Parameter("HURT", ChimeAnimatorParameterKind.Bool));
        parameters.Add(Parameter("HURT", ChimeAnimatorParameterKind.Bool));
        observation.Parameters = parameters.ToArray();
        SetStateExists(observation, "Cast", false);
        SetStateExists(observation, "Hurt", false);
        List<ChimeAnimatorStateObservation?> states = new(observation.States!);
        states.Add(State("Cast", false));
        states.Add(State("Hurt", false));
        observation.States = states.ToArray();
        observation.DeathBehaviourTypePresent = false;
    }

    private static EnemyActivationPlan Activate(RecordingChimePort port)
    {
        return Activate(port, ChimeAnimationProofOutcome.LimitedCombatNotCoherent);
    }

    private static EnemyActivationPlan Activate(RecordingChimePort port, ChimeAnimationProofOutcome proof)
    {
        EnemyActivationPlan plan = ChimeRingerPolicy.PrepareActivation(port.Identity, port, proof);
        if (plan.Decision == EnemyActivationDecision.Activate)
        {
            port.AuthorizeActivation();
            port.Events.Add("activate");
        }
        else
        {
            plan.EnsureCleanedUp();
        }

        return plan;
    }

    private static void Ring(RecordingChimePort port)
    {
        if (port.ActiveGuard!.ShouldDispatch())
            port.DispatchOriginal();
        port.PlayCallerAudio();
    }

    private static ChimeTrapTargetObservation Target(string triggerId, bool targetUsable, bool facilitiesUsable)
    {
        return new ChimeTrapTargetObservation
        {
            TriggerId = triggerId,
            IsUsable = targetUsable,
            FacilitiesUsable = facilitiesUsable,
        };
    }

    internal enum ProviderFault
    {
        MissingTriggerer,
        MissingManager,
        TriggererDisabled,
        ManagerDisabled,
        TriggererInactive,
        ManagerInactive,
        ManagerWrongScene,
        TriggererWrongScene,
        ManagerSceneUnknown,
        UninitializedList,
        UnreadableList,
        OwnerDestroyed,
    }

    internal static class ProviderFaultExtensions
    {
        internal static void Apply(ProviderFault fault, ChimeTrapObservation linkage)
        {
            switch (fault)
            {
                case ProviderFault.MissingTriggerer: linkage.TriggererPresent = false; break;
                case ProviderFault.MissingManager: linkage.ManagerPresent = false; break;
                case ProviderFault.TriggererDisabled: linkage.TriggererEnabled = false; break;
                case ProviderFault.ManagerDisabled: linkage.ManagerEnabled = false; break;
                case ProviderFault.TriggererInactive: linkage.TriggererActiveInHierarchy = false; break;
                case ProviderFault.ManagerInactive: linkage.ManagerActiveInHierarchy = false; break;
                case ProviderFault.ManagerWrongScene: linkage.ManagerScene = "D01BZ01S01_LOGIC"; break;
                case ProviderFault.TriggererWrongScene: linkage.TriggererScene = "D01BZ01S01_LOGIC"; break;
                case ProviderFault.ManagerSceneUnknown: linkage.ManagerScene = string.Empty; break;
                case ProviderFault.UninitializedList:
                    linkage.TrapListInitialized = false;
                    linkage.Traps = null!;
                    break;
                case ProviderFault.UnreadableList: linkage.Traps = null!; break;
                case ProviderFault.OwnerDestroyed: linkage.OwnerAlive = false; break;
                default: throw new ArgumentOutOfRangeException(nameof(fault));
            }
        }
    }

    internal enum ActivationFault
    {
        MissingTriggerer,
        MissingManager,
        UnexpectedType,
        DeadOwner,
        AlreadyActive,
    }

    internal static class ActivationFaultExtensions
    {
        internal static void Apply(ActivationFault fault, ChimeStartupObservation startup)
        {
            switch (fault)
            {
                case ActivationFault.MissingTriggerer: startup.HasLiveTriggerer = false; break;
                case ActivationFault.MissingManager:
                    startup.HasLiveManager = false;
                    break;
                case ActivationFault.UnexpectedType: startup.IsOwnedChime = false; break;
                case ActivationFault.DeadOwner: startup.IsAlive = false; break;
                case ActivationFault.AlreadyActive: startup.IsInactive = false; break;
                default: throw new ArgumentOutOfRangeException(nameof(fault));
            }
        }
    }

    /// <summary>Recording game-facing port. No member here is a Unity or Harmony adapter.</summary>
    internal sealed class RecordingChimePort : IChimeActivationPort, IChimeDiagnosticSink
    {
        private bool _activated;
        private bool _deactivated;
        private bool _destroyed;

        internal RecordingChimePort(string identity = "bell-1")
        {
            Identity = identity;
            Startup = new ChimeStartupObservation
            {
                IsAlive = true,
                IsOwnedChime = true,
                IsInactive = true,
                HasLiveTriggerer = true,
                HasLiveManager = true,
                ActiveScene = Scene,
            };
            Linkage = new ChimeTrapObservation
            {
                OwnerAlive = true,
                TriggererPresent = true,
                TriggererEnabled = true,
                TriggererActiveInHierarchy = true,
                TriggererScene = Scene,
                ManagerPresent = true,
                ManagerEnabled = true,
                ManagerActiveInHierarchy = true,
                ManagerScene = Scene,
                TrapListInitialized = true,
                Traps = new[] { Target("SHOCK", targetUsable: true, facilitiesUsable: true) },
                TriggerId = "SHOCK",
                ActiveScene = Scene,
            };
            Animator = SupportedAnimator();
        }

        internal string Identity { get; }
        internal ChimeStartupObservation Startup { get; }
        internal ChimeTrapObservation Linkage { get; }
        internal ChimeAnimatorObservation Animator { get; set; }
        public IChimeDiagnosticSink DiagnosticSink => this;
        internal List<string> Events { get; } = new();
        internal List<string> BellEvents { get; } = new();
        internal List<ChimeDiagnostic> Diagnostics { get; } = new();
        internal List<ChimeTrapGuard> RegisteredGuards { get; } = new();
        internal Dictionary<string, ChimeTrapGuard> RegistryByOwner { get; } = new();
        internal IReadOnlyCollection<ChimeTrapGuard> Registry => RegistryByOwner.Values;
        internal ChimeTrapGuard? ActiveGuard { get; private set; }
        internal int DispatchCount { get; private set; }
        internal int ObservationCount { get; private set; }
        internal int StartupObservationCount { get; private set; }
        internal int EstablishmentAttempts { get; private set; }
        internal int AnimatorObservationCount { get; private set; }
        internal int DeactivateCount { get; private set; }
        internal int DestroyCount { get; private set; }
        internal int ActiveAndGoneCount { get; private set; }
        internal bool InstallReturns { get; set; } = true;
        internal bool RegisterEvenWhenInstallFails { get; set; }
        internal bool VerificationSucceeds { get; set; } = true;
        internal bool ThrowsWhileObserving { get; set; }
        internal bool ObservationIsNull { get; set; }
        internal bool ThrowsWhilePreparingStartup { get; set; }
        internal bool ThrowsOnReobservedStartup { get; set; }
        internal bool EstablishmentThrows { get; set; }
        internal bool EstablishReturns { get; set; } = true;
        internal bool EstablishmentCompletesStartup { get; set; } = true;
        internal bool ThrowsWhileProbingAnimator { get; set; }
        internal bool AnimatorObservationIsNull { get; set; }
        internal bool InstallThrows { get; set; }
        internal bool VerificationThrows { get; set; }
        internal bool RollbackThrows { get; set; }
        internal bool DeactivateThrows { get; set; }
        internal bool DestroyThrows { get; set; }
        internal bool ReportThrows { get; set; }
        internal int ReportCount { get; private set; }

        internal void AuthorizeActivation()
        {
            _activated = true;
            ActiveGuard = RegisteredGuards[RegisteredGuards.Count - 1];
        }

        internal void DispatchOriginal()
        {
            Assert.True(_activated && !_deactivated && !_destroyed);
            DispatchCount++;
            BellEvents.Add("dispatch:" + Linkage.TriggerId + ":instance-1");
        }

        internal void PlayCallerAudio()
        {
            BellEvents.Add("call-audio");
        }

        internal void RetireActiveGuard()
        {
            if (ActiveGuard != null)
                RegistryByOwner.Remove(Identity);
            ActiveGuard?.Retire();
        }

        internal void ReconsiderWakeOrReenable(EnemyActivationPlan plan)
        {
            if (plan.Decision == EnemyActivationDecision.TerminalSkip)
                plan.EnsureCleanedUp();
        }

        public ChimeStartupObservation ObserveStartup()
        {
            StartupObservationCount++;
            if (ThrowsWhilePreparingStartup)
                throw new InvalidOperationException("startup probe failed before installation");
            if (StartupObservationCount > 1 && ThrowsOnReobservedStartup)
                throw new InvalidOperationException("startup reobservation failed after preparation");
            return Startup;
        }

        public bool TryEstablishMissingStartupManager()
        {
            EstablishmentAttempts++;
            Events.Add("establish-startup-manager");
            if (EstablishmentThrows)
                throw new InvalidOperationException("startup manager preparation failed");
            if (!EstablishReturns)
                return false;
            if (!EstablishmentCompletesStartup)
                return true;

            Startup.HasLiveManager = true;
            Linkage.ManagerPresent = true;
            Linkage.ManagerEnabled = true;
            Linkage.ManagerActiveInHierarchy = false;
            Linkage.ManagerIsOwnerPrivateFallback = true;
            return true;
        }

        public ChimeAnimatorObservation? ObserveAnimator()
        {
            AnimatorObservationCount++;
            if (ThrowsWhileProbingAnimator)
                throw new InvalidOperationException("animator capability probe failed before installation");
            if (AnimatorObservationIsNull)
                return null;
            return Animator;
        }

        public ChimeTrapObservation ObserveTrapLinkage()
        {
            ObservationCount++;
            if (ThrowsWhileObserving)
                throw new InvalidOperationException("probe failed before original dispatch");
            if (ObservationIsNull)
                return null!;
            return Linkage;
        }

        public bool TryInstallGuard(ChimeTrapGuard guard)
        {
            Events.Add("install");
            if (InstallReturns || RegisterEvenWhenInstallFails)
            {
                if (RegistryByOwner.ContainsKey(guard.OwnerIdentity))
                    return false;
                RegistryByOwner.Add(guard.OwnerIdentity, guard);
                RegisteredGuards.Add(guard);
            }
            if (InstallThrows)
                throw new InvalidOperationException("guard installation failed after partial registration");
            return InstallReturns;
        }

        public bool VerifyGuardInstalled(ChimeTrapGuard guard)
        {
            Events.Add("verify");
            if (VerificationThrows)
                throw new InvalidOperationException("guard verification could not read the lease");
            return VerificationSucceeds
                && RegistryByOwner.TryGetValue(guard.OwnerIdentity, out ChimeTrapGuard? installed)
                && ReferenceEquals(installed, guard);
        }

        public void RollBackGuard(ChimeTrapGuard guard)
        {
            Events.Add("rollback");
            if (RollbackThrows)
                throw new InvalidOperationException("rollback failed during terminal cleanup");
            if (RegistryByOwner.TryGetValue(guard.OwnerIdentity, out ChimeTrapGuard? installed)
                && ReferenceEquals(installed, guard))
            {
                RegistryByOwner.Remove(guard.OwnerIdentity);
            }
            guard.Retire();
        }

        public void DeactivateOwner()
        {
            Events.Add("deactivate");
            DeactivateCount++;
            if (DeactivateThrows)
                throw new InvalidOperationException("deactivation failed during terminal cleanup");
            _deactivated = true;
            _activated = false;
        }

        public void DestroyOwner()
        {
            Events.Add("destroy");
            DestroyCount++;
            if (DestroyThrows)
                throw new InvalidOperationException("destruction failed during terminal cleanup");
            if (_deactivated && !_activated && !_destroyed)
                ActiveAndGoneCount++;
            _destroyed = true;
            if (RegistryByOwner.TryGetValue(Identity, out ChimeTrapGuard? installed))
                installed.Retire();
            RegistryByOwner.Remove(Identity);
        }

        public void Report(ChimeDiagnostic diagnostic)
        {
            ReportCount++;
            Diagnostics.Add(diagnostic);
            Events.Add(diagnostic.Severity == ChimeDiagnosticSeverity.Error ? "error" : "warn");
            if (ReportThrows)
                throw new InvalidOperationException("diagnostic reporting failed during terminal cleanup");
        }
    }
}
