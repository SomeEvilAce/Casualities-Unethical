using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using CasualtiesTogetherUtils;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Together;

internal static class RunCardInfo {
    const string FileName = "run_card.json";

    static string Mode(Dictionary<string, object> actual) {
        var normal = RunSettings.GetPreset("normal").presetValues;
        string name = "Custom";
        foreach (var preset in RunSettings.presets) {
            bool matches = normal.All(pair => pair.Key == "unchipped" ||
                actual.TryGetValue(pair.Key, out var value) &&
                Equals(value, preset.presetValues.TryGetValue(pair.Key, out var changed) ? changed : pair.Value));
            if (matches) {
                name = char.ToUpperInvariant(preset.presetName[0]) + preset.presetName.Substring(1);
                break;
            }
        }
        bool chip = actual.TryGetValue("unchipped", out var flag) && Equals(flag, true);
        return chip && name != "Unchipped" ? name + " + Unchipped" : name;
    }

    static JObject Read(string folder) {
        string path = Path.Combine(folder, FileName);
        return File.Exists(path) ? JObject.Parse(File.ReadAllText(path)) : new JObject();
    }

    internal static void Remember(IEnumerable<ScavPlayer> players) {
        if (!Net.IsServer || SavesystemPatch.PreserveSave || SavesystemPatch.InDebugMap) return;
        try {
            string folder = SavesystemPatch.SessionSaveFolder;
            var data = Read(folder);
            bool dirty = data["mode"] == null;
            if (dirty) data["mode"] = Mode(WorldMP.runSettings);
            var roster = data["players"] as JObject ?? new JObject();
            foreach (var player in players) {
                if (player == null || string.IsNullOrWhiteSpace(player.playerName)) continue;
                string id = player.GetPersistentId();
                if ((string)roster[id] == player.playerName) continue;
                roster[id] = player.playerName;
                dirty = true;
            }
            if (!dirty) return;
            data["players"] = roster;
            Directory.CreateDirectory(folder);
            string path = Path.Combine(folder, FileName);
            File.WriteAllText(path + ".tmp", data.ToString(Formatting.None));
            if (File.Exists(path)) File.Replace(path + ".tmp", path, null);
            else File.Move(path + ".tmp", path);
        } catch (Exception e) { log.warn("Run card: " + e.Message); }
    }

    internal static (string mode, string players) Describe(string folder) {
        var names = new Dictionary<string,string>();
        string mode = null;
        try {
            if (!Directory.Exists(folder)) return ("—", "—");
            var data = Read(folder);
            mode = (string)data["mode"];
            if (data["players"] is JObject roster)
                foreach (var pair in roster.Properties()) names[pair.Name] = (string)pair.Value;
            string save = Path.Combine(folder, "save.sv");
            foreach (string dir in Directory.GetDirectories(folder)) {
                string id = Path.GetFileName(dir);
                string file = Path.Combine(dir, "save.sv");
                if (!File.Exists(file)) continue;
                if (!File.Exists(save)) save = file;
                if (names.ContainsKey(id)) continue;
                if (id.StartsWith("STEAM_") && ulong.TryParse(id.Substring(6), out var steam))
                    names[id] = KSteam.Loaded ? KSteam.GetSteamUsername(steam) : steam.ToString();
                else if (id.StartsWith("NAME_")) {
                    string hex = id.Substring(5);
                    if (hex.Length % 2 == 0 && hex.All(Uri.IsHexDigit))
                        names[id] = Encoding.UTF8.GetString(Enumerable.Range(0,hex.Length/2).Select(i=>Convert.ToByte(hex.Substring(i*2,2),16)).ToArray());
                }
            }
            if (mode == null && File.Exists(save) && TransferArchive.ReadSave(save)["runSettings"] is JArray settings)
                mode = Mode(RunSettingsCodec.Decode(settings, WorldMP.GetNormalRunSettings(), null));
        } catch (Exception e) { log.warn("Read run card: " + e.Message); }
        return (mode ?? "—", names.Count == 0 ? "—" : string.Join(", ", names.Values.OrderBy(n=>n)));
    }
}
