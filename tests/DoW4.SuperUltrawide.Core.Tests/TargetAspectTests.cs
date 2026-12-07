using static DoW4.SuperUltrawide.Core.Tests.TestData;

namespace DoW4.SuperUltrawide.Core.Tests;

public class TargetAspectTests
{
    private const int Precision = 4;

    [Theory]
    [InlineData("21:9", Aspect21By9)]
    [InlineData("16:9", Aspect16By9)]
    [InlineData("32:9", Aspect32By9)]
    [InlineData("4:3", Aspect4By3)]
    [InlineData("3440:1440", 3440f / 1440f)]
    [InlineData(" 21 : 9 ", Aspect21By9)]
    [InlineData("2.5:1", 2.5f)]
    public void ParseReadsARatio(string text, float expected)
    {
        Assert.Equal(expected, TargetAspect.Parse(text), Precision);
    }

    [Theory]
    [InlineData("2.37", 2.37f)]
    [InlineData("2,37", 2.37f)]
    [InlineData(" 2 ", 2f)]
    public void ParseReadsANumber(string text, float expected)
    {
        Assert.Equal(expected, TargetAspect.Parse(text), Precision);
    }

    [Fact]
    public void DefaultIs21By9()
    {
        Assert.Equal(Aspect21By9, TargetAspect.Parse(TargetAspect.Default), Precision);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("ancho")]
    [InlineData("21:")]
    [InlineData(":9")]
    [InlineData("21:9:1")]
    [InlineData("21:0")]
    [InlineData("0:9")]
    [InlineData("0")]
    [InlineData("-21:9")]
    [InlineData("-21:-9")]
    [InlineData("-2.37")]
    [InlineData("NaN")]
    [InlineData("Infinity")]
    [InlineData("21x9")]
    public void ParseReturnsInvalidWhenTheTextIsNotAnAspect(string? text)
    {
        Assert.Equal(TargetAspect.Invalid, TargetAspect.Parse(text));
    }

    [Fact]
    public void InvalidAspectLeavesTheScreenWhole()
    {
        var frame = Framing.Centered(Dqhd, TargetAspect.Parse("ancho"));

        AssertFrame(Frame.Covering(Dqhd), frame);
    }

    [Theory]
    [InlineData(Aspect21By9, true)]
    [InlineData(TargetAspect.Invalid, false)]
    [InlineData(-1f, false)]
    [InlineData(float.NaN, false)]
    [InlineData(float.PositiveInfinity, false)]
    public void IsValidAcceptsOnlyPositiveFiniteAspects(float aspect, bool expected)
    {
        Assert.Equal(expected, TargetAspect.IsValid(aspect));
    }
}
