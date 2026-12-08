using System;
using System.Linq;
using StardewValley;
using StardewModdingAPI;

namespace StardewNotification
{
    public class HarvestNotification
    {
        private readonly ITranslationHelper Trans;

        public HarvestNotification(ITranslationHelper Helper)
        {
            Trans = Helper;
        }

        private const int MUSHROOM_CAVE = 2;
        private const int FRUIT_CAVE = 1;

        public void CheckHarvestsAroundFarm()
        {

            CheckSeasonalHarvests();
        }

        public void CheckHarvestsOnFarm()
        {
            CheckFarmCaveHarvests(Game1.getLocationFromName("FarmCave"));
            SingleLocationHarvestCheck(Game1.getLocationFromName("Farm"), StardewNotification.Config.NotifyFarmCrops, "FarmCrops");
            SingleLocationHarvestCheck(Game1.getLocationFromName("Greenhouse"), StardewNotification.Config.NotifyGreenhouseCrops, "greenhouse_crops");
            SingleLocationHarvestCheck(Game1.getLocationFromName("IslandWest"), StardewNotification.Config.NotifyIslandWest, "IslandWest");
            SingleLocationHarvestCheck(Game1.getLocationFromName("Custom_GrandpasShedGreenhouse"), StardewNotification.Config.NotifyGrandpaShedGreenhouse, "GrandpaShedGreenhouse");
        }

        public void CheckFarmCaveHarvests(GameLocation farmcave)
        {
            if (!StardewNotification.Config.NotifyFarmCave || farmcave is null) return;

            if (Game1.player.caveChoice.Value == MUSHROOM_CAVE)
            {
                var numReadyForHarvest = farmcave.Objects.Values.Where(c => c.readyForHarvest.Value).Count();

                if (numReadyForHarvest > 0)
                {
                    HUDMessage h = new(Trans.Get("CaveMushroom"), 2);
                    Game1.addHUDMessage(h);
                }
            }

            else if (Game1.player.caveChoice.Value == FRUIT_CAVE && farmcave.Objects.Any())
            {
                var objList = farmcave.Objects.Values.Where(c => c.Category == StardewValley.Object.FruitsCategory).ToArray();
                int iCount = objList.Count();

                if (iCount > 0)
                {
                    HUDMessage h = new(Trans.Get("CaveFruit"), 2);
                    Game1.addHUDMessage(h);
                }            
            }
        }

        public void CheckSeasonalHarvests()
        {
            if (!StardewNotification.Config.NotifySeasonalForage) return;

            string seasonal = null;
            var dayOfMonth = Game1.dayOfMonth;
            switch (Game1.season)
            {
                case Season.Spring:
                    if (dayOfMonth > 14 && dayOfMonth < 19) seasonal = Trans.Get("Salmonberry");
                    break;
                case Season.Summer:
                    if (dayOfMonth > 11 && dayOfMonth < 15) seasonal = Trans.Get("Seashells");
                    break;
                case Season.Fall:
                    if (dayOfMonth > 7 && dayOfMonth < 12) seasonal = Trans.Get("Blackberry");
                    break;
                default:
                    break;
            }
            if (!(seasonal is null))
            {
                Util.ShowMessage($"{seasonal}");
            }
        }

        public void SingleLocationHarvestCheck(GameLocation location, bool settingCheck, string messageKey)
        {
            if (!settingCheck || location is null) return;
            foreach (var pair in location.terrainFeatures.Pairs)
            {
                if (pair.Value is StardewValley.TerrainFeatures.HoeDirt hoeDirt && hoeDirt.readyForHarvest())
                {
                    Util.ShowMessage(Trans.Get(messageKey));
                    break;
                }
            }
        }
    }
}
