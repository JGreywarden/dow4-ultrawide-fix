namespace DoW4.SuperUltrawide.Core.Tests;

public class GameBuildTests
{
    private const string ReferenceBuild = "7015.119086";

    [Theory]
    [InlineData("7015.119086.2026-12-04T13-33-01\n2026_11_delivery_day1")]
    [InlineData("7015.119086.2026-12-04T13-33-01\r\n2026_11_delivery_day1\r\n")]
    [InlineData("  7015.119086.2026-12-04T13-33-01  ")]
    [InlineData("7015.119086")]
    public void ParseReadsTheBuildFromTheFirstLine(string versionText)
    {
        Assert.Equal(ReferenceBuild, GameBuild.Parse(versionText));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("7015")]
    [InlineData("7015.")]
    [InlineData(".119086")]
    [InlineData("v7015.119086")]
    [InlineData("abc.def.ghi")]
    [InlineData("\n7015.119086")]
    public void ParseReturnsNullWhenTheTextHasNoBuild(string? versionText)
    {
        Assert.Null(GameBuild.Parse(versionText));
    }

    [Fact]
    public void ReferenceBuildIsTested()
    {
        Assert.True(GameBuild.IsTested(ReferenceBuild));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("6938.118397")]
    [InlineData("7015.119087")]
    public void OtherBuildsAreNotTested(string? build)
    {
        Assert.False(GameBuild.IsTested(build));
    }
}
