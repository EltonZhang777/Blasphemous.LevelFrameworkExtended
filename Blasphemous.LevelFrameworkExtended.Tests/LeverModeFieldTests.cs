using System.Reflection;
using System.Runtime.Serialization;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Levers;
using Tools.Level.Interactables;
using Xunit;

namespace Blasphemous.LevelFrameworkExtended.LeverModeFieldTests;

/// <summary>
/// Covers the write into <c>Lever.mode</c> through <see cref="LeverModeField"/>. The GameLibs
/// reference declares the field public while the shipped assembly declares it private, so the
/// reflective lookup is also checked against a stand-in type with a private field.
/// </summary>
public class LeverModeFieldTests
{
    private sealed class PrivateModeHolder
    {
        private LeverMode mode = LeverMode.OneActivation;

        public LeverMode Read()
        {
            return mode;
        }
    }

    [Fact]
    public void FindLocatesAPrivateInstanceField()
    {
        FieldInfo? field = LeverModeField.Find(typeof(PrivateModeHolder));

        Assert.NotNull(field);
        Assert.True(field!.IsPrivate);
    }

    [Fact]
    public void TryApplyWritesTheModeOfALever()
    {
        Lever lever = (Lever)FormatterServices.GetUninitializedObject(typeof(Lever));

        Assert.True(LeverModeField.TryApply(lever, LeverMode.Elevator));

        FieldInfo field = LeverModeField.Find(typeof(Lever))!;
        Assert.Equal(LeverMode.Elevator, field.GetValue(lever));
    }
}
