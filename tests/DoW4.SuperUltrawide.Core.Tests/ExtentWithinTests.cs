using static DoW4.SuperUltrawide.Core.Tests.TestData;

namespace DoW4.SuperUltrawide.Core.Tests;

public class ExtentWithinTests
{
    private const float FractionTolerance = 0.0001f;

    // área centrada de 21:9 en una pantalla de 32:9
    private static readonly Extent Area = Framing.CenteredExtent(Dqhd, Aspect21By9);

    [Fact]
    public void StretchedPieceTakesTheWholeArea()
    {
        AssertExtent(Area, Extent.Full.Within(Area));
    }

    [Fact]
    public void PiecePinnedToTheLeftEdgeMovesToTheStartOfTheArea()
    {
        AssertExtent(new Extent(Area.Start, Area.Start), new Extent(0, 0).Within(Area));
    }

    [Fact]
    public void PiecePinnedToTheRightEdgeMovesToTheEndOfTheArea()
    {
        AssertExtent(new Extent(Area.End, Area.End), new Extent(1, 1).Within(Area));
    }

    [Fact]
    public void CenteredPieceStaysInTheMiddleOfACenteredArea()
    {
        AssertExtent(new Extent(0.5f, 0.5f), new Extent(0.5f, 0.5f).Within(Area));
    }

    [Fact]
    public void PartialPieceKeepsItsProportionsInsideTheArea()
    {
        // el área mide 21/32 del ancho: un cuarto de ella son 21/128
        const float quarterOfArea = 21f / 128f;

        var placed = new Extent(0.25f, 0.75f).Within(Area);

        AssertExtent(new Extent(Area.Start + quarterOfArea, Area.End - quarterOfArea), placed);
    }

    [Theory]
    [InlineData(0f, 0f)]
    [InlineData(0f, 1f)]
    [InlineData(0.25f, 0.75f)]
    public void FullAreaLeavesThePieceWhereItIs(float start, float end)
    {
        // en 16:9 y 21:9 el área de 21:9 es la pantalla entera
        AssertExtent(new Extent(start, end), new Extent(start, end).Within(Extent.Full));
    }

    [Theory]
    [InlineData(float.NaN, 1f)]
    [InlineData(0f, float.NaN)]
    [InlineData(float.NegativeInfinity, float.PositiveInfinity)]
    public void InvalidAreaReturnsThePieceUntouched(float start, float end)
    {
        var placed = Extent.Full.Within(new Extent(start, end));

        AssertExtent(Extent.Full, placed);
    }

    private static void AssertExtent(Extent expected, Extent actual)
    {
        Assert.Equal(expected.Start, actual.Start, FractionTolerance);
        Assert.Equal(expected.End, actual.End, FractionTolerance);
    }
}
