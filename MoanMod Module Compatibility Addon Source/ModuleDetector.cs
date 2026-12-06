using System.Text;
using System.Text.RegularExpressions;
using MelonLoader;

namespace MoanModModuleSounds;


/// Finds out which personality module the bot has equipped.
///
/// In MDRG a personality module is an item equipped on the bot in the "PersonalityModule" slot:
///   GameScript.Instance.GameVariables.itemManager.botEquippedItems   
///   item.GetItemPrefab().IsPersonalityModule                          (true for personality modules)
///   item.GetVanillaItemEnum()                                         (e.g. ItemEnum.TsunTsunPersonalityModule)
/// Vanilla modules: TsunTsun, Catgirl, Driver, Robot, Yandere, Slut, Femcel, Himedere, SillyCat, AraAra. 
/// I have NO idea how to make this mod compatible with other mods. Maybe in a future version?
/// Lua-modded modules are not in ItemEnum, so for those we use the prefab's Name.
internal sealed class ModuleDetector
{
    private readonly MelonLogger.Instance _log;

    public ModuleDetector(MelonLogger.Instance log) => _log = log;

    /// Raw name of the equipped personality module (e.g. "TsunTsunPersonalityModule"), or null if none.
    public string GetCurrentModuleId()
    {
        var item = FindEquippedPersonalityModule();
        return item == null ? null : NameOf(item);
    }

    /// "TsunTsunPersonalityModule" => "tsuntsun", "sounds_Tsun_Tsun" => "tsuntsun".
    /// Both the module names and the folder names go through this, so matching is forgiving.
    
    public static string Normalize(string raw)
    {
        string s = raw.ToLowerInvariant().Replace("personality", "").Replace("module", "");
        return Regex.Replace(s, "[^a-z0-9]", "");
    }

    private static Il2Cpp.Item FindEquippedPersonalityModule()
    {
        var items = Il2Cpp.GameScript.Instance?.GameVariables?.itemManager?.botEquippedItems;
        if (items == null) return null; // no save loaded yet

        for (int i = 0; i < items.Count; i++)
        {
            var item = items[i];
            if (item?.GetItemPrefab()?.IsPersonalityModule == true) return item;
        }
        return null;
    }

    private static string NameOf(Il2Cpp.Item item)
    {
        // Vanilla module => enum name (stable, not affected by the game's language setting).
        if (item.GameId.IsVanilla)
            return item.GetVanillaItemEnum().ToString();

        // Modded (Lua) module => prefab name.
        string name = item.GetItemPrefab()?.Name;
        return string.IsNullOrWhiteSpace(name) ? item.GameId.Id.ToString() : name;
    }

    /// F8: print what the addon sees, so you know which folder name it wants.
    public void Dump(Func<string, bool> hasFolder)
    {
        var sb = new StringBuilder();
        sb.AppendLine("===== MoanMod Module Sounds =====");

        var items = Il2Cpp.GameScript.Instance?.GameVariables?.itemManager?.botEquippedItems;
        if (items == null) { sb.AppendLine("No save loaded."); _log.Msg(sb.ToString()); return; }

        string current = GetCurrentModuleId();
        if (current == null)
            sb.AppendLine("No personality module equipped -> default sounds.");
        else
        {
            string id = Normalize(current);
            sb.AppendLine($"Equipped personality module: {current}");
            sb.AppendLine($"Looks for folder: Mods/MoanMod/sounds_{id}/  ({(hasFolder(id) ? "found" : "NOT FOUND - using default sounds")})");
        }

        sb.AppendLine("All items equipped on the bot:");
        for (int i = 0; i < items.Count; i++)
        {
            var item = items[i];
            if (item == null) continue;
            var prefab = item.GetItemPrefab();
            sb.AppendLine($"  [{item.EquippedSlot}] {NameOf(item)}{(prefab?.IsPersonalityModule == true ? "   <- personality module" : "")}");
        }
        _log.Msg(sb.ToString());
    }
}
