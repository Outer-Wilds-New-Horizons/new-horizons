using NewHorizons.Components.ShipLog;
using NewHorizons.Handlers;
using NewHorizons.Utility.OWML;
using System;
using UnityEngine;

namespace NewHorizons.OtherMods.OWRichPresence
{
    public static class RichPresenceHandler
    {
        public static bool Enabled { get; private set; }

        private static IRichPresenceAPI API;

        public static void Init()
        {
            try
            {
                API = Main.Instance.ModHelper.Interaction.TryGetModApi<IRichPresenceAPI>("MegaPiggy.OWRichPresence");

                if (API == null)
                {
                    NHLogger.LogVerbose("OWRichPresence isn't installed");
                    Enabled = false;
                    return;
                }

                Enabled = true;
            }
            catch(Exception ex)
            {
                NHLogger.LogError($"OWRichPresence handler failed to initialize: {ex}");
                Enabled = false;
            }
        }

        public static string NameToImageKey(string name)
        {
            string result = name
                .Replace(" ", "")
                .Replace("'", "")
                .Replace("-", "")
                .Replace(".", "_")
                .Replace("#", "_")
                .ToLowerInvariant();

            // If starts with number, prefix with underscore
            if (!string.IsNullOrEmpty(result) && char.IsDigit(result[0]))
            {
                result = "_" + result;
            }

            return result;
        }

        public static void SetUpPlanet(string name, GameObject go, Sector sector, bool isStar = false, bool hasAtmosphere = false)
        {
            if (!Enabled) return;

            NHLogger.LogVerbose($"Registering {name} to OWRichPresence");

            var localizedName = TranslationHandler.GetTranslation(name, TranslationHandler.TextType.UI);
            var message = TranslationHandler.GetTranslation("RICH_PRESENCE_EXPLORING", TranslationHandler.TextType.UI).Replace("{0}", localizedName);

            string fallbackKey = "defaultplanet";
            if (isStar) fallbackKey = "defaultstar";
            else if (hasAtmosphere) fallbackKey = "defaultplanetatmosphere";

            string imageKey = NameToImageKey(name);
            NHLogger.LogVerbose($"Using image key {imageKey} with a fallback key of {fallbackKey} for OWRichPresence");

            API.CreateTrigger(go, sector, message, imageKey, fallbackKey);
        }

        public static void OnStarSystemLoaded(string name)
        {
            if (!Enabled) return;

            if (name == "SolarSystem") return;

            var localizedName = ShipLogStarChartMode.UniqueIDToName(name);
            var message = TranslationHandler.GetTranslation("RICH_PRESENCE_EXPLORING", TranslationHandler.TextType.UI).Replace("{0}", localizedName);

            API.SetCurrentRootPresence(message, "newhorizons");
        }

        public static void OnChangeStarSystem(string destination)
        {
            if (!Enabled) return;

            var localizedName = ShipLogStarChartMode.UniqueIDToName(destination);
            var message = TranslationHandler.GetTranslation("RICH_PRESENCE_WARPING", TranslationHandler.TextType.UI).Replace("{0}", localizedName);

            API.SetRichPresence(message, "newhorizons");
        }
    }
}
