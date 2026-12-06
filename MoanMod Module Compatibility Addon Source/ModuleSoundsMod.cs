using System.Collections;
using System.Reflection;
using MelonLoader;
using MelonLoader.Utils;

[assembly: MelonInfo(typeof(MoanModModuleSounds.ModuleSoundsMod), "MoanMod Module Sounds", "0.1.0", "YourName")]
[assembly: MelonGame("IncontinentCell", "My Dystopian Robot Girlfriend")]
[assembly: MelonAdditionalDependencies("MoanMod")]

namespace MoanModModuleSounds;

/// summary:
/// Addon for MoanMod: plays a different sound set depending on the bots equipped personality module.
/// Original MoanMod made by Ikari she did the brunt work.
/// MoanMod keeps one list of clips per sound category inside its AudioPlayer. For every
/// Mods/MoanMod/sounds_module/ folder we create a second AudioPlayer (with MoanMods own loader)
/// and when the equipped module changes we put that player's clip lists into MoanMod's player.
/// Swapping whole lists (instead of playing other clips) keeps MoanMod's cooldowns, "has audio" checks
/// and the clip-length reads used for mouth/breath timing working unchanged.

public class ModuleSoundsMod : MelonMod
{
    private const BindingFlags Any = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    private const string FolderPrefix = "sounds_";
    private const float PollInterval = 1f;

    private ModuleDetector _detector;
    private object _livePlayer;                                  // MoanMod's AudioPlayer
    private List<SoundSlot> _slots;                              // the swappable clip lists
    private Dictionary<string, object> _defaults;                // MoanMod's original lists
    private readonly Dictionary<string, ModuleSoundSet> _sets = new(StringComparer.OrdinalIgnoreCase);

    private bool _initialized;
    private bool _disabled;
    private float _pollTimer;
    private string _activeModule;                                // normalized id currently applied ("" = defaults)

    /// One sound category of an AudioPlayer, e.g. "sexMoans" (1.4) or "Sex" (2.0).
    private sealed class SoundSlot
    {
        public string Name;
        public Func<object, object> Get;      // player => clip list/collection
        public Action<object, object> Set;    // (player, clip list/collection)
    }

    private sealed class ModuleSoundSet
    {
        public string FolderName;
        public Dictionary<string, object> Lists;   // slot name => that module's clips (only non-empty ones)
    }

    public override void OnInitializeMelon() => _detector = new ModuleDetector(LoggerInstance);

    public override void OnUpdate()
    {
        if (_disabled) return;
        if (!_initialized && !TryInitialize()) return;

        if (UnityEngine.Input.GetKeyDown(UnityEngine.KeyCode.F8))
            SafeRun(() => _detector.Dump(id => _sets.ContainsKey(id)));

        _pollTimer -= UnityEngine.Time.deltaTime;
        if (_pollTimer > 0f) return;
        _pollTimer = PollInterval;

        string raw = null;
        if (!SafeRun(() => raw = _detector.GetCurrentModuleId())) return;

        string id = raw == null ? "" : ModuleDetector.Normalize(raw);
        if (id != _activeModule) Apply(id, raw);
    }

    // Hooking into MoanMod
    // Line 98 fml

    private bool TryInitialize()
    {
        var moanMod = RegisteredMelons.FirstOrDefault(m => m.Info.Name == "Moan Mod");
        if (moanMod == null)
        {
            LoggerInstance.Error("MoanMod is not loaded - this addon does nothing without it.");
            _disabled = true;
            return false;
        }

        try
        {
            var field = moanMod.GetType().GetField("_audioPlayer", Any)    // 2.0.x
                     ?? moanMod.GetType().GetField("audioPlayer", Any)     // 1.4.x
                     ?? throw new MissingFieldException("MoanMod has no audio player field");
            _livePlayer = field.GetValue(moanMod);
            if (_livePlayer == null) return false;   // not created yet, retry next frame

            _slots = DescribeSlots(_livePlayer);
                        _defaults = new Dictionary<string, object>();
            foreach (var slot in _slots) _defaults[slot.Name] = slot.Get(_livePlayer);
            LoggerInstance.Msg($"Hooked into MoanMod v{moanMod.Info.Version} ({_slots.Count} sound categories: " +
                               string.Join(", ", _slots.Select(s => s.Name)) + ")");

            LoadModuleFolders();
            _initialized = true;
            return true;
        }
        catch (Exception ex)
        {
            LoggerInstance.Error("Could not hook into MoanMod (unsupported MoanMod version?): " + ex);
            _disabled = true;
            return false;
        }
    }

