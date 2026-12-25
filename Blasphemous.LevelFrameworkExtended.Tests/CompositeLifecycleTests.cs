using Blasphemous.LevelFrameworkExtended.ObjectLoaders;
using System.Collections.Generic;
using Xunit;

namespace Blasphemous.LevelFrameworkExtended.CompositeLifecycleTests;

/// <summary>
/// Exercises the Unity-free composite lifecycle with a recording resource: a missing base is not
/// published, a missing addition clears and cleans up the base once, and a complete pair attaches.
/// </summary>
public class CompositeLifecycleTests
{
    [Fact]
    public void MissingBasePublishesNoResultAndNeverAttachesOrCleansUp()
    {
        RecordingComposite composite = new(preserveOffset: true);

        composite.Lifecycle.AcceptBase(null);
        Assert.Null(composite.Lifecycle.Result);

        composite.Lifecycle.AcceptAddition(new FakeResource("addition"));

        Assert.Null(composite.Lifecycle.Result);
        Assert.Empty(composite.Events);
        Assert.Null(composite.AttachedBase);
        Assert.Null(composite.AttachedAddition);
        Assert.Empty(composite.Deactivated);
        Assert.Empty(composite.Destroyed);
    }

    [Fact]
    public void MissingAdditionClearsResultBeforeDeactivatingAndDestroyingBaseExactlyOnce()
    {
        RecordingComposite composite = new(preserveOffset: true);
        FakeResource baseObject = new("base");
        composite.Lifecycle.AcceptBase(baseObject);
        Assert.Same(baseObject, composite.Lifecycle.Result);

        composite.Lifecycle.AcceptAddition(null);

        Assert.Null(composite.Lifecycle.Result);
        Assert.Equal(
            new[] { "deactivate:base", "destroy:base" },
            composite.Events);
        Assert.Same(baseObject, Assert.Single(composite.Deactivated));
        Assert.Same(baseObject, Assert.Single(composite.Destroyed));
        Assert.Null(composite.ResultAtDeactivate);
        Assert.Null(composite.ResultAtDestroy);
        Assert.Null(composite.AttachedBase);
        Assert.Null(composite.AttachedAddition);

        composite.Lifecycle.AcceptAddition(null);
        composite.Lifecycle.AcceptAddition(new FakeResource("late-addition"));

        Assert.Null(composite.Lifecycle.Result);
        Assert.Equal(
            new[] { "deactivate:base", "destroy:base" },
            composite.Events);
        Assert.Single(composite.Deactivated);
        Assert.Single(composite.Destroyed);
        Assert.Null(composite.AttachedBase);
        Assert.Null(composite.AttachedAddition);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void CompletePairPublishesBaseAndAttachesAdditionWithRequestedOffset(bool preserveOffset)
    {
        RecordingComposite composite = new(preserveOffset);
        FakeResource baseObject = new("base");
        FakeResource addition = new("addition");
        composite.Lifecycle.AcceptBase(baseObject);

        composite.Lifecycle.AcceptAddition(addition);

        Assert.Same(baseObject, composite.Lifecycle.Result);
        Assert.Equal(new[] { "attach" }, composite.Events);
        Assert.Same(baseObject, composite.AttachedBase);
        Assert.Same(addition, composite.AttachedAddition);
        Assert.Equal(preserveOffset, composite.AttachedPreserveOffset);
        Assert.Empty(composite.Deactivated);
        Assert.Empty(composite.Destroyed);
    }

    private sealed class FakeResource
    {
        internal FakeResource(string name)
        {
            Name = name;
        }

        internal string Name { get; }
    }

    private sealed class RecordingComposite
    {
        internal RecordingComposite(bool preserveOffset)
        {
            CompositeLifecycle<FakeResource>? lifecycle = null;
            lifecycle = new CompositeLifecycle<FakeResource>(
                preserveOffset,
                (baseObject, addition, keepOffset) =>
                {
                    Events.Add("attach");
                    AttachedBase = baseObject;
                    AttachedAddition = addition;
                    AttachedPreserveOffset = keepOffset;
                },
                baseObject =>
                {
                    Events.Add("deactivate:" + baseObject.Name);
                    Deactivated.Add(baseObject);
                    ResultAtDeactivate = lifecycle!.Result;
                },
                baseObject =>
                {
                    Events.Add("destroy:" + baseObject.Name);
                    Destroyed.Add(baseObject);
                    ResultAtDestroy = lifecycle!.Result;
                });
            Lifecycle = lifecycle;
        }

        internal CompositeLifecycle<FakeResource> Lifecycle { get; }

        internal List<string> Events { get; } = new();

        internal FakeResource? AttachedBase { get; private set; }

        internal FakeResource? AttachedAddition { get; private set; }

        internal bool? AttachedPreserveOffset { get; private set; }

        internal List<FakeResource> Deactivated { get; } = new();

        internal List<FakeResource> Destroyed { get; } = new();

        internal FakeResource? ResultAtDeactivate { get; private set; }

        internal FakeResource? ResultAtDestroy { get; private set; }
    }
}
