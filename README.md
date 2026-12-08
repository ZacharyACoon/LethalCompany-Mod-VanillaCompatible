# Vanilla Compatible

## Authors

* ZacharyACoon
* Anthropic Claude

## Description

This mod allows lobbies to remain labeled "unmodded" as long as all the loaded mods are marked as "vanilla compatible" and do not change gameplay.

Examples:
* [Recent Players](https://github.com/ZacharyACoon/LethalCompany-Mod-RecentPlayers) - Adds a recent players menu to recover friendly players when having to restart lobbies often. (doesn't change gameplay)

* Light Lock - Only allow the host to move the light switch, a common form of trolling.


## Marking a mod vanilla-compatible

In the mod's csproj (no reference to this mod needed):

```xml
<ItemGroup>
  <AssemblyMetadata Include="VanillaCompatible" Value="true" />
</ItemGroup>
```

or in code: `[assembly: System.Reflection.AssemblyMetadata("VanillaCompatible", "true")]`.

Then depend on it: `[BepInDependency("zacharyacoon.vanillacompatible")]` on the plugin class, and
`zacharyacoon-VanillaCompatible-x.y.z` in the Thunderstore manifest.

## Dependencies

Just needs docker or .net sdk 11 installed.

## Build Instructions

The mod version comes from git tags: a commit tagged `v1.2.3` builds as 1.2.3, later commits as 1.2.4-dev. It's used in the DLL file name. Pushing a `v1.2.3` tag to GitHub publishes a release with the DLL.
* **BepInEx** (default, preferred) 

  Run the build-bepinex .ps1 script, make sure the dll is copied into the correct Lethal Company game directory, usually like: `C:\Program Files (x86)\Steam\steamapps\common\Lethal Company\BepInEx\plugins\mod_zacharyacoon_vanilla-compatible_v{version}_{sha256}.dll`.
