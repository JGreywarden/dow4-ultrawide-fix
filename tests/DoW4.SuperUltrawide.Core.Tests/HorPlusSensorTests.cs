using static DoW4.SuperUltrawide.Core.Tests.TestData;

namespace DoW4.SuperUltrawide.Core.Tests;

public class HorPlusSensorTests
{
    private const float MillimetreTolerance = 0.001f;
    private const float DegreeTolerance = 0.01f;
    private const double RadiansToDegrees = 180.0 / Math.PI;

    // óptica de la cámara del pintor de ejércitos, medida en el juego
    private const float FocalLength = 42f;
    private static readonly Size GameSensor = new(24.89f, 18.66f);

    [Theory]
    [InlineData(Aspect16By9, 14.001f)]
    [InlineData(Aspect21By9, 10.667f)]
    [InlineData(Aspect32By9, 7.000f)]
    public void SensorTakesTheReferenceAspectKeepingItsWidth(float reference, float expectedHeight)
    {
        var sensor = HorPlus.ReferenceSensor(GameSensor, reference);

        Assert.Equal(GameSensor.Width, sensor.Width);
        Assert.Equal(expectedHeight, sensor.Height, MillimetreTolerance);
    }

    [Fact]
    public void ReferenceNarrowerThanTheSensorMakesItTaller()
    {
        const float square = 1f;

        var sensor = HorPlus.ReferenceSensor(GameSensor, square);

        Assert.Equal(GameSensor.Width, sensor.Width);
        Assert.Equal(GameSensor.Width, sensor.Height);
    }

    [Theory]
    [InlineData(Aspect21By9)]
    [InlineData(Aspect32By9)]
    public void SensorHeightGivesTheVerticalFovTheCameraHadAtTheReference(float actual)
    {
        // encajando el ancho, a la pantalla solo llega la franja del sensor que tiene su aspecto
        var shrunkFov = VerticalFov(GameSensor.Width / actual);
        var fovAtReference = HorPlus.WidenFov(shrunkFov, Aspect21By9, actual);

        var sensor = HorPlus.ReferenceSensor(GameSensor, Aspect21By9);

        Assert.Equal(fovAtReference, VerticalFov(sensor.Height), DegreeTolerance);
    }

    [Theory]
    [InlineData(0f)]
    [InlineData(-Aspect21By9)]
    [InlineData(float.NaN)]
    [InlineData(float.PositiveInfinity)]
    public void InvalidReferenceReturnsTheSensorUntouched(float reference)
    {
        var sensor = HorPlus.ReferenceSensor(GameSensor, reference);

        Assert.Equal(GameSensor.Width, sensor.Width);
        Assert.Equal(GameSensor.Height, sensor.Height);
    }

    [Theory]
    [InlineData(0f, 0f)]
    [InlineData(24.89f, 0f)]
    [InlineData(-24.89f, 18.66f)]
    [InlineData(float.NaN, 18.66f)]
    [InlineData(24.89f, float.PositiveInfinity)]
    public void InvalidSensorIsReturnedUntouched(float width, float height)
    {
        var sensor = HorPlus.ReferenceSensor(new Size(width, height), Aspect21By9);

        Assert.Equal(width, sensor.Width);
        Assert.Equal(height, sensor.Height);
    }

    private static float VerticalFov(float sensorHeight)
    {
        return (float)(2.0 * Math.Atan(sensorHeight / (2.0 * FocalLength)) * RadiansToDegrees);
    }
}
