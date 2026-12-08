using System;
using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Logging;
using HarmonyLib;

namespace VanillaCompatible
{
    /// <summary>
    /// Shows lobbies you host as vanilla when every loaded BepInEx plugin is vanilla-compatible (no gameplay impact).
    /// A plugin is vanilla-compatible when its assembly has [assembly: AssemblyMetadata("VanillaCompatible", "true")],
    /// e.g. from its csproj: &lt;AssemblyMetadata Include="VanillaCompatible" Value="true" /&gt;.
    /// </summary>
    [BepInPlugin(Guid, Name, ModVersion.Numeric)]
    public class Plugin : BaseUnityPlugin
    {
        public const string Guid = "zacharyacoon.vanillacompatible";
        public const string Name = "Vanilla Compatible";
        public const string MetadataKey = "VanillaCompatible";

        internal static ManualLogSource Log;

        private void Awake()
        {
            Log = Logger;
            // Patch each class separately so one renamed game method doesn't disable everything.
            var harmony = new Harmony(Guid);
            foreach (Type type in typeof(Plugin).Assembly.GetTypes())
            {
                if (type.GetCustomAttributes(typeof(HarmonyPatch), false).Length == 0) continue;
                try { harmony.CreateClassProcessor(type).Patch(); }
                catch (Exception e) { Log.LogError($"Failed to apply {type.Name}: {e.Message}"); }
            }
            Log.LogInfo($"Loaded {Name} v{ModVersion.Value}.");
        }

        public static bool IsVanillaCompatible(Assembly assembly) =>
            assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
                .Any(m => m.Key == MetadataKey && string.Equals(m.Value, "true", StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Once, at the first main menu (all plugins have loaded by then): decides whether the lobby's modded
    /// flag is cleared. Not checked in the plugin's own Start, since BepInEx's manager object can be
    /// destroyed before that runs.
    /// </summary>
    [HarmonyPatch(typeof(MenuManager), "Start")]
    internal static class MainMenuStartPatch
    {
        private static bool done;

        private static void Postfix()
        {
            if (done) return;
            done = true;
            try
            {
                var loaded = AppDomain.CurrentDomain.GetAssemblies().Where(a => !a.IsDynamic)
                    .GroupBy(a => SafeLocation(a), StringComparer.OrdinalIgnoreCase)
                    .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

                var incompatible = Chainloader.PluginInfos.Values
                    .Where(p => !(loaded.TryGetValue(p.Location ?? "", out var a) && Plugin.IsVanillaCompatible(a)))
                    .Select(p => $"{p.Metadata.Name} ({p.Metadata.GUID})")
                    .ToList();

                LobbyTag.Clear = incompatible.Count == 0;
                Plugin.Log.LogInfo(LobbyTag.Clear
                    ? "All plugins are vanilla-compatible; hosted lobbies will show as vanilla."
                    : $"Plugins not marked vanilla-compatible: {string.Join(", ", incompatible)}; leaving the lobby's modded flag alone.");
            }
            catch (Exception e)
            {
                Plugin.Log.LogError($"MainMenuStartPatch: {e}");
            }
        }

        private static string SafeLocation(Assembly a)
        {
            try { return a.Location ?? ""; } catch { return ""; }
        }
    }
}
