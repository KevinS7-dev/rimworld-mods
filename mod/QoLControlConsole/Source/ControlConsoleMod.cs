using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace QoLControlConsole
{
    public class ControlConsoleMod : Mod
    {
        public static ControlConsoleSettings Settings;

        public ControlConsoleMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<ControlConsoleSettings>();

            var harmony = new Harmony("KoloniStudio.QoLControlConsole");
            Patches.Apply(harmony);

            LongEventHandler.ExecuteWhenFinished(Patches.RegisterKeyBindings);
        }

        public override string SettingsCategory() => "QoL Control Console";

        public override void DoSettingsWindowContents(Rect inRect)
        {
            var listing = new Listing_Standard();
            listing.Begin(inRect);

            Text.Font = GameFont.Medium;
            listing.Label("QoLConsole_SettingCategoryCheat".Translate());
            Text.Font = GameFont.Small;
            listing.Gap(4f);

            listing.CheckboxLabeled(
                "QoLConsole_SettingGodMode".Translate(),
                ref Settings.godMode,
                "QoLConsole_SettingGodModeTip".Translate());

            listing.CheckboxLabeled(
                "QoLConsole_SettingInstantResearch".Translate(),
                ref Settings.instantResearch,
                "QoLConsole_SettingInstantResearchTip".Translate());

            listing.CheckboxLabeled(
                "QoLConsole_SettingFastConstruction".Translate(),
                ref Settings.fastConstruction,
                "QoLConsole_SettingFastConstructionTip".Translate());

            listing.Gap(12f);
            Text.Font = GameFont.Medium;
            listing.Label("QoLConsole_SettingCategoryQol".Translate());
            Text.Font = GameFont.Small;
            listing.Gap(4f);

            listing.CheckboxLabeled(
                "QoLConsole_SettingNoMentalBreak".Translate(),
                ref Settings.noMentalBreak,
                "QoLConsole_SettingNoMentalBreakTip".Translate());

            listing.CheckboxLabeled(
                "QoLConsole_SettingInstantTend".Translate(),
                ref Settings.instantTend,
                "QoLConsole_SettingInstantTendTip".Translate());

            listing.CheckboxLabeled(
                "QoLConsole_SettingFreezeNeeds".Translate(),
                ref Settings.freezeNeeds,
                "QoLConsole_SettingFreezeNeedsTip".Translate());

            listing.Gap(12f);
            if (listing.ButtonText("QoLConsole_SettingOpenPanel".Translate()))
            {
                Find.WindowStack.Add(new ControlPanelDialog());
            }

            listing.End();
            base.DoSettingsWindowContents(inRect);
        }

        public override void WriteSettings()
        {
            base.WriteSettings();
        }
    }

    public class ControlConsoleSettings : ModSettings
    {
        public bool godMode;
        public bool instantResearch;
        public bool fastConstruction;
        public bool noMentalBreak;
        public bool instantTend;
        public bool freezeNeeds;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref godMode, "godMode");
            Scribe_Values.Look(ref instantResearch, "instantResearch");
            Scribe_Values.Look(ref fastConstruction, "fastConstruction");
            Scribe_Values.Look(ref noMentalBreak, "noMentalBreak");
            Scribe_Values.Look(ref instantTend, "instantTend");
            Scribe_Values.Look(ref freezeNeeds, "freezeNeeds");
        }
    }
}
