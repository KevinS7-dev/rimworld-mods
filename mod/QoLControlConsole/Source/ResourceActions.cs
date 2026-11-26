using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace QoLControlConsole
{
    public static class ResourceActions
    {
        public static void SpawnResourcePackage()
        {
            if (Current.ProgramState != ProgramState.Playing || Find.CurrentMap == null) return;

            Spawn(ThingDefOf.Steel, 500);
            Spawn(ThingDefOf.Gold, 500);
            Spawn(ThingDefOf.ComponentIndustrial, 200);

            Messages.Message(
                "QoLConsole_SpawnDone".Translate("Steel/Gold/Components", 500),
                MessageTypeDefOf.PositiveEvent, false);
        }

        public static void Spawn(ThingDef def, int count)
        {
            var map = Find.CurrentMap;
            IntVec3 cell = DropCellFinder.TradeDropSpot(map);
            while (count > 0)
            {
                int stack = System.Math.Min(count, def.stackLimit);
                count -= stack;
                Thing thing = ThingMaker.MakeThing(def);
                thing.stackCount = stack;
                GenPlace.TryPlaceThing(thing, cell, map, ThingPlaceMode.Near);
            }
        }

        public static void HealAll()
        {
            if (Current.ProgramState != ProgramState.Playing || Find.CurrentMap == null) return;

            int healed = 0;
            foreach (Pawn pawn in Find.CurrentMap.mapPawns.AllPawnsSpawned.Where(p => p.Faction == Faction.OfPlayer))
            {
                var injuries = pawn.health.hediffSet.hediffs
                    .Where(h => h is Hediff_Injury || h.def.chronic).ToList();
                foreach (Hediff hediff in injuries)
                {
                    pawn.health.RemoveHediff(hediff);
                    healed++;
                }
                pawn.health.RestorePart(pawn.health.hediffSet.GetBrain(), null, false);
            }

            Messages.Message("QoLConsole_HealAllDone".Translate(healed),
                MessageTypeDefOf.PositiveEvent, false);
        }

        public static void RevealMap()
        {
            if (Current.ProgramState != ProgramState.Playing || Find.CurrentMap == null) return;

            Find.CurrentMap.fogGrid.ClearAllFog();
            Messages.Message("QoLConsole_RevealDone".Translate(),
                MessageTypeDefOf.PositiveEvent, false);
        }

        public static void BanishRaiders()
        {
            if (Current.ProgramState != ProgramState.Playing || Find.CurrentMap == null) return;

            int banished = 0;
            foreach (Pawn raider in Find.CurrentMap.mapPawns.AllPawnsSpawned
                .Where(p => p.HostileTo(Faction.OfPlayer) && p.RaceProps.Humanlike).ToList())
            {
                raider.mindState.mentalStateHandler.TryStartMentalState(
                    MentalStateDefOf.Berserk, null, true, false, null, false);
                banished++;
            }

            Messages.Message("QoLConsole_BanishDone".Translate(banished),
                MessageTypeDefOf.NegativeEvent, false);
        }

        public static void CallTradeShip()
        {
            if (Current.ProgramState != ProgramState.Playing || Find.CurrentMap == null) return;

            IncidentDef traderDef = IncidentDefOf.OrbitalTraderArrival;
            IncidentParms parms = new IncidentParms
            {
                target = Find.CurrentMap,
                forced = true
            };
            traderDef.Worker.TryExecute(parms);
            Messages.Message("QoLConsole_TradeShipCalled".Translate(),
                MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
