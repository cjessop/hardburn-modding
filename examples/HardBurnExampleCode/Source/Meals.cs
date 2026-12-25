using System.Collections.Generic;
using System.Linq;
using HardBurn;
using RimWorld;
using Verse;

namespace HardBurnExampleCode
{
    /// <summary>A need: so many survival meals aboard.</summary>
    public class StoryNeed_Meals : HB_StoryNeed
    {
        public int count = 10;

        // Null if it's met. Otherwise the reason, which the player reads on the greyed-out choice.
        public override string WhyNot(HB_StoryRun run, Map map)
            => Aboard(map) >= count ? null : "HBXC_TooFewMeals".Translate(count).ToString();

        public override IEnumerable<string> ConfigErrors(HB_StoryDef def)
        {
            if (count <= 0) yield return "<count> has to be more than 0";
        }

        public static int Aboard(Map map) => map.listerThings.ThingsOfDef(ThingDefOf.MealSurvivalPack).Sum(t => t.stackCount);
    }

    /// <summary>An effect: takes them.</summary>
    public class StoryDo_TakeMeals : HB_StoryDo
    {
        public int count = 10;

        public override void Do(HB_StoryRun run, Map map)
        {
            int left = count;
            foreach (var t in map.listerThings.ThingsOfDef(ThingDefOf.MealSurvivalPack).ToList())
            {
                if (left <= 0) return;
                int take = UnityEngine.Mathf.Min(left, t.stackCount);
                t.SplitOff(take).Destroy();
                left -= take;
            }
        }
    }

    [DefOf]
    public static class EventDefOf
    {
        public static HB_StoryEventDef HBXC_On_NewQuadrum;

        static EventDefOf() => DefOfHelper.EnsureInitializedInCtor(typeof(EventDefOf));
    }

    /// <summary>An event of our own: a new quadrum has begun.</summary>
    public class GameComponent_Quadrums : GameComponent
    {
        private int last = -1;

        public GameComponent_Quadrums(Game game) { }

        public override void GameComponentTick()
        {
            if (Find.TickManager.TicksGame % 2500 != 0) return;
            int now = Find.TickManager.TicksGame / GenDate.TicksPerQuadrum;
            if (now == last) return;
            last = now;
            Stories.Happened(EventDefOf.HBXC_On_NewQuadrum);
        }

        public override void ExposeData() => Scribe_Values.Look(ref last, "last", -1);
    }
}
