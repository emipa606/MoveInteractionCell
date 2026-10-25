using System.Collections.Generic;
using System.Linq;
using Verse;

namespace MoveInteractionCell;

public class GameComponent_InteractionCellTracker : GameComponent
{
    public Dictionary<Thing, IntVec3> CustomInteractionCells = new();
    private List<Thing> customInteractionCellsKeys;
    private List<IntVec3> customInteractionCellsValues;

    public GameComponent_InteractionCellTracker(Game game)
    {
    }

    public override void ExposeData()
    {
        base.ExposeData();
        if (Scribe.mode == LoadSaveMode.Saving || Scribe.mode == LoadSaveMode.PostLoadInit)
        {
            var keysToRemove = new List<Thing>();
            foreach (var key in CustomInteractionCells.Select(pair => pair.Key))
            {
                if (key == null || key.Destroyed)
                {
                    keysToRemove.Add(key);
                }
            }

            foreach (var key in keysToRemove)
            {
                CustomInteractionCells.Remove(key);
            }
        }

        Scribe_Collections.Look(ref CustomInteractionCells, "CustomInteractionCells", LookMode.Reference,
            LookMode.Value, ref customInteractionCellsKeys, ref customInteractionCellsValues);
    }
}