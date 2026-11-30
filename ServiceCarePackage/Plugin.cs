using Dalamud.Game.Command;
using Dalamud.Game.Text.SeStringHandling;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using Microsoft.Extensions.DependencyInjection;
using ServiceCarePackage.Config;
using ServiceCarePackage.Data;
using ServiceCarePackage.Helpers;
using ServiceCarePackage.Services;
using ServiceCarePackage.Services.Action;
using ServiceCarePackage.Services.CharacterData;
using ServiceCarePackage.Services.Chat;
using ServiceCarePackage.Services.Events;
using ServiceCarePackage.Services.Logs;
using ServiceCarePackage.Services.PluginIntegrations;
using ServiceCarePackage.UI;
using System;
using System.Reflection;

namespace ServiceCarePackage;

public sealed class Plugin : IDalamudPlugin
{
    private IDalamudPluginInterface PluginInterface { get; set; }
    private ICommandManager CommandManager { get; set; }
    private ILog log { get; set; }
    private IClientState ClientState { get; set; }

    private readonly ServiceProvider services;
    private readonly UiManager ui;

    private const string CommandName = "/slutify";
    private const string TestCommandName = "/slut";
    private const string ConfigSetCommand = "/slutconfig";

    //public Configuration Configuration { get; set; }

    public Plugin(IDalamudPluginInterface pluginInterface,
            ICommandManager commandManager)
    {
        this.PluginInterface = pluginInterface;
        this.CommandManager = commandManager;

        services = ServiceHandler.CreateProvider(pluginInterface);

        log = services.GetRequiredService<ILog>();
        ClientState = services.GetRequiredService<IClientState>();

        log.Verbose("Starting plugin");
        ServiceHandler.EnableHooks();
        ui = services.GetRequiredService<UiManager>();
        //services.GetRequiredService<ControllerEmu>();

        CommandManager.AddHandler(CommandName, new CommandInfo(OnCommand)
        {
            HelpMessage = "Main menu"
        });
        CommandManager.AddHandler(TestCommandName, new CommandInfo(OnTestCommand)
        {
            HelpMessage = "Test Debug"
        });
        CommandManager.AddHandler(ConfigSetCommand, new CommandInfo(OnConfigSetCommand)
        {
            HelpMessage = "Set config command"
        });

        ClientState = services.GetRequiredService<IClientState>();
        if (ClientState != null && ClientState.IsLoggedIn)
        {
            LoadServices();
        }

        ClientState?.Login += OnLogin;

        //services.GetRequiredService<MoveManager>();

        // Add a simple message to the log with level set to information
        // Use /xllog to open the log window in-game
        // Example Output: 00:57:54.959 | INF | [SamplePlugin] ===A cool log message from Sample Plugin===
        log.Information($"===A cool log message from {PluginInterface.Manifest.Name}===");
    }

    public void Dispose()
    {
        services.Dispose();
        CommandManager.RemoveHandler(CommandName);
        CommandManager.RemoveHandler(TestCommandName);
    }

    private void OnCommand(string command, string args) => ui.ShowMain();

    private void OnConfigSetCommand(string command, string args)
    {
        if (string.IsNullOrWhiteSpace(args))
        {
            log.Warning("Usage: /configset <setting> <true|false|0|1|on|off>");
            return;
        }

        // Strict format check: must be exactly "string boolVariant"
        var match = System.Text.RegularExpressions.Regex.Match(
            args.Trim(),
            @"^(\w+)\s+(true|false|on|off|yes|no|1|0)$",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase);

        if (!match.Success)
        {
            log.Warning("Invalid format. Expected: /configset <setting> <true|false|0|1|on|off>");
            return;
        }

        var settingAlias = match.Groups[1].Value;
        var valueRaw = match.Groups[2].Value;

        if (!Generic.TryParseBool(valueRaw, out var boolBalue))
        {
            log.Warning($"Invalid value '{boolBalue}'. Use true/false, 0/1, on/off, yes/no.");
            return;
        }

        if (!Constants.AllowedSettings.TryGetValue(settingAlias, out var propertyName))
        {
            log.Warning($"Unknown or disallowed setting '{settingAlias}'");
            return;
        }

        var config = FixedConfig.CharConfig;
        var prop = typeof(CharacterConfiguration).GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance);
        if (prop == null || prop.PropertyType != typeof(bool))
        {
            log.Error($"Property {propertyName} not found or not a bool");
            return;
        }

        prop.SetValue(config, boolBalue);

        /*if (boolBalue)
        {
            FixedConfig.CharConfig.SettingLockLevels = Enums.SettingLockLevels.Full;
        }
        else
        {
            FixedConfig.CharConfig.SettingLockLevels = Enums.SettingLockLevels.None;
        }*/

        var configManager = services.GetRequiredService<ConfigManager>();
        configManager.Save();

        var chatGui = services.GetRequiredService<IChatGui>();
        chatGui.Print(new SeStringBuilder()
            .AddUiForeground(31)
            .AddText("[Config]")
            .AddUiForegroundOff()
            .AddText($" set {settingAlias} to {boolBalue}.")
            .BuiltString);

        log.Debug($"[ConfigSet] {propertyName} = {boolBalue}");

    }

    private void OnTestCommand(string command, string args)
    {
        log.Debug($"[TestCommands] {command}|{args}");
        
        switch (FixedConfig.CharConfig.SettingLockLevels)
        {
            case Enums.SettingLockLevels.None:
                FixedConfig.CharConfig.SettingLockLevels = Enums.SettingLockLevels.Full;
                break;
            default:
                FixedConfig.CharConfig.SettingLockLevels = Enums.SettingLockLevels.None;
                break;
        }

        /*FixedConfig.CharConfig.CowMode = true;
        var x = services.GetRequiredService<MessageSender>();
        x.SendMessageEnqueue("/tell Miki Kiki@Raiden test message");*/
        /*
        var s = services.GetRequiredService<CharacterDataService>();

        log.Warning($"Total: {s.GetTotalGil()} Gil: {s.GetPlayerGil()} Retainers: {string.Join(", ", s.GetRetainerGil()??Array.Empty<uint>())}");

        var sender = services.GetRequiredService<MessageSender>();
        log.Warning("sendtest msg");
        sender.SendMessageEnqueue("/say test");*/
    }

    private void LoadServices()
    {
        services.GetRequiredService<ConfigManager>().LoadForCurrentCharacter();
        services.GetRequiredService<GilService>();
        services.GetRequiredService<ActionsManager>();
        //services.GetRequiredService<MyPluginManager>();
    }

    private void OnLogin()
    {
        if (ClientState != null)
        {
            ClientState = services.GetRequiredService<IClientState>();
        }
        if (ClientState != null)
        {
            services.GetRequiredService<ConfigManager>().LoadForCurrentCharacter();
        }
    }

    private void OnLogout()
    {

    }
}
