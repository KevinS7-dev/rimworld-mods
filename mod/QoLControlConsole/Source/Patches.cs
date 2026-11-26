using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace QoLControlConsole
{
    public static class Patches
    {
        private static KeyBindingDef kbOpenPanel;
        private static KeyBindingDef kbGodMode;
        private static KeyBindingDef kbInstantResearch;
        private static KeyBindingDef kbFastConstruction;
        private static KeyBindingDef kbNoMentalBreak;
        private static KeyBindingDef kbHealAll;
        private static KeyBindingDef kbSpawnResource;
        private static KeyBindingDef kbRevealMap;

        public static void Apply(Harmony harmony)
        {
            // God Mode: cancel all damage to player-faction pawns before it is applied.
            harmony.Patch(
                AccessTools.Method(typeof(Pawn_HealthTracker), "PreApplyDamage"),
                prefix: new HarmonyMethod(AccessTools.Method(typeof(Patches), nameof(CancelDamageToPlayerPawns))));

            // Instant Research: any research progress received completes the whole project.
            harmony.Patch(
                AccessTools.Method(typeof(ResearchManager), "AddProgress"),
                prefix: new HarmonyMethod(AccessTools.Method(typeof(Patches), nameof(CompleteResearchProgress))));

            // Fast Construction: player frames finish instantly.
            harmony.Patch(
                AccessTools.Method(typeof(Frame), "Tick"),
                prefix: new HarmonyMethod(AccessTools.Method(typeof(Patches), nameof(InstantlyFinishFrames))));

            // No Mental Break: block mental breaks for player colonists.
            harmony.Patch(
                AccessTools.Method(typeof(MentalStateStarter), nameof(MentalStateStarter.StartMentalState)),
                prefix: new HarmonyMethod(AccessTools.Method(typeof(Patches), nameof(BlockPlayerMentalBreaks))));

            // Instant Tend: the tend toil runs for a single tick at full quality.
            harmony.Patch(
                AccessTools.Method(typeof(Toils_Tend), nameof(Toils_Tend.TendDuration)),
                postfix: new HarmonyMethod(AccessTools.Method(typeof(Patches), nameof(FastTendDuration))));

            // Freeze Needs: stop need decay for player pawns.
            harmony.Patch(
                AccessTools.Method(typeof(Need), nameof(Need.NeedInterval)),
                prefix: new HarmonyMethod(AccessTools.Method(typeof(Patches), nameof(FreezeNeeds))));
        }

        public static void RegisterKeyBindings()
        {
            kbOpenPanel = DefDatabase<KeyBindingDef>.GetNamedSilentFail("QoLConsole_OpenPanel");
            kbGodMode = DefDatabase<KeyBindingDef>.GetNamedSilentFail("QoLConsole_ToggleGodMode");
            kbInstantResearch = DefDatabase<KeyBindingDef>.GetNamedSilentFail("QoLConsole_ToggleInstantResearch");
            kbFastConstruction = DefDatabase<KeyBindingDef>.GetNamedSilentFail("QoLConsole_ToggleFastConstruction");
            kbNoMentalBreak = DefDatabase<KeyBindingDef>.GetNamedSilentFail("QoLConsole_ToggleNoMentalBreak");
            kbHealAll = DefDatabase<KeyBindingDef>.GetNamedSilentFail("QoLConsole_HealAll");
            kbSpawnResource = DefDatabase<KeyBindingDef>.GetNamedSilentFail("QoLConsole_SpawnResource");
            kbRevealMap = DefDatabase<KeyBindingDef>.GetNamedSilentFail("QoLConsole_RevealMap");
        }

        private static bool settingsReady => ControlConsoleMod.Settings != null && Current.ProgramState == ProgramState.Playing;

        public static void HandleKeyBindings()
        {
            if (!settingsReady) return;
            var s = ControlConsoleMod.Settings;

            if (kbOpenPanel != null && kbOpenPanel.JustPressed)
            {
                Find.WindowStack.Add(new ControlPanelDialog());
            }
            if (kbGodMode != null && kbGodMode.JustPressed)
            {
                s.godMode = !s.godMode;
                Messages.Message("God Mode " + (s.godMode ? "ON" : "OFF"), MessageTypeDefOf.PositiveEvent, false);
            }
            if (kbInstantResearch != null && kbInstantResearch.JustPressed)
            {
                s.instantResearch = !s.instantResearch;
                Messages.Message("Instant Research " + (s.instantResearch ? "ON" : "OFF"), MessageTypeDefOf.PositiveEvent, false);
            }
            if (kbFastConstruction != null && kbFastConstruction.JustPressed)
            {
                s.fastConstruction = !s.fastConstruction;
                Messages.Message("Konstruksi Kilat " + (s.fastConstruction ? "ON" : "OFF"), MessageTypeDefOf.PositiveEvent, false);
            }
            if (kbNoMentalBreak != null && kbNoMentalBreak.JustPressed)
            {
                s.noMentalBreak = !s.noMentalBreak;
                Messages.Message("Anti Mental Break " + (s.noMentalBreak ? "ON" : "OFF"), MessageTypeDefOf.PositiveEvent, false);
            }
            if (kbHealAll != null && kbHealAll.JustPressed)
            {
                ResourceActions.HealAll();
            }
            if (kbSpawnResource != null && kbSpawnResource.JustPressed)
            {
                ResourceActions.SpawnResourcePackage();
            }
            if (kbRevealMap != null && kbRevealMap.JustPressed)
            {
                ResourceActions.RevealMap();
            }
        }

        // ---------- Harmony prefixes ----------

        public static bool CancelDamageToPlayerPawns(Pawn ___pawn, DamageInfo dinfo, ref bool absorbed)
        {
            if (!settingsReady || !ControlConsoleMod.Settings.godMode) return true;
            if (___pawn == null || ___pawn.Faction != Faction.OfPlayer) return true;
            absorbed = true;
            return false;
        }

        public static bool CompleteResearchProgress(ResearchProgress proj, ref float amount)
        {
            if (!settingsReady || !ControlConsoleMod.Settings.instantResearch) return true;
            amount = proj.TotalCost;
            return true;
        }

        public static bool InstantlyFinishFrames(Frame __instance)
        {
            if (!settingsReady || !ControlConsoleMod.Settings.fastConstruction) return true;
            if (__instance.Faction != Faction.OfPlayer) return true;
            if (__instance.WorkLeft > 0f)
            {
                __instance.WorkLeft = 0f;
            }
            return true;
        }

        public static bool BlockPlayerMentalBreaks(Pawn p)
        {
            if (!settingsReady || !ControlConsoleMod.Settings.noMentalBreak) return true;
            return p == null || p.Faction != Faction.OfPlayer;
        }

        public static void FastTendDuration(Toil __result)
        {
            if (!settingsReady || !ControlConsoleMod.Settings.instantTend || __result == null) return;
            __result.defaultDuration = 1;
            __result.defaultCompleteMode = ToilCompleteMode.Delay;
        }

        public static bool FreezeNeeds(Need __instance)
        {
            if (!settingsReady || !ControlConsoleMod.Settings.freezeNeeds) return true;
            var pawn = __instance.pawn;
            if (pawn == null || pawn.Faction != Faction.OfPlayer) return true;
            return false; // skip this interval's decay
        }
    }
}
