using SpriteRecolor.Core;

namespace SpriteRecolor.Core.Tests;

public class ModInfoTests
{
    [Fact]
    public void ModInfo_guid_is_spriterecolor()
    {
        Assert.Equal("spriterecolor", ModInfo.Guid);
    }

    [Fact]
    public void ModInfo_version_parses()
    {
        var version = System.Version.Parse(ModInfo.Version);
        Assert.Equal(new System.Version(0, 1, 0), version);
    }
}