    /// Finds the clip lists inside an AudioPlayer for either MoanMod layout.
    private static List<SoundSlot> DescribeSlots(object player)
    {
        var type = player.GetType();
        var slots = new List<SoundSlot>();

        // 2.0.x: Dictionary<AudioType, ClipCollection> _audioCollections
        var dictField = type.GetField("_audioCollections", Any);
        if (dictField != null)
        {
            var sample = (IDictionary)dictField.GetValue(player);
            foreach (var key in sample.Keys.Cast<object>().ToList())
                slots.Add(new SoundSlot
                {
                    Name = key.ToString(),
                    Get = p => ((IDictionary)dictField.GetValue(p))[key],
                    Set = (p, v) => ((IDictionary)dictField.GetValue(p))[key] = v,
                });
            return slots;
        }

        // 1.4.x: one List<MoanClip> field per category
        foreach (var f in type.GetFields(Any))
        {
            if (!f.FieldType.IsGenericType || f.FieldType.GetGenericTypeDefinition() != typeof(List<>)) continue;
            slots.Add(new SoundSlot { Name = f.Name, Get = f.GetValue, Set = f.SetValue });
        }

        if (slots.Count == 0) throw new MissingFieldException("No clip lists found in MoanMod's AudioPlayer");
        return slots;
    }

    /// Number of clips in a 1.4 List or a 2.0 ClipCollection.
    private static int CountOf(object clips) => clips switch
    {
        null => 0,
        ICollection c => c.Count,
        _ => (int)(clips.GetType().GetProperty("Count", Any)?.GetValue(clips) ?? 0),
    };

    private object CreatePlayer()
    {
        var type = _livePlayer.GetType();
        var ctor = type.GetConstructors(Any).OrderBy(c => c.GetParameters().Length).First();
        if (ctor.GetParameters().Length == 0) return ctor.Invoke(null);   // 1.4.x

        // 2.0.x: AudioPlayer(IModConfig config) - reuse MoanMod's config so volume settings apply.
        var config = type.GetField("_config", Any)?.GetValue(_livePlayer);
        return ctor.Invoke(new[] { config });
    }

    private void LoadModuleFolders()
    {
        string root = Path.Combine(MelonEnvironment.ModsDirectory, "MoanMod");
        if (!Directory.Exists(root)) return;

        var load = _livePlayer.GetType().GetMethod("LoadAllAudioFiles", Any, null, new[] { typeof(string) }, null)
                   ?? throw new MissingMethodException("AudioPlayer.LoadAllAudioFiles(string)");

        foreach (string dir in Directory.GetDirectories(root, FolderPrefix + "*"))
        {
            string folderName = Path.GetFileName(dir);
            string id = ModuleDetector.Normalize(folderName.Substring(FolderPrefix.Length));
            if (id == "") continue;

            object player = CreatePlayer();
            try
            {
                // MoanMod's own WAV loader and layout: while/, breath/, cumming/start/while/end/
                load.Invoke(player, new object[] { dir });
            }
            catch (TargetInvocationException)
            {
                // MoanMod throws when cumming/while is empty. For a module folder that's fine
                // empty categories just fall back to the default sounds.
            }

            var lists = new Dictionary<string, object>();
            foreach (var slot in _slots)
            {
                object clips = slot.Get(player);
                if (CountOf(clips) > 0) lists[slot.Name] = clips;
            }

            _sets[id] = new ModuleSoundSet { FolderName = folderName, Lists = lists };
            LoggerInstance.Msg($"Sound set '{folderName}' -> module '{id}': " +
                               (lists.Count == 0 ? "no .wav files found!" :
                                   string.Join(", ", lists.Select(kv => $"{kv.Key}={CountOf(kv.Value)}"))));
        }

        if (_sets.Count == 0)
            LoggerInstance.Msg($"No '{FolderPrefix}<module>' folders in {root} yet - default sounds for every module.");
    }

    // switching

    private void Apply(string id, string raw)
    {
        _activeModule = id;
        _sets.TryGetValue(id, out var set);

        foreach (var slot in _slots)
        {
            object clips = set != null && set.Lists.TryGetValue(slot.Name, out var moduleClips)
                ? moduleClips
                : _defaults[slot.Name];
            slot.Set(_livePlayer, clips);
        }

        if (id == "")
            LoggerInstance.Msg("No personality module equipped - default sounds.");
        else if (set == null)
            LoggerInstance.Msg($"Module '{raw}' equipped, no folder 'MoanMod/{FolderPrefix}{id}' - default sounds.");
        else
            LoggerInstance.Msg($"Module '{raw}' equipped - sounds from '{set.FolderName}' " +
                               "(empty categories use the default sounds).");
    }

    
    /// Game-side reads can break after a game update (renamed fields). Log once, switch back to the
    /// default sounds and stop, instead of throwing every frame.
    
    private bool SafeRun(Action action)
    {
        try { action(); return true; }
        catch (Exception ex)
        {
            LoggerInstance.Error("Could not read the equipped personality module (game update?). " +
                                 "Using default sounds from now on. " + ex);
            Apply("", null);
            _disabled = true;
            return false;
        }
    }
}
