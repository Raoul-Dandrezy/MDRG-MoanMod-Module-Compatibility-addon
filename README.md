# MoanMod Module Sounds

An addon for [MoanMod](https://github.com/IkariDevGIT/MDRGMoanMod) that changes which sounds play depending on the personality module your bot has equipped.

Give the Yandere module one set of sounds, the Catgirl module another, and everything else keeps using MoanMod's default sounds. It switches automatically when you swap modules in-game.

MoanMod itself isn't modified. This is a separate .dll that sits next to it.

---

## Requirements

- **My Dystopian Robot Girlfriend** 0.97.x (tested on 0.97.12)
- **MelonLoader 0.7.3**
- **MoanMod** (tested with 1.4.2-pre; should also work with the upcoming 2.0)

Windows only, same as MoanMod.

---

## Installation

### 1. Install MelonLoader

Skip this if you already have MoanMod working.

1. Download the installer from [MelonLoader.Installer releases](https://github.com/LavaGang/MelonLoader.Installer/releases/).
2. Click **"Add game manually"** and select `My Dystopian Robot Girlfriend.exe`.
3. Pick version **0.7.3**. Don't enable nightly builds.
4. Click **Install**, then start the game once so it creates the `Mods` folder. Close it again.

### 2. Install MoanMod

Follow the instructions on the [MoanMod page](https://github.com/IkariDevGIT/MDRGMoanMod). When it's done you should have `Mods/MoanMod.dll` and a `Mods/MoanMod/` folder with the default sounds in it.

Make sure MoanMod works on its own before adding this addon.

### 3. Install this addon

1. Download the latest zip.
2. Put `MoanModModuleSounds.dll` in your `Mods` folder, next to `MoanMod.dll`.
3. Copy the `sounds_...` folders from the zip into `Mods/MoanMod/`.

It should look like this:

```
My Dystopian Robot Girlfriend/
└── Mods/
    ├── MoanMod.dll
    ├── MoanModModuleSounds.dll
    └── MoanMod/
        ├── while/              <= MoanMod's default sounds
        ├── breath/
        ├── cumming/
        ├── sounds_araara/      <= sounds for the Ara Ara module
        ├── sounds_catgirl/     <= sounds for the Catgirl module
        └── sounds_femcel/      <= sounds for the Femcel module 

```

Start the game. In the MelonLoader console you should see a line like
`Hooked into MoanMod v1.4.2-pre` followed by one line per sound folder it found.

---

## Adding your own sounds

Each module gets its own folder in `Mods/MoanMod/`, named `sounds_` + the module name:

| Module     | Folder            |
|------------|-------------------|
| Tsun-Tsun  | `sounds_tsuntsun` |
| Catgirl    | `sounds_catgirl`  |
| Driver     | `sounds_driver`   |
| Robot      | `sounds_robot`    |
| Yandere    | `sounds_yandere`  |
| Slut       | `sounds_slut`     |
| Femcel     | `sounds_femcel`   |
| Himedere   | `sounds_himedere` |
| Silly Cat  | `sounds_sillycat` |
| Ara Ara    | `sounds_araara`   |

Inside it, use the same layout as MoanMod:

```
sounds_yandere/
├── while/          moans during sex
├── breath/         breathing
└── cumming/
    ├── start/      when cumming starts
    ├── while/      while cumming
    └── end/        when it ends
```

A few things to know:

- **You don't need every folder.** Anything missing or empty falls back to MoanMod's default sounds, so a folder with only `while/` is fine.
- **File names don't matter.** Every `.wav` in the folder gets used.
- **Restart the game after adding sounds.** They're only loaded at startup.

### Audio format

Sounds must be **.wav, 16-bit (or 8-bit) PCM**. MoanMod can't play mp3, ogg, or 24/32-bit wav.

---

## Troubleshooting

**Press F8 in-game.** The MelonLoader console then shows which personality module is equipped, which folder name it's looking for, and whether that folder was found. That's usually all you need.

**The sounds don't change.**
- Check the folder name against the table above, or use F8.
- Make sure the module is actually *equipped* on her, not just in your inventory.
- Check that the files are 16-bit PCM wav.
  
**Modded (Lua) personality modules.**
These should work, using the module's item name as the folder name (F8 shows it), but I haven't tested them.

---

## Building from source

You'll need the **.NET SDK 6 or newer** and the game with MelonLoader installed.

1. Copy `Local.props.example` to `Local.props` and set `GameDir` to your game folder.
2. Run `dotnet build -c Release` in this folder, or open `MoanModModuleSounds.csproj` in Visual Studio 2022+ and build.
3. The .dll gets copied into the game's `Mods` folder automatically.

The only game-specific code is in `ModuleDetector.cs`. If a game update breaks module detection, that's the file to look at.

---

## Credits

- [IkariDev](https://github.com/IkariDevGIT) for MoanMod 
- Sheep / IncontinentCell for My Dystopian Robot Girlfriend

## License

MIT. See `LICENSE`.
