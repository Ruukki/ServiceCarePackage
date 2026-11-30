using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceCarePackage.Data
{
    internal static class Constants
    {
        internal static readonly Dictionary<string, string> AllowedSettings = new(StringComparer.OrdinalIgnoreCase)
        {
            { "bimbo", nameof(CharacterConfiguration.BimboTranslate) },
            { "cowmode", nameof(CharacterConfiguration.CowMode) },
            { "healslut", nameof(CharacterConfiguration.HealSlutMode) },
            /*{ "bimbotranslate", nameof(CharacterConfiguration.BimboTranslate) },
            { "heal", nameof(CharacterConfiguration.HealSlutMode) },
            { "cow", nameof(CharacterConfiguration.CowMode) },
            { "translate", nameof(CharacterConfiguration.EnableTranslate) },
            { "puppet", nameof(CharacterConfiguration.EnablePuppetMaster) },
            { "hardcore", nameof(CharacterConfiguration.EnablePuppetMasterHadcore) },
            { "walk", nameof(CharacterConfiguration.EnableForcedWalk) },
            { "alias", nameof(CharacterConfiguration.EnableAliasNameChanger) },*/
        };
    }
}
