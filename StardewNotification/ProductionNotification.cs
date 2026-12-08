using System;
using System.Collections.Generic;
using StardewValley;
using StardewModdingAPI;
using StardewValley.Buildings;
using StardewValley.Objects;

namespace StardewNotification
{
    public class ProductionNotification
    {
        /// <summary>
        /// Production notification.
        /// Handles notifications for all production machines like
        /// Bee House, Cheese Press, Keg, etc. 
        /// </summary>
        public void CheckProductionAroundFarm(ITranslationHelper Trans)
        { 
            CheckFarmProductions(Trans, StardewNotification.Config.NotifyFarm);
            CheckBarnProductions(Trans, StardewNotification.Config.NotifyBarn);
            CheckShedProductions(Trans, StardewNotification.Config.NotifyShed);
            SingleLocationProductionCheck(Game1.getLocationFromName("Greenhouse"), StardewNotification.Config.NotifyGreenhouse);
            SingleLocationProductionCheck(Game1.getLocationFromName("Cellar"), StardewNotification.Config.NotifyCellar);
            SingleLocationProductionCheck(Game1.getLocationFromName("Backwoods"), StardewNotification.Config.NotifyBackwoods);
            SingleLocationProductionCheck(Game1.getLocationFromName("Mountain"), StardewNotification.Config.NotifyMountain);
            SingleLocationProductionCheck(Game1.getLocationFromName("Forest"), StardewNotification.Config.NotifyForest);
            SingleLocationProductionCheck(Game1.getLocationFromName("Custom_ForestWest"), StardewNotification.Config.NotifyCustom_ForestWest);
            SingleLocationProductionCheck(Game1.getLocationFromName("Desert"), StardewNotification.Config.NotifyDesert);
            SingleLocationProductionCheck(Game1.getLocationFromName("Tunnel"), StardewNotification.Config.NotifyTunnel);
            SingleLocationProductionCheck(Game1.getLocationFromName("Custom_GrandpasShed"), StardewNotification.Config.NotifyCustom_GrandpasShed);
            SingleLocationProductionCheck(Game1.getLocationFromName("Custom_GrandpasShedGreenhouse"), StardewNotification.Config.NotifyCustom_GrandpasShedGreenhouse);
        }

        public void CheckBarnProductions(ITranslationHelper Trans, bool checkConfig)
        {
            if (!checkConfig) return;
            //get barn(s)
            List<StardewValley.Object> autoGrabbers = new();
            Utility.ForEachLocation(location =>
            {
                if (location is AnimalHouse)
                {
                    foreach (StardewValley.Object obj in location.objects.Values)
                    {
                        if (obj.QualifiedItemId == "(BC)165" && ((obj.heldObject.Value as Chest)?.Items.CountItemStacks() ?? 0) > 0)
                            autoGrabbers.Add(obj);
                    }
                }

                return true;
            });

            foreach (var ag in autoGrabbers)
            {
                Game1.addHUDMessage(new HUDMessage(Trans.Get("autoGrabber")));
            }
        }

        public void CheckFarmProductions(ITranslationHelper Trans, bool checkConfig)
        {
            if (!checkConfig) return;
                CheckObjectsInLocation(Game1.getFarm());
                CheckFish(Trans, Game1.getFarm());
        }

        public void CheckFish(ITranslationHelper Trans, Farm f)
        {
            foreach (Building b in f.buildings)
            {
                if (b is FishPond fish && fish.output.Value != null)
                {
                    Util.ShowMessage(Trans.Get("FishPond"));
                }
            }
        }

        public void CheckShedProductions(ITranslationHelper Trans, bool checkConfig)
        {
            if (!checkConfig) return;
            Farm f = Game1.getFarm();

            if (f is null)
                Console.WriteLine("Farm is null. Somehow.");

            if (f.buildings is null)
                Console.WriteLine("Farm Buildings is null. Somehow.");

            foreach (var building in f.buildings)
            {
                if (building.indoors.Value is Shed)
                {
                    CheckObjectsInLocation(building.indoors.Value);
                }
            }
        }

        public void SingleLocationProductionCheck(GameLocation location, bool settingCheck)
        {
            if (!settingCheck || location is null) return;
            CheckObjectsInLocation(location);
        }

        private void CheckObjectsInLocation(GameLocation location)
        {
            var counter = new Dictionary<string, (StardewValley.Object Item, int Count)>();

            foreach (var pair in location.Objects.Pairs)
            {
                if (!pair.Value.readyForHarvest.Value) continue;

                StardewValley.Object item = pair.Value.heldObject.Value ?? pair.Value;
                string key = item.QualifiedItemId;

                if (counter.TryGetValue(key, out var entry))
                    counter[key] = (entry.Item, entry.Count + 1);
                else
                    counter[key] = (item, 1);
            }

            foreach (var pair in counter.Values)
                Game1.addHUDMessage(HUDMessage.ForItemGained(pair.Item, pair.Count));
        }
    }
}