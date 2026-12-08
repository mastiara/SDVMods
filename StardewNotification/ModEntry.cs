using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using TwilightShards.Stardew.Common;

namespace StardewNotification
{
    /// <summary>
    /// The mod entry point
    /// </summary>
    public class StardewNotification : Mod
    {
        private HarvestNotification harvestableNotification;
        private GeneralNotification generalNotification;
        internal static bool FallOnDay28Loaded = false;
        internal static bool StartInGingerIslandLoaded = false;

        private bool IsFestivalDay = false;
        private int FestivalDayReminder = 0;

        private ProductionNotification productionNotification;
        public static SNConfiguration Config { get; set; }

        /// <summary>The mod entry point, called after the mod is first loaded.</summary>
        /// <param name="helper">Provides simplified APIs for writing mods.</param>
        public override void Entry(IModHelper helper)
        {
            Config = helper.ReadConfig<SNConfiguration>();
            harvestableNotification = new HarvestNotification(Helper.Translation);
            generalNotification = new GeneralNotification();
            productionNotification = new ProductionNotification();

            helper.Events.GameLoop.GameLaunched += OnGameLaunched;
            helper.Events.GameLoop.DayStarted += OnDayStarted;
            helper.Events.Player.Warped += OnWarped;
            helper.Events.GameLoop.TimeChanged += OnTimeChanged;
            helper.Events.Input.ButtonsChanged += OnButtonsChanged;
        }

        private void OnGameLaunched(object sender, GameLaunchedEventArgs e)
        {
            if (Helper.ModRegistry.IsLoaded("Omegasis.Fall28SnowDay"))
                FallOnDay28Loaded = true;

            if (Helper.ModRegistry.IsLoaded("mistyspring.GingerIslandStart"))
                StartInGingerIslandLoaded = true;

            var api = Helper.ModRegistry.GetApi<Integrations.IGenericModConfigMenuApi>("spacechase0.GenericModConfigMenu");
            if (api != null)
            {
                Monitor.Log("Accessed mod-provided API for Generic Mod Config Menu.", LogLevel.Trace);
                api.Register(ModManifest, () => Config = new SNConfiguration(), () => Helper.WriteConfig(Config));
               
                api.AddNumberOption(ModManifest, () => (float) Config.NotificationDuration, (float val) => Config.NotificationDuration = val,()=> Helper.Translation.Get("gmcmNotDurTitle"),() => Helper.Translation.Get("gmcmNotDurDesc"),0f, 14000f);
                api.AddKeybindList(ModManifest, () => Config.RepeatNotificationKey, val => Config.RepeatNotificationKey = val, () => Helper.Translation.Get("gmcmRepeatNotifKeyTitle"), () => Helper.Translation.Get("gmcmRepeatNotifKeyDesc"));
                api.AddBoolOption(ModManifest, () => Config.NotifyBirthdays, (bool val) => Config.NotifyBirthdays = val, () => Helper.Translation.Get("gmcmNotifOnBirthTitle"), () => Helper.Translation.Get("gmcmNotifOnBirthDesc"));
                api.AddBoolOption(ModManifest, () => Config.NotifyBirthdayReminder, (bool val) => Config.NotifyBirthdayReminder = val, () => Helper.Translation.Get("gmcmNotifOnBirthRemindTitle"), () => Helper.Translation.Get("gmcmNotifOnBirthRemindDesc"));
                api.AddNumberOption(ModManifest, () => Config.BirthdayReminderTime, (int val) => Config.BirthdayReminderTime = val, () => Helper.Translation.Get("gmcmNotifOnBirthRemindTimeTitle"), () => Helper.Translation.Get("gmcmNotifOnBirthRemindTimeDesc"), 900, 1900,10);                
                api.AddBoolOption(ModManifest, () => Config.NotifyFestivals, (bool val) => Config.NotifyFestivals = val, () => Helper.Translation.Get("gmcmNotifOnFestivalTitle"), () => Helper.Translation.Get("gmcmNotifOnFestivalDesc"));
                api.AddBoolOption(ModManifest, () => Config.NotifyFestivalReminders, (bool val) => Config.NotifyFestivalReminders = val, () => Helper.Translation.Get("gmcmNotifOnFestReminTitle"), () => Helper.Translation.Get("gmcmNotifOnFestReminDesc"));
                api.AddBoolOption(ModManifest, () => Config.HideUnknownNPCBirthday, (bool val) => Config.HideUnknownNPCBirthday = val, () => Helper.Translation.Get("gmcmNotifOnHUNBTitle"), () => Helper.Translation.Get("gmcmNotifOnHUNBDesc"));
                api.AddBoolOption(ModManifest, () => Config.NotifyTravelingMerchant, (bool val) => Config.NotifyTravelingMerchant = val, () => Helper.Translation.Get("gmcmNotifOnMerchantTitle"), () => Helper.Translation.Get("gmcmNotifOnMerchantDesc"));
                api.AddBoolOption(ModManifest, () => Config.NotifyToolUpgrade, (bool val) => Config.NotifyToolUpgrade = val, () => Helper.Translation.Get("gmcmNotifOnToolTitle"), () => Helper.Translation.Get("gmcmNotifOnToolDesc"));
                api.AddBoolOption(ModManifest, () => Config.NotifyMaxLuck, (bool val) => Config.NotifyMaxLuck = val, () => Helper.Translation.Get("gmcmNotifOnGLuckTitle"), () => Helper.Translation.Get("gmcmNotifOnGLuckDesc"));
                api.AddBoolOption(ModManifest, () => Config.NotifyMinLuck, (bool val) => Config.NotifyMinLuck = val, () => Helper.Translation.Get("gmcmNotifOnBLuckTitle"), () => Helper.Translation.Get("gmcmNotifOnBLuckDesc"));

                api.AddBoolOption(ModManifest, () => Config.NotifyHay, (bool val) => Config.NotifyHay = val, () => Helper.Translation.Get("gmcmNotifShowHayCountTitle"), () => Helper.Translation.Get("gmcmNotifShowHayCountDesc"));
                api.AddBoolOption(ModManifest, () => Config.ShowEmptyhay, (bool val) => Config.ShowEmptyhay = val, () => Helper.Translation.Get("gmcmNotifEmptyHayTitle"), () => Helper.Translation.Get("gmcmNotifEmptyHayDesc"));
                api.AddBoolOption(ModManifest, () => Config.IncludeGingerIsland, (bool val) => Config.IncludeGingerIsland = val, () => Helper.Translation.Get("gmcmNotifGingerWeatherTitle"), () => Helper.Translation.Get("gmcmNotifGingerWeatherDesc"));

                api.AddBoolOption(ModManifest, () => Config.ShowWeatherNextDay, (bool val) => Config.ShowWeatherNextDay = val, () => Helper.Translation.Get("gmcmNotifWeatNDTitle"), () => Helper.Translation.Get("gmcmNotifWeatNDDesc"));
                api.AddNumberOption(ModManifest, () => Config.WeatherNextDayTime, (int val) => Config.WeatherNextDayTime = val, () => Helper.Translation.Get("gmcmRemindTimeForNWDTitle"), () => Helper.Translation.Get("gmcmRemindTimeForNWDDesc"), 900, 2600, 10);

                api.AddBoolOption(ModManifest, () => Config.NotifyTVChannels, (bool val) => Config.NotifyTVChannels = val, () => Helper.Translation.Get("gmcmNotifTVChanTitle"), () => Helper.Translation.Get("gmcmNotifTVChanDesc"));
                api.AddBoolOption(ModManifest, () => Config.NotifyBookseller, (bool val) => Config.NotifyBookseller = val, () => Helper.Translation.Get("gmcmNotifyBooksellerTitle"), () => Helper.Translation.Get("gmcmNotifyBooksellerDesc"));
                api.AddBoolOption(ModManifest, () => Config.ShowSpringOnionCount, (bool val) => Config.ShowSpringOnionCount = val, () => Helper.Translation.Get("gmcmNotifSpringOnionTitle"), () => Helper.Translation.Get("gmcmNotifSpringOnionDesc"));

                api.AddBoolOption(ModManifest, () => Config.NotifyFarmCave, (bool val) => Config.NotifyFarmCave = val, () => Helper.Translation.Get("gmcmNotifFarmCaveTitle"), () => Helper.Translation.Get("gmcmNotifFarmCaveDesc"));
                api.AddBoolOption(ModManifest, () => Config.NotifyGreenhouseCrops, (bool val) => Config.NotifyGreenhouseCrops = val, () => Helper.Translation.Get("gmcmNotifGreenCropTitle"), () => Helper.Translation.Get("gmcmNotifGreenCropDesc"));
                api.AddBoolOption(ModManifest, () => Config.NotifyFarmCrops, (bool val) => Config.NotifyFarmCrops = val, () => Helper.Translation.Get("gmcmNotifFarmCropTitle"), () => Helper.Translation.Get("gmcmNotifFarmCropDesc"));
                api.AddBoolOption(ModManifest, () => Config.NotifyIslandWest, (bool val) => Config.NotifyIslandWest = val, () => Helper.Translation.Get("gmcmNotifIslandWestTitle"), () => Helper.Translation.Get("gmcmNotifIslandWestDesc"));
                api.AddBoolOption(ModManifest, () => Config.NotifyGrandpaShedGreenhouse, (bool val) => Config.NotifyGrandpaShedGreenhouse = val, () => Helper.Translation.Get("gmcmNotifGrandpaShedGreenhouseTitle"), () => Helper.Translation.Get("gmcmNotifGrandpaShedGreenhouseDesc"));

                api.AddBoolOption(ModManifest, () => Config.NotifyFarm, (bool val) => Config.NotifyFarm = val, () => Helper.Translation.Get("gmcmNotifFarmProdTitle"), () => Helper.Translation.Get("gmcmNotifFarmProdDesc"));
                api.AddBoolOption(ModManifest, () => Config.NotifyShed, (bool val) => Config.NotifyShed = val, () => Helper.Translation.Get("gmcmNotifShedProdTitle"), () => Helper.Translation.Get("gmcmNotifShedProdDesc"));
                api.AddBoolOption(ModManifest, () => Config.NotifyGreenhouse, (bool val) => Config.NotifyGreenhouse = val, () => Helper.Translation.Get("gmcmNotifGreenProdTitle"), () => Helper.Translation.Get("gmcmNotifGreenProdDesc"));
                api.AddBoolOption(ModManifest, () => Config.NotifyCellar, (bool val) => Config.NotifyCellar = val, () => Helper.Translation.Get("gmcmNotifCellarProdTitle"), () => Helper.Translation.Get("gmcmNotifCellarProdDesc"));
                api.AddBoolOption(ModManifest, () => Config.NotifyBarn, (bool val) => Config.NotifyBarn = val, () => Helper.Translation.Get("gmcmNotifBarnProdTitle"), () => Helper.Translation.Get("gmcmNotifBarnProdDesc"));
                api.AddBoolOption(ModManifest, () => Config.NotifyBackwoods, (bool val) => Config.NotifyBackwoods = val, () => Helper.Translation.Get("gmcmNotifBackwoodsProdTitle"), () => Helper.Translation.Get("gmcmNotifBackwoodsProdDesc"));
                api.AddBoolOption(ModManifest, () => Config.NotifyMountain, (bool val) => Config.NotifyMountain = val, () => Helper.Translation.Get("gmcmNotifMountainProdTitle"), () => Helper.Translation.Get("gmcmNotifMountainProdDesc"));
                api.AddBoolOption(ModManifest, () => Config.NotifyForest, (bool val) => Config.NotifyForest = val, () => Helper.Translation.Get("gmcmNotifForestProdTitle"), () => Helper.Translation.Get("gmcmNotifForestProdDesc"));
                api.AddBoolOption(ModManifest, () => Config.NotifyCustom_ForestWest, (bool val) => Config.NotifyCustom_ForestWest = val, () => Helper.Translation.Get("gmcmNotifCustom_ForestWestProdTitle"), () => Helper.Translation.Get("gmcmNotifCustom_ForestWestProdDesc"));
                api.AddBoolOption(ModManifest, () => Config.NotifyDesert, (bool val) => Config.NotifyDesert = val, () => Helper.Translation.Get("gmcmNotifDesertProdTitle"), () => Helper.Translation.Get("gmcmNotifDesertProdDesc"));
                api.AddBoolOption(ModManifest, () => Config.NotifyTunnel, (bool val) => Config.NotifyTunnel = val, () => Helper.Translation.Get("gmcmNotifTunnelProdTitle"), () => Helper.Translation.Get("gmcmNotifTunnelProdDesc"));
                api.AddBoolOption(ModManifest, () => Config.NotifyCustom_GrandpasShed, (bool val) => Config.NotifyCustom_GrandpasShed = val, () => Helper.Translation.Get("gmcmNotifCustom_GrandpasShedProdTitle"), () => Helper.Translation.Get("gmcmNotifCustom_GrandpasShedProdDesc"));
                api.AddBoolOption(ModManifest, () => Config.NotifyCustom_GrandpasShedGreenhouse, (bool val) => Config.NotifyCustom_GrandpasShedGreenhouse = val, () => Helper.Translation.Get("gmcmNotifCustom_GrandpasShedGreenhouseProdTitle"), () => Helper.Translation.Get("gmcmNotifCustom_GrandpasShedGreenhouseProdDesc"));
            }
        }

