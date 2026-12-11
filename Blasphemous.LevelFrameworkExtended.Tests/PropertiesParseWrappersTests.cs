using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;
using Xunit;

namespace Blasphemous.LevelFrameworkExtended.PropertiesParseWrappersTests;

public class PropertiesParseWrappersTests
{
    // Real property rows taken from
    // resources/levels/Level Framework Extended/D17Z01S01.json, addition type
    // 'platform-droppable-brotherhood'.
    [Fact]
    public void FillableBindsRealDroppablePlatformRow()
    {
        FillableProperties props = FillableProperties.Parse(new[]
        {
            "object_method = fill",
            "x_boundary = inner",
            "x_adjust = left",
            "y_boundary = none",
            "left = -989",
            "right = -977"
        });

        Assert.Equal(FillableProperties.ObjectMethod.Fill, props.Method);
        Assert.Equal(FillableProperties.BoundaryType.Inner, props.XBoundary);
        Assert.Equal(FillableProperties.XAdjustDirection.Left, props.XAdjust);
        Assert.Equal(FillableProperties.BoundaryType.None, props.YBoundary);
        Assert.Equal(-989f, props.Left!.Value);
        Assert.Equal(-977f, props.Right!.Value);
        Assert.Null(props.Top);
        Assert.Null(props.Bottom);
    }

    // Real property rows taken from the same file, addition type 'ladder-brotherhood'.
    [Fact]
    public void LadderBindsRealLadderRow()
    {
        LadderProperties props = LadderProperties.Parse(new[]
        {
            "object_method = fill",
            "y_boundary = inner",
            "top = 42.3",
            "bottom = 20",
            "y_adjust = top"
        });

        Assert.Equal(LadderProperties.ObjectMethod.Fill, props.Method);
        Assert.Equal(LadderProperties.BoundaryType.Inner, props.YBoundary);
        Assert.Equal(FillableProperties.YAdjustDirection.Top, props.YAdjust);
        Assert.Equal(42.3f, props.Top!.Value);
        Assert.Equal(20f, props.Bottom!.Value);
    }

    // The old implementation only bound these because it lower-cased the value first.
    // Values must now bind with case preserved.
    [Theory]
    [InlineData("fill")]
    [InlineData("Fill")]
    [InlineData("FILL")]
    public void FillableMethodBindsEveryValueCase(string value)
    {
        FillableProperties props = FillableProperties.Parse(new[] { "object_method = " + value });
        Assert.Equal(FillableProperties.ObjectMethod.Fill, props.Method);
    }

    [Theory]
    [InlineData("inner")]
    [InlineData("Inner")]
    [InlineData("INNER")]
    public void FillableBoundaryBindsEveryValueCase(string value)
    {
        FillableProperties props = FillableProperties.Parse(new[] { "x_boundary = " + value });
        Assert.Equal(FillableProperties.BoundaryType.Inner, props.XBoundary);
    }

    [Theory]
    [InlineData("outer")]
    [InlineData("Outer")]
    [InlineData("OUTER")]
    public void LadderBoundaryBindsEveryValueCase(string value)
    {
        LadderProperties props = LadderProperties.Parse(new[] { "y_boundary = " + value });
        Assert.Equal(LadderProperties.BoundaryType.Outer, props.YBoundary);
    }

    [Theory]
    [InlineData("top")]
    [InlineData("Top")]
    [InlineData("TOP")]
    public void LadderAdjustBindsEveryValueCase(string value)
    {
        LadderProperties props = LadderProperties.Parse(new[] { "y_adjust = " + value });
        Assert.Equal(FillableProperties.YAdjustDirection.Top, props.YAdjust);
    }

    [Theory]
    [InlineData("left")]
    [InlineData("Left")]
    [InlineData("LEFT")]
    public void FillableAdjustBindsEveryValueCase(string value)
    {
        FillableProperties props = FillableProperties.Parse(new[] { "x_adjust = " + value });
        Assert.Equal(FillableProperties.XAdjustDirection.Left, props.XAdjust);
    }

    // The old implementation lower-cased the key too, so mixed-case keys bound.
    [Theory]
    [InlineData("Y_BOUNDARY")]
    [InlineData("y_Boundary")]
    [InlineData("y_boundary")]
    public void LadderBindsEveryKeyCase(string key)
    {
        LadderProperties props = LadderProperties.Parse(new[] { key + " = outer" });
        Assert.Equal(LadderProperties.BoundaryType.Outer, props.YBoundary);
    }

    [Theory]
    [InlineData("Object_Method")]
    [InlineData("OBJECT_METHOD")]
    [InlineData("object_method")]
    public void FillableBindsEveryKeyCase(string key)
    {
        FillableProperties props = FillableProperties.Parse(new[] { key + " = fill" });
        Assert.Equal(FillableProperties.ObjectMethod.Fill, props.Method);
    }

    // #61 requires malformed rows to be skipped rather than thrown.
    [Fact]
    public void FillableSkipsMalformedRowAndStillBindsTheRest()
    {
        FillableProperties props = FillableProperties.Parse(new[]
        {
            "object_method = fill",
            "left",
            "top = 42.3"
        });

        Assert.Equal(FillableProperties.ObjectMethod.Fill, props.Method);
        Assert.Equal(42.3f, props.Top!.Value);
        Assert.Null(props.Right);
    }

    [Fact]
    public void LadderSkipsMalformedRowsAndStillBindsTheRest()
    {
        LadderProperties props = LadderProperties.Parse(new[]
        {
            "object_method",
            "y_boundary = outer",
            " = 12",
            "bottom = 20"
        });

        Assert.Equal(LadderProperties.BoundaryType.Outer, props.YBoundary);
        Assert.Equal(20f, props.Bottom!.Value);
        Assert.Null(props.Top);
    }

    // The wrappers delegate both stages, so they inherit the binder's no-throw guarantee. Before
    // that delegation they bound with a raw ToObject and threw JsonReaderException on unparsable
    // numbers, which is one of the defects ADR 0004 lists as fixed.
    [Theory]
    [InlineData("top = abc")]
    [InlineData("top = 10 = 20")]
    [InlineData("object_method = bogus")]
    [InlineData("left = 1.5.5")]
    public void FillableNeverThrowsOnAValueThatCannotBind(string row)
    {
        FillableProperties props = FillableProperties.Parse(new[] { row });

        Assert.Equal(FillableProperties.ObjectMethod.Single, props.Method);
        Assert.Null(props.Top);
        Assert.Null(props.Left);
    }

    [Theory]
    [InlineData("top = abc")]
    [InlineData("object_method = bogus")]
    [InlineData("bottom = 1e")]
    public void LadderNeverThrowsOnAValueThatCannotBind(string row)
    {
        LadderProperties props = LadderProperties.Parse(new[] { row });

        Assert.Equal(LadderProperties.ObjectMethod.Single, props.Method);
        Assert.Null(props.Top);
        Assert.Null(props.Bottom);
    }

    [Fact]
    public void FillableIgnoresAnUnknownNameInsteadOfFailing()
    {
        FillableProperties props = FillableProperties.Parse(new[]
        {
            "object_method = fill",
            "not_declared_here = 1",
            "left = -989"
        });

        Assert.Equal(FillableProperties.ObjectMethod.Fill, props.Method);
        Assert.Equal(-989f, props.Left!.Value);
    }

    [Fact]
    public void FillableUsesDefaultsForEmptyInput()
    {
        FillableProperties props = FillableProperties.Parse(new string[0]);

        Assert.Equal(FillableProperties.ObjectMethod.Single, props.Method);
        Assert.Equal(FillableProperties.BoundaryType.None, props.XBoundary);
        Assert.Equal(FillableProperties.BoundaryType.None, props.YBoundary);
        Assert.Equal(FillableProperties.XAdjustDirection.Left, props.XAdjust);
        Assert.Equal(FillableProperties.YAdjustDirection.Top, props.YAdjust);
        Assert.Null(props.Top);
        Assert.Null(props.Bottom);
        Assert.Null(props.Left);
        Assert.Null(props.Right);
    }

    [Fact]
    public void LadderUsesDefaultsForEmptyInput()
    {
        LadderProperties props = LadderProperties.Parse(new string[0]);

        Assert.Equal(LadderProperties.ObjectMethod.Single, props.Method);
        Assert.Equal(LadderProperties.BoundaryType.Inner, props.YBoundary);
        Assert.Equal(FillableProperties.YAdjustDirection.Top, props.YAdjust);
        Assert.Null(props.Top);
        Assert.Null(props.Bottom);
    }

    [Fact]
    public void FillableLastDuplicateWins()
    {
        FillableProperties props = FillableProperties.Parse(new[] { "top = 1", "top = 42.3" });
        Assert.Equal(42.3f, props.Top!.Value);
    }
}
