using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;

namespace QoLControlConsole
{
    // Ticks every frame so rebindable hotkeys work anywhere in the colony view.
    public class ConsoleTickerComponent : GameComponent
    {
        public ConsoleTickerComponent(Game game) { }

        public override void GameComponentTick()
        {
            Patches.HandleKeyBindings();
        }
    }

    // In-game mirror of the web "Konsol Kontrol" panel: grouped by category,
    // every toggle shows an explicit ON/OFF status and its effect.
    public class ControlPanelDialog : Window
    {
        private Vector2 scrollPos;
        private const float RowHeight = 34f;

        public override Vector2 InitialSize => new Vector2(560f, 640f);

        public ControlPanelDialog()
        {
            doCloseX = true;
            forcePause = false;
            absorbInputAroundWindow = true;
            closeOnAccept = false;
        }

        public override void DoWindowContents(Rect inRect)
        {
            var s = ControlConsoleMod.Settings;
            Text.Font = GameFont.Medium;
            Widgets.Label(inRect.TopPartPixels(36f), "QoLConsole_PanelTitle".Translate());
            Text.Font = GameFont.Small;

            var listRect = new Rect(0f, 40f, inRect.width, inRect.height - 40f);
            var viewRect = new Rect(0f, 0f, listRect.width - 16f, RowHeight * 12 + 8f);
            var listing = new Listing_Standard();
            Widgets.BeginScrollView(listRect, ref scrollPos, viewRect);
            listing.Begin(viewRect);

            listing.Gap(4f);
            Text.Font = GameFont.Tiny;
            GUI.color = new Color(0.89f, 0.69f, 0.29f); // accent #e2b04a
            listing.Label("QoLConsole_CategoryTime".Translate());
            GUI.color = Color.white;
            Text.Font = GameFont.Small;
            DoToggle(listing, "God Mode [G]", ref s.godMode, "QoLConsole_SettingGodModeTip".Translate());
            DoToggle(listing, "Instant Research [R]", ref s.instantResearch, "QoLConsole_SettingInstantResearchTip".Translate());
            DoToggle(listing, "Konstruksi Kilat [C]", ref s.fastConstruction, "QoLConsole_SettingFastConstructionTip".Translate());

            listing.Gap(10f);
            Text.Font = GameFont.Tiny;
            GUI.color = new Color(0.89f, 0.69f, 0.29f);
            listing.Label("QoLConsole_CategoryResources".Translate());
            GUI.color = Color.white;
            Text.Font = GameFont.Small;
            if (listing.ButtonText("Spawn +500 Baja [+500 Emas / +200 Komponen] [1]"))
            {
                ResourceActions.SpawnResourcePackage();
            }
            if (listing.ButtonText("Panggil Kapal Dagang [4]"))
            {
                ResourceActions.CallTradeShip();
            }

            listing.Gap(10f);
            Text.Font = GameFont.Tiny;
            GUI.color = new Color(0.89f, 0.69f, 0.29f);
            listing.Label("QoLConsole_CategoryHealth".Translate());
            GUI.color = Color.white;
            Text.Font = GameFont.Small;
            DoToggle(listing, "Anti Mental Break [M]", ref s.noMentalBreak, "QoLConsole_SettingNoMentalBreakTip".Translate());
            if (listing.ButtonText("Sembuhkan Semua [H]"))
            {
                ResourceActions.HealAll();
            }
            DoToggle(listing, "Perawatan Instan [P]", ref s.instantTend, "QoLConsole_SettingInstantTendTip".Translate());

            listing.Gap(10f);
            Text.Font = GameFont.Tiny;
            GUI.color = new Color(0.89f, 0.69f, 0.29f);
            listing.Label("QoLConsole_CategoryDebug".Translate());
            GUI.color = Color.white;
            Text.Font = GameFont.Small;
            if (listing.ButtonText("Singkap Peta [X]"))
            {
                ResourceActions.RevealMap();
            }
            if (listing.ButtonText("Usir Raider Saat Ini [K]"))
            {
                ResourceActions.BanishRaiders();
            }
            DoToggle(listing, "Bekukan Kebutuhan [N]", ref s.freezeNeeds, "QoLConsole_SettingFreezeNeedsTip".Translate());

            listing.End();
            Widgets.EndScrollView();
        }

        private static void DoToggle(Listing_Standard listing, string label, ref bool value, string tip)
        {
            bool before = value;
            listing.CheckboxLabeled(label, ref value, tip);
            if (value != before)
            {
                Messages.Message(label + " → " + (value ? "ON" : "OFF"),
                    MessageTypeDefOf.PositiveEvent, false);
            }
        }
    }
}
