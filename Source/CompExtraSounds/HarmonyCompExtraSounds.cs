using HarmonyLib;
using RimWorld;
using Verse;

namespace CompExtraSounds;

[StaticConstructorOnStartup]
internal static class HarmonyCompExtraSounds
{
    static HarmonyCompExtraSounds()
    {
        var harmonyInstance = new Harmony("rimworld.jecrell.comps.sounds");
        harmonyInstance.Patch(AccessTools.Method(typeof(Verb_MeleeAttack), "SoundMiss"), null,
            new HarmonyMethod(typeof(HarmonyCompExtraSounds), nameof(SoundMissPrefix)));
        harmonyInstance.Patch(AccessTools.Method(typeof(Verb_MeleeAttack), "SoundHitPawn"), null,
            new HarmonyMethod(typeof(HarmonyCompExtraSounds), nameof(SoundHitPawnPrefix)));
        harmonyInstance.Patch(AccessTools.Method(typeof(Verb_MeleeAttack), "SoundHitBuilding"), null,
            new HarmonyMethod(typeof(HarmonyCompExtraSounds), nameof(SoundHitBuildingPrefix)));
    }

    public static void SoundHitPawnPrefix(ref SoundDef __result, Verb_MeleeAttack __instance)
    {
        var sound = __instance.EquipmentSource?.GetComp<CompExtraSounds>()?.Props.soundHitPawn;
        if (sound != null)
        {
            __result = sound;
        }
    }

    public static void SoundMissPrefix(ref SoundDef __result, Verb_MeleeAttack __instance)
    {
        var sound = __instance.EquipmentSource?.GetComp<CompExtraSounds>()?.Props.soundMiss;
        if (sound != null)
        {
            __result = sound;
        }
    }

    public static void SoundHitBuildingPrefix(ref SoundDef __result, Verb_MeleeAttack __instance)
    {
        var sound = __instance.EquipmentSource?.GetComp<CompExtraSounds>()?.Props.soundHitBuilding;
        if (sound != null)
        {
            __result = sound;
        }
    }
}