using System.Reflection;
using BepInEx;
using DLC;
using HarmonyLib;

namespace UnlockAllDLC
{
    /// <summary>
    /// Unlocks every Stationeers Steam DLC without owning it.
    ///
    /// 1. DLCManager.Initialize() (called from GameManager.Start()) fetches Steam
    ///    entitlements into the private _ownedDLC field. A postfix runs the game's
    ///    own private GrantFullOwnership() right after it, so every DLC flag is set.
    ///    This unlocks character customisation (KitItem local checks) and seeds
    ///    SharedDLCManager.HostFinishedLoad() with the full mask on world load.
    ///
    /// 2. SharedDLCManager.CheckSharedAccess(DLCType) gates console/creative spawn
    ///    and fabrication against the session-wide pool. A prefix makes it always
    ///    pass, which also covers dedicated servers and freshly created worlds.
    /// </summary>
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class UnlockAllDLCPlugin : BaseUnityPlugin
    {
        public const string PluginGuid = "enot.stationeers.unlockalldlc";
        public const string PluginName = "Unlock All DLC";
        public const string PluginVersion = "1.0.0";

        private void Awake()
        {
            var harmony = new Harmony(PluginGuid);
            harmony.PatchAll();
            Logger.LogInfo(PluginName + " v" + PluginVersion + ": DLC patches applied");
        }
    }

    [HarmonyPatch(typeof(DLCManager), nameof(DLCManager.Initialize))]
    internal static class GrantAllOwnershipPatch
    {
        [HarmonyPostfix]
        private static void Postfix()
        {
            // Preferred path: the game's own method (private since 0.2.6435).
            MethodInfo grant = AccessTools.Method(typeof(DLCManager), "GrantFullOwnership");
            if (grant != null)
            {
                grant.Invoke(null, null);
                return;
            }

            // Fallback if it ever gets renamed: set the backing field directly.
            FieldInfo owned = AccessTools.Field(typeof(DLCManager), "_ownedDLC");
            if (owned != null)
            {
                owned.SetValue(null, DLCManager.AllDLC);
            }
        }
    }

    [HarmonyPatch(typeof(SharedDLCManager), nameof(SharedDLCManager.CheckSharedAccess))]
    internal static class UnlockSharedAccessPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(DLCType dlcType, ref bool __result)
        {
            __result = true;
            return false;
        }
    }
}
