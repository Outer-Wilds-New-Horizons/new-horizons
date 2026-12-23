using NewHorizons.Utility.OWML;
using OWML.Common;
using System;

namespace NewHorizons.OtherMods.LingeringTranslations
{
    public static class LingeringTranslationsHandler
    {
        public static bool Enabled { get; private set; }

        private static ILingeringTranslationsAPI API;

        public static void Init()
        {
            try
            {
                API = Main.Instance.ModHelper.Interaction.TryGetModApi<ILingeringTranslationsAPI>(
                    "MegaPiggy.LingeringTranslations"
                );

                if (API == null)
                {
                    NHLogger.LogVerbose("Lingering Translations isn't installed");
                    Enabled = false;
                    return;
                }

                Enabled = true;
                NHLogger.LogVerbose("Lingering Translations integration enabled");
            }
            catch (Exception ex)
            {
                NHLogger.LogError($"Lingering Translations handler failed to initialize: {ex}");
                Enabled = false;
            }
        }

        public static void RegisterTranslationSource(
            NomaiText nomaiText,
            IModBehaviour mod,
            string sourceId)
        {
            if (!Enabled ||
                mod == null)
            {
                return;
            }

            RegisterTranslationSource(
                nomaiText,
                mod.ModHelper.Manifest.UniqueName,
                sourceId
            );
        }

        public static void RegisterTranslationSource(
            NomaiText nomaiText,
            string modUniqueName,
            string sourceId)
        {
            if (!Enabled ||
                nomaiText == null ||
                string.IsNullOrWhiteSpace(modUniqueName) ||
                string.IsNullOrWhiteSpace(sourceId))
            {
                return;
            }

            API.RegisterTranslationSource(
                nomaiText,
                modUniqueName,
                sourceId
            );
        }
    }
}