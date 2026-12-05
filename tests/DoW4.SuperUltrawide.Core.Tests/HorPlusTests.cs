using static DoW4.SuperUltrawide.Core.Tests.TestData;

namespace DoW4.SuperUltrawide.Core.Tests;

public class HorPlusTests
{
    private const float DegreeTolerance = 0.01f;

    [Theory]
    [InlineData(90f, Aspect21By9, 105.392f)]
    [InlineData(90f, Aspect32By9, 126.870f)]
    [InlineData(60f, Aspect32By9, 98.213f)]
    public void FovDesignedFor16By9GrowsOnWiderScreens(float fov, float actual, float expected)
    {
        var widened = HorPlus.WidenFov(fov, Aspect16By9, actual);

        Assert.Equal(expected, widened, DegreeTolerance);
    }

    [Fact]
    public void VerticalFovShrunkByTheGameIsRestored()
    {
        // 60° verticales en 16:9 se quedan en 32,204° si el juego mantiene el fov horizontal en 32:9
        const float shrunkFov = 32.204f;

        var restored = HorPlus.WidenFov(shrunkFov, Aspect16By9, Aspect32By9);

        Assert.Equal(60f, restored, DegreeTolerance);
    }

    [Theory]
    [InlineData(Aspect16By9)]
    [InlineData(Aspect4By3)]
    public void ScreenNotWiderThanReferenceKeepsTheFov(float actual)
    {
        var fov = HorPlus.WidenFov(90f, Aspect16By9, actual);

        Assert.Equal(90f, fov);
    }

    [Theory]
    [InlineData(0f)]
    [InlineData(-10f)]
    [InlineData(180f)]
    [InlineData(200f)]
    [InlineData(float.NaN)]
    public void InvalidFovIsReturnedUntouched(float fov)
    {
        var result = HorPlus.WidenFov(fov, Aspect16By9, Aspect32By9);

        Assert.Equal(fov, result);
    }

    [Theory]
    [InlineData(0f, Aspect32By9)]
    [InlineData(-Aspect16By9, Aspect32By9)]
    [InlineData(-Aspect16By9, -Aspect32By9)]
    [InlineData(float.NaN, Aspect32By9)]
    [InlineData(Aspect16By9, 0f)]
    [InlineData(Aspect16By9, float.NaN)]
    [InlineData(Aspect16By9, float.PositiveInfinity)]
    [InlineData(float.PositiveInfinity, float.PositiveInfinity)]
    public void InvalidAspectKeepsTheFov(float reference, float actual)
    {
        var fov = HorPlus.WidenFov(90f, reference, actual);

        Assert.Equal(90f, fov);
    }
}
