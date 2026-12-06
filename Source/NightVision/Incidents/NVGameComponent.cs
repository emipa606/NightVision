// Nightvision NVGameComponent.cs
// 
// 19 10 2018
// 
// 19 10 2018

using JetBrains.Annotations;
using Verse;

namespace NightVision;

[UsedImplicitly]
public class NVGameComponent : GameComponent
{
    [UsedImplicitly] public static NVGameComponent Instance;

    public static bool FlareRaidIsEnabled = true;

    private SolarRaid_StoryWorker SolarRaidStoryWorker;

    public NVGameComponent(Game game)
    {
        Instance = this;
    }

    // 15.08.21 - RW1.3 made Difficulty.difficulty obsolete
    // Evilness originally = difficulty * 2
    // Rather than spend too long rethinking the entire value, simulate previous results using Difficulty.threatscale
    // 
    public static float Evilness => 5;

    public override void GameComponentTick()
    {
        switch (FlareRaidIsEnabled)
        {
            case true when SolarRaidStoryWorker == null:
                SolarRaidStoryWorker = new SolarRaid_StoryWorker();
                break;
            case false when SolarRaidStoryWorker != null:
                SolarRaidStoryWorker = null;
                break;
        }

        SolarRaidStoryWorker?.TickCheckForFlareRaid();
    }


    public override void ExposeData()
    {
        base.ExposeData();
        switch (FlareRaidIsEnabled)
        {
            case true when Scribe.mode == LoadSaveMode.Saving:
                SolarRaidStoryWorker?.ExposeData();
                break;
            case true when Scribe.mode == LoadSaveMode.LoadingVars:
                SolarRaidStoryWorker = new SolarRaid_StoryWorker();
                SolarRaidStoryWorker.ExposeData();
                break;
        }
    }

    public override void FinalizeInit()
    {
        if (FlareRaidIsEnabled)
        {
            SolarRaidStoryWorker = new SolarRaid_StoryWorker();
        }

        base.FinalizeInit();
    }
}