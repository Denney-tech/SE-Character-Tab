# SE Character Tab

A small Pulsar client plugin for Space Engineers 1. It adds one **Character** tab to the terminal, after the game's own
tabs, and other plugins put their pages on it. Each page gets a button at the top of the tab. With a single page there are
no buttons, and with none there is no tab.

By itself it does nothing: install it because a plugin you use asks for it.

**Status:** early development, not on the plugin list yet.

## Adding a page from your plugin

Copy [CharacterTabPages.cs](ClientPlugin/CharacterTabPages.cs) into your plugin and call `Add` once, from `Init`:

```csharp
CharacterTabPages.Add(
	id: "MyPlugin.Boots",
	title: "Boots",
	order: 50,
	build: page => page.Controls.Add(new MyGuiControlLabel(new Vector2(-0.44f, -0.31f), text: "My boots")),
	update: null,       // or a method to call once a frame while the page is shown
	shown: null);       // or a method that says whether the page has anything to show now
```

- You need no reference to this plugin, and it doesn't matter which of the two loads first. Without this plugin, your page
  isn't shown and nothing fails.
- `build` gets an empty page when the player first opens it, and again after the character changes (a respawn, for example).
- Positions count from the middle of the page: about -0.44 to 0.44 across and -0.32 to 0.33 down.
- An error in your page is written to the game's log and shown on that page only.

## Building

`dotnet build ClientPlugin/ClientPlugin.csproj -c Release` builds for both of Pulsar's Space Engineers 1 launchers (Legacy
on .NET Framework, Interim on .NET 10) and copies each build to that launcher's `Local` folder. Close the game first.
Folders that aren't found go in `Directory.Build.props.user`, which isn't committed.

## Licence

MIT, see [LICENSE](LICENSE). The build files are based on the
[CometWorks client plugin template](https://github.com/CometWorks/client-plugin-template), under its own notice in
[THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).

Unofficial: not made or endorsed by Keen Software House.
