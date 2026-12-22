using Blasphemous.LevelFrameworkExtended.Patches;
using System;
using System.Reflection;
using System.Runtime.Serialization;
using Tools.Level.Actionables;
using Xunit;

namespace Blasphemous.LevelFrameworkExtended.SwitchFlagRepairTests;

/// <summary>
/// Covers the consumed state the load-time repair reads from a restored glass-cover receiver.
/// The Unity object graph cannot run in a unit test, so the test uses an uninitialised receiver
/// and the private field the game's own restore method assigns.
/// </summary>
public class SwitchFlagRepairTests
{
    [Fact]
    public void TheConsumedStateIsReadFromTheReceiversOwnField()
    {
        TriggerReceiver receiver = (TriggerReceiver)FormatterServices.GetUninitializedObject(typeof(TriggerReceiver));
        Assert.False(PersistentManager_LoadFlagRepair_Patch.IsAlreadyUsed(receiver));

        FieldInfo? field = typeof(TriggerReceiver).GetField(
            "alreadyUsed",
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        Assert.NotNull(field);
        field!.SetValue(receiver, true);

        Assert.True(PersistentManager_LoadFlagRepair_Patch.IsAlreadyUsed(receiver));
    }
}