        /// <summary>Raised after the in-game clock time changes.</summary>
        /// <param name="sender">The event sender.</param>
        /// <param name="e">The event arguments.</param>
        private void OnTimeChanged(object sender, TimeChangedEventArgs e)
        {
            // send daily notifications
            if (Config.RunNotificationsTime != 600 && Config.RunNotificationsTime == e.NewTime)
            {
                GeneralNotification.DoNewDayNotifications(Helper.Translation);
                harvestableNotification.CheckHarvestsAroundFarm();
                GeneralNotification.DoBookSellerReminder(Helper.Translation);
            }

            if (Config.NotifyBirthdayReminder && e.NewTime == Config.BirthdayReminderTime)
                GeneralNotification.DoBirthdayReminder(Helper.Translation);

            if (Config.ShowWeatherNextDay && e.NewTime == Config.WeatherNextDayTime)
            {
                GeneralNotification.DoWeatherReminder(Helper.Translation);
                if (Config.IncludeGingerIsland)
                    GeneralNotification.DoGingerIslandWeatherReminder(Helper.Translation);
            }


            if (Config.NotifyFestivalReminders && e.NewTime == FestivalDayReminder && IsFestivalDay)
            {
                if (!(Game1.dayOfMonth == 27 && Game1.season == Season.Fall) && !(Game1.dayOfMonth == 28 && Game1.season == Season.Summer))
                    Util.ShowMessage(Helper.Translation.Get("festivalReminder", new { time = FestivalDayReminder+200 }));
            }
        }

