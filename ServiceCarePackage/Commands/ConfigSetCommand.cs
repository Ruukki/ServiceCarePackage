using Dalamud.Game.Text;
using Dalamud.Game.Text.SeStringHandling;
using Dalamud.Plugin.Services;
using ServiceCarePackage.Config;
using ServiceCarePackage.Services.Logs;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using ServiceCarePackage.Helpers;
using ServiceCarePackage.Data;

namespace ServiceCarePackage.Commands
{
    public class ConfigSetCommand : IChatCommandHandler
    {
        private readonly ConfigManager configManager;
        private readonly IChatGui chatGui;
        private readonly ILog log;
        private readonly IPlayerState playerState;

        private string? lastRegex;
        private Regex? cachedRegex;

        public ConfigSetCommand(ConfigManager configManager, IChatGui chatGui, ILog log, IPlayerState playerState)
        {
            this.configManager = configManager;
            this.chatGui = chatGui;
            this.log = log;
            this.playerState = playerState;
        }

        public Regex Pattern
        {
            get
            {
                // Matches: {CommandName}, <setting> <true|false|on|off|yes|no|1|0>
                var current = @$"(?i)^(?:{FixedConfig.CommandName},)\s+(\w+)\s+(true|false|on|off|yes|no|1|0)$";
                if (!string.Equals(lastRegex, current, StringComparison.Ordinal))
                {
                    lastRegex = current;
                    cachedRegex = new Regex(current, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
                }
                return cachedRegex!;
            }
        }

        public int Priority => 5;

        public bool CanExecute(ChatCommandContext ctx, Match match)
        {
            if (!CommandGuards.ChatTypes(ctx, FixedConfig.CharConfig.AllowSayChatForPuppetMaster
                ? Array.Empty<XivChatType>()
                : new[] { XivChatType.Say }))
                return false;

            // Self or owner only
            var isSelf = IsLocalPlayer(ctx);
            //log.Debug($"{isSelf} {ctx.IsSenderOwner}");
            return ctx.IsSenderOwner || isSelf;
        }

        public async Task<bool> HandleAsync(ChatCommandContext ctx, Match match, CancellationToken ct)
        {
            var settingAlias = match.Groups[1].Value;
            var valueRaw = match.Groups[2].Value;

            if (!Constants.AllowedSettings.TryGetValue(settingAlias, out var propertyName))
            {
                log.Debug($"Rejected unknown setting '{settingAlias}'");
                return false;
            }

            if (!Generic.TryParseBool(valueRaw, out var newValue))
                return false;

            var config = FixedConfig.CharConfig;
            var prop = typeof(CharacterConfiguration).GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance);
            if (prop == null || prop.PropertyType != typeof(bool))
            {
                log.Warning($"Property {propertyName} not found or not a bool");
                return false;
            }

            log.Debug($"{settingAlias}: {valueRaw}");
            prop.SetValue(config, newValue);
            configManager.Save();

            var who = ctx.sender?.TextValue ?? "Someone";
            chatGui.Print(new SeStringBuilder()
                .AddUiForeground(31)
                .AddText($"[{who}]")
                .AddUiForegroundOff()
                .AddText($" set {settingAlias} to {newValue}.")
                .BuiltString);

            log.Debug($"Set {propertyName} = {newValue} via command");
            return true;
        }

        private bool IsLocalPlayer(ChatCommandContext ctx)
        {
            if (playerState?.CharacterName == null) return false;
            var name = FixedConfig.CharConfig.DisplayName;
            var senderText = ctx.sender?.TextValue ?? string.Empty;
            return Regex.IsMatch(senderText, $@"(?i)^\W?{Regex.Escape(name)}$");
        }
    }
}
