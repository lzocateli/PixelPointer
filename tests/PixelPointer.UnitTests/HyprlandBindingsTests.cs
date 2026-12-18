using PixelPointer.App.Linux;

namespace PixelPointer.UnitTests;

public sealed class HyprlandBindingsTests
{
    private const string AppId = "io.github.lzocateli.PixelPointer";

    [Theory]
    [InlineData("Hyprland", "sig", null, true)]
    [InlineData("hyprland", "sig", "", true)]
    [InlineData("Hyprland:wlroots", "sig", "1", true)]
    [InlineData("Hyprland", "sig", "0", false)]
    [InlineData("Hyprland", "sig", "off", false)]
    [InlineData("Hyprland", null, null, false)]
    [InlineData("Hyprland", "", null, false)]
    [InlineData("GNOME", "sig", null, false)]
    [InlineData("KDE", "sig", null, false)]
    [InlineData(null, "sig", null, false)]
    public void ShouldApply_OnlyInHyprlandSessionsWithoutOptOut(string? desktop, string? signature, string? optOut, bool expected) =>
        Assert.Equal(expected, HyprlandBindings.ShouldApply(desktop, signature, optOut));

    [Fact]
    public void ResolveSocketDirectory_PrefersRuntimeDirectory()
    {
        var found = HyprlandBindings.ResolveSocketDirectory("/run/user/1000", "abc", _ => true);

        Assert.Equal(Path.Combine("/run/user/1000", "hypr", "abc"), found);
    }

    [Fact]
    public void ResolveSocketDirectory_FallsBackToTmpAndReportsMissing()
    {
        // Path.Combine usa o separador da plataforma; o teste também roda no Windows.
        var tmp = Path.Combine("/tmp", "hypr");
        Assert.Equal(Path.Combine(tmp, "abc"),
            HyprlandBindings.ResolveSocketDirectory("/run/user/1000", "abc", path => path.StartsWith(tmp, StringComparison.Ordinal)));
        Assert.Null(HyprlandBindings.ResolveSocketDirectory(null, "abc", _ => false));
    }

    [Fact]
    public void LuaBindCommand_UsesGlobalDispatcherAndOurDescription()
    {
        var command = HyprlandBindings.LuaBindCommand(AppId, new HyprlandBindings.Shortcut("zoom", "Zoom", '1'));

        Assert.Equal(
            "eval hl.bind(\"CTRL + 1\", hl.dsp.global(\"io.github.lzocateli.PixelPointer:zoom\"), { description = \"PixelPointer: Zoom\" })",
            command);
    }

    [Fact]
    public void LuaString_EscapesQuotesAndBackslashes() =>
        Assert.Equal("\"a\\\"b\\\\c\\n\"", HyprlandBindings.LuaString("a\"b\\c\n"));

    [Fact]
    public void LegacyBindCommand_UsesBinddWithoutBreakingFields()
    {
        var command = HyprlandBindings.LegacyBindCommand(AppId, new HyprlandBindings.Shortcut("draw", "Desenhar, já", '2'));

        Assert.Equal("keyword bindd CTRL,2,PixelPointer: Desenhar  já,global,io.github.lzocateli.PixelPointer:draw", command);
    }

    [Fact]
    public void UnbindCommand_MatchesConfigMode()
    {
        Assert.Equal("eval hl.unbind(\"CTRL + 3\")", HyprlandBindings.UnbindCommand(HyprlandBindings.ConfigMode.Lua, '3'));
        Assert.Equal("keyword unbind CTRL,3", HyprlandBindings.UnbindCommand(HyprlandBindings.ConfigMode.Legacy, '3'));
    }

    [Fact]
    public void FindCtrlBind_SeparatesUserBindsFromOursAndIgnoresOtherModifiersAndSubmaps()
    {
        const string json = """
            [
              { "modmask": 4, "submap": "", "key": "1", "description": "Firefox tab" },
              { "modmask": 4, "submap": "", "key": "2", "description": "PixelPointer: Desenhar" },
              { "modmask": 68, "submap": "", "key": "3", "description": "Painel da barra 3" },
              { "modmask": 4, "submap": "resize", "key": "4", "description": "" },
              { "modmask": 0, "submap": "", "key": "XF86AudioRaiseVolume" }
            ]
            """;
        var binds = HyprlandBindings.ParseBinds(json);

        Assert.False(HyprlandBindings.IsOurs(HyprlandBindings.FindCtrlBind(binds, '1')!));
        Assert.True(HyprlandBindings.IsOurs(HyprlandBindings.FindCtrlBind(binds, '2')!));
        Assert.Null(HyprlandBindings.FindCtrlBind(binds, '3'));
        Assert.Null(HyprlandBindings.FindCtrlBind(binds, '4'));
        Assert.Null(HyprlandBindings.FindCtrlBind(binds, '5'));
    }

    [Fact]
    public void ParseBinds_RejectsNonArrayReplies() =>
        Assert.Throws<InvalidOperationException>(() => HyprlandBindings.ParseBinds("{\"error\": true}"));

    [Theory]
    [InlineData("ok", true)]
    [InlineData("ok\n", true)]
    [InlineData("error: [string]:1: boom", false)]
    [InlineData("keyword can't work with non-legacy parsers. Use eval.", false)]
    public void IsOk_RecognizesHyprlandSuccessReply(string reply, bool expected) =>
        Assert.Equal(expected, HyprlandBindings.IsOk(reply));
}