        /// <summary>Raised after a player warps to a new location.</summary>
        /// <param name="sender">The event sender.</param>
        /// <param name="e">The event arguments.</param>
        private void OnWarped(object sender, WarpedEventArgs e)
        {
            if (e.IsLocalPlayer && e.NewLocation is Farm && Game1.timeOfDay < 2400 && Context.IsWorldReady)
            {
                harvestableNotification.CheckHarvestsOnFarm();
                productionNotification.CheckProductionAroundFarm(Helper.Translation);
            }
        }

        /// <summary>Raised after the game begins a new day (including when the player loads a save).</summary>
        /// <param name="sender">The event sender.</param>
        /// <param name="e">The event arguments.</param>
        private void OnDayStarted(object sender, DayStartedEventArgs e)
        {
            IsFestivalDay = false;
            FestivalDayReminder = 0;

            if (Game1.season == Season.Spring && Game1.dayOfMonth == 0 && Game1.year == 1)
                return;

            // send daily notifications
            if (Config.RunNotificationsTime == 600) {
                GeneralNotification.DoNewDayNotifications(Helper.Translation);
                harvestableNotification.CheckHarvestsAroundFarm();
                GeneralNotification.DoBookSellerReminder(Helper.Translation);
            }          

            //calculate if today is a festival day
            if (Utility.isFestivalDay() || Utility.IsPassiveFestivalDay())
            {
                IsFestivalDay = true;
                var endFestTime = SDVUtilities.GetFestivalEndTime();
                FestivalDayReminder = endFestTime - 200;
            }
        }

        /// <summary>Raised after the player presses or releases any buttons.</summary>
        /// <param name="sender">The event sender.</param>
        /// <param name="e">The event arguments.</param>
        private void OnButtonsChanged(object sender, ButtonsChangedEventArgs e)
        {
            if (!Context.IsWorldReady || !Context.IsPlayerFree)
                return;

            if (Config.RepeatNotificationKey.JustPressed())
                ShowAllNotifications();
        }

        /// <summary>Re-displays daily, harvest, and production notifications.</summary>
        private void ShowAllNotifications()
        {
            GeneralNotification.DoNewDayNotifications(Helper.Translation);
            GeneralNotification.DoBookSellerReminder(Helper.Translation);
            harvestableNotification.CheckHarvestsAroundFarm();
            harvestableNotification.CheckHarvestsOnFarm();
            productionNotification.CheckProductionAroundFarm(Helper.Translation);

            if (Config.ShowWeatherNextDay && Game1.timeOfDay >= Config.WeatherNextDayTime)
            {
                GeneralNotification.DoWeatherReminder(Helper.Translation);
                if (Config.IncludeGingerIsland)
                    GeneralNotification.DoGingerIslandWeatherReminder(Helper.Translation);
            }
        }
    }
}
