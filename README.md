# FontReplacer

A plugin to solve [#853](https://github.com/bbepis/XUnity.AutoTranslator/issues/853). It uses System Font to create TextMeshPro Asset and replaces game font.

# Usage

1. Put the compiled fontreplacer.dll to `BepInEx\plugins`
2. Run the game

# Config

You can modify `BepInEx\config\fontreplacer.cfg`.

```toml
## Settings file was created by plugin Font Replacer v1.0.0
## Plugin GUID: chaoray.fontreplacer

[config]

## The name of any compatible font installed on your system.
# Setting type: String
# Default value: Microsoft YaHei
SystemFontName = Microsoft YaHei


```

To know what fonts are installed, go to `Settings -> Personalization -> Fonts`. The plugin will also output all available fonts to `BepInEx\LogOutput.log`.
