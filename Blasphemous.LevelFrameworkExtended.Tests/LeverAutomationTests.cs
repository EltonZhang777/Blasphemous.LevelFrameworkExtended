using System;
using System.Reflection;
using System.Runtime.Serialization;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Levers;
using Tools.Level.Interactables;
using Xunit;

namespace Blasphemous.LevelFrameworkExtended.LeverAutomationTests;

/// <summary>
/// Covers detaching a cloned lever from the automation of the scene it was loaded from. The
/// GameLibs reference exposes <c>IgnorePersistence</c> as a public field while the shipped assembly
/// declares it protected, so the write is checked against a stand-in with a private field as well.
/// </summary>
public class LeverAutomationTests
{
    private class SuppressingBase
    {
        private bool IgnorePersistence = true;

        public bool Read()
        {
            return IgnorePersistence;
        }
    }

    private sealed class SuppressingHolder : SuppressingBase
    {
    }

    [Theory]
    [InlineData("HutongGames.PlayMaker.PlayMakerFSM", true)]
    [InlineData("HutongGames.PlayMaker.PlayMakerFSM2", false)]
    [InlineData("PlayMakerFSM", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void OnlyThePlayMakerFsmTypeCountsAsInheritedAutomation(string? typeFullName, bool expected)
    {
        Assert.Equal(expected, LeverAutomation.IsInheritedAutomation(typeFullName));
    }

    [Fact]
    public void FindFieldWalksTheBaseTypes()
    {
        FieldInfo? field = LeverAutomation.FindField(
            typeof(SuppressingHolder),
            LeverAutomation.PersistenceSuppressionField);

        Assert.NotNull(field);
        Assert.True(field!.IsPrivate);
    }

    [Fact]
    public void FindFieldReturnsNullWhenNoTypeDeclaresIt()
    {
        Assert.Null(LeverAutomation.FindField(typeof(SuppressingHolder), "NoSuchField"));
    }

    [Fact]
    public void TryAllowPersistenceClearsTheSuppressionOfALever()
    {
        Lever lever = (Lever)FormatterServices.GetUninitializedObject(typeof(Lever));
        lever.IgnorePersistence = true;

        Assert.True(LeverAutomation.TryAllowPersistence(lever));

        Assert.False(lever.IgnorePersistence);
    }
}
