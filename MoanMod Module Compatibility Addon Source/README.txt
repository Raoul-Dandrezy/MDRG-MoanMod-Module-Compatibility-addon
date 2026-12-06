# MoanMod Module Sounds (addon)

Addon for MoanMod(https://github.com/IkariDevGIT/MDRGMoanMod) that plays a different sound set
depending on which personality module the bot has equipped. It is a separate MelonLoader mod. MoanMod itself is not modified.

## Sound folders


Mods/
├── MoanMod.dll
├── MoanModModuleSounds.dll           <= this addon
└── MoanMod/
    ├── while/  breath/  cumming/...   <= default sounds (no module, or no folder for it)
    ├── sounds_tsuntsun/
    │   ├── while/
    │   ├── breath/
    │   └── cumming/
    │       ├── start/
    │       ├── while/
    │       └── end/
    └── sounds_yandere/
        └── ... same layout ...


Folder names for the game's built-in personality modules:

| Module            | Folder              |
|-------------------|---------------------|
| Tsun-Tsun         | `sounds_tsuntsun`   |
| Catgirl           | `sounds_catgirl`    |
| Driver            | `sounds_driver`     |
| Robot             | `sounds_robot`      |
| Yandere           | `sounds_yandere`    |
| Slut              | `sounds_slut`       |
| Femcel            | `sounds_femcel`     |
| Himedere          | `sounds_himedere`   |
| Silly Cat         | `sounds_sillycat`   |
| Ara Ara           | `sounds_araara`     |

Matching ignores case, `_`, spaces and the words "personality"/"module": `sounds_Tsun_Tsun` works too.
 Lua-modded personality modules use their item prefab name. Press **F8** in-game to see the exact folder
  name the addon is looking for.
Same audio rules as MoanMod: `.wav`, 8- or 16-bit PCM, **file names don't matter**.
A module folder can be partial: any empty category uses the default sounds. So `sounds_yandere/`
  can contain only `while/` if that's all you want to change.
Folders are read once at game start (like MoanMod). Restart the game after adding sounds.

IDK if it works with the fancy kind of modded modules cannot be bothered to test ¯\_(ツ)_/¯ (delete this for the fancy formal GitHub release lol)
