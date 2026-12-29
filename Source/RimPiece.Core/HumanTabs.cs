using System;
using System.Collections.Generic;
using Verse;

namespace RimPiece.Core
{
    /// <summary>Lets any module add its own tab to the human inspect pane.</summary>
    public static class HumanTabs
    {
        public static void Add<T>() where T : InspectTabBase
        {
            var humanDef = DefDatabase<ThingDef>.GetNamed("Human");

            if (humanDef == null)
            {
                Log.Error("[Rim Piece] Critical Error: Could not find 'Human' definition!");
                return;
            }

            humanDef.inspectorTabs ??= new List<Type>();
            humanDef.inspectorTabs.Add(typeof(T));

            humanDef.inspectorTabsResolved ??= new List<InspectTabBase>();
            humanDef.inspectorTabsResolved.Add((InspectTabBase)Activator.CreateInstance(typeof(T)));

            Log.Message($"[Rim Piece] Tab {typeof(T).Name} successfully injected into Human Def.");
        }
    }
}
