using Dalamud.Bindings.ImGui;
using Dalamud.Game.ClientState.Objects.SubKinds;
using Dalamud.Interface;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Interface.Windowing;
using Dalamud.Plugin.Services;
using Serilog;
using ServiceCarePackage.Config;
using ServiceCarePackage.Models;
using ServiceCarePackage.Services.Logs;
using ServiceCarePackage.Services.Target;
using ServiceCarePackage.UI;
using System;
using System.Linq;
using System.Numerics;
using static FFXIVClientStructs.FFXIV.Client.UI.Info.InfoProxyFriendList;

namespace ServiceCarePackage.Windows;

internal class SettingsWindow : Window, IDisposable
{
    private Configuration configuration { get; }
    private ConfigManager configManager { get; }
    private TargetingManager targetingManager { get; }
    private ILog log { get; }

    private string addKeyBuffer = "";
    private string addAliasBuffer = "";
    private string filterBuffer = "";
    private string addColorBuffer = "#FFFFFF";

    private string addKeyBufferOthers = "";
    private string addAliasBufferOthers = "";
    private string filterBufferOthers = "";
    private string addColorBufferOthers = "#FFFFFF";

    // We give this window a constant ID using ###.
    // This allows for labels to be dynamic, like "{FPS Counter}fps###XYZ counter window",
    // and the window ID will always be "###XYZ counter window" for ImGui
    internal SettingsWindow(ILog log, Configuration configuration, TargetingManager targetingManager, ConfigManager configManager) 
        : base("A Wonderful Configuration Window###With a constant ID")
    {
        Flags = ImGuiWindowFlags.NoScrollbar |
                ImGuiWindowFlags.NoScrollWithMouse | ImGuiWindowFlags.AlwaysAutoResize;

        //Size = new Vector2(232, 60);
        //SizeCondition = ImGuiCond.Always;

        this.configuration = configuration;
        this.targetingManager = targetingManager;
        this.log = log;
        this.configManager = configManager;
    }

    public void Dispose() { }

    public override void PreDraw()
    {
        // Flags must be added or removed before Draw() is being called, or they won't apply
        if (configuration.IsConfigWindowMovable)
        {
            Flags &= ~ImGuiWindowFlags.NoMove;
        }
        else
        {
            Flags |= ImGuiWindowFlags.NoMove;
        }
    }

    public override void OnOpen()
    {
    }

    public override void OnClose()
    {
    }

    public override void Draw()
    {
        
        if (ImGui.Button("Load settings"))
        {
            configManager.LoadForCurrentCharacter();
        }
        ImGui.SameLine();
        if (ImGui.Button("Save settings"))
        {
            configManager.Save();
        }

        ImGui.Text($"Loaded configuration for: {configManager.CurrentKey}");
        ImGui.Text($"Current access level: {configManager.Current.SettingLockLevels}");

        if (ImGui.BeginTabBar("Outer"))
        {
            if (ImGui.BeginTabItem("Features"))
            {
                #region FullLock
                if (configManager.Current.SettingLockLevels == Enums.SettingLockLevels.Full) { ImGui.BeginDisabled(); }
                ImGui.BeginGroup();

                ImGui.TextDisabled("Full lock group");
                ImGui.Spacing();

                bool enableTranslate = configManager.Current.EnableTranslate;
                if (ImGui.Checkbox("Translate", ref enableTranslate))
                {
                    configManager.Current.EnableTranslate = enableTranslate;
                }
                Tooltip("Helps you be extra cute and silly by swappign those pest first person pronouns to third person");

                bool enablePuppetMasterHc = configManager.Current.EnablePuppetMasterHadcore;
                if (ImGui.Checkbox("Hardcore puppet master", ref enablePuppetMasterHc))
                {
                    configManager.Current.EnablePuppetMasterHadcore = enablePuppetMasterHc;
                }
                Tooltip("Enables puppet master mathching for full commands.\n"
                                   + "Allows use of multi word/argument commands (replace '<>' with '[]').\n"
                                   + "name, target [me]");

                bool allowAnyoneUsePuppetMaster = configManager.Current.AllowAnyoneUsePuppetMaster;
                if (ImGui.Checkbox("Allow anyone use basic puppetmaster commands", ref allowAnyoneUsePuppetMaster))
                {
                    configManager.Current.AllowAnyoneUsePuppetMaster = allowAnyoneUsePuppetMaster;
                }
                Tooltip("Allows anyone to use basic puppetmaster commands.\n"
                                   + "If disabled only allows owner characters to use them.");

                bool healSlutMode = configManager.Current.HealSlutMode;
                if (ImGui.Checkbox("Healslut mode", ref healSlutMode))
                {
                    configManager.Current.HealSlutMode = healSlutMode;
                }
                Tooltip("Prevents most non healer actions from being used");

                bool bimboTranslate = configManager.Current.BimboTranslate;
                if (ImGui.Checkbox("Bimbo translate", ref bimboTranslate))
                {
                    configManager.Current.BimboTranslate = bimboTranslate;
                }
                Tooltip("lyk totally cool stuff");

                bool cowMode = configManager.Current.CowMode;
                if (ImGui.Checkbox("Cow mode", ref cowMode))
                {
                    configManager.Current.CowMode = cowMode;
                }
                Tooltip("Why can I only Moo~~?");

                ImGui.EndGroup();
                if (configManager.Current.SettingLockLevels == Enums.SettingLockLevels.Full) { ImGui.EndDisabled(); }
                #endregion

                ImGui.SameLine();

                #region BasicLock
                if (configManager.Current.SettingLockLevels >= Enums.SettingLockLevels.Basic) { ImGui.BeginDisabled(); }
                ImGui.BeginGroup();

                ImGui.TextDisabled("Basic lock group");
                ImGui.Spacing();

                bool enablePuppetMaster = configManager.Current.EnablePuppetMaster;
                if (ImGui.Checkbox("PuppetMaster+", ref enablePuppetMaster))
                {
                    configManager.Current.EnablePuppetMaster = enablePuppetMaster;
                }
                Tooltip("PuppetMaster but better, forces you to stop and do the commands");

                bool enableForcedWalk = configManager.Current.EnableForcedWalk;
                if (ImGui.Checkbox("Forced walk", ref enableForcedWalk))
                {
                    configManager.Current.EnableForcedWalk = enableForcedWalk;
                }
                Tooltip("Goodgirls shouldn't be running anyway in those heels");

                bool enableAliasNameChanger = configManager.Current.EnableAliasNameChanger;
                if (ImGui.Checkbox("Enable chat alias", ref enableAliasNameChanger))
                {
                    configManager.Current.EnableAliasNameChanger = enableAliasNameChanger;
                }
                Tooltip("Swaps your boring FF name in chat to your new much more fun one (client side only)");

                bool allowSayChatForPuppetMaster = configManager.Current.AllowSayChatForPuppetMaster;
                if (ImGui.Checkbox("Allow say chat for PuppetMaser", ref allowSayChatForPuppetMaster))
                {
                    configManager.Current.AllowSayChatForPuppetMaster = allowSayChatForPuppetMaster;
                }
                Tooltip("Allows puppetmaster to use say chat for commands.");

                int stunDuration = configManager.Current.StunDuration;
                ImGui.SetNextItemWidth(200);
                ImGui.InputInt("Stun duration", ref stunDuration);
                if (ImGui.IsItemDeactivatedAfterEdit())
                {
                    var clamped = Math.Clamp(stunDuration, 5000, int.MaxValue); // pick your real bounds
                    configManager.Current.StunDuration = clamped;
                }             
                Tooltip("Duration for stun in miliseconds.");

                bool gilActionBlocker = configManager.Current.GilActionBlockingActive;
                if (ImGui.Checkbox("Gil related features", ref gilActionBlocker))
                {
                    configManager.Current.GilActionBlockingActive = gilActionBlocker;
                }
                Tooltip("Enables gil related features.");

                ulong gilThreshold = configManager.Current.GilThreshhold;
                ImGui.SetNextItemWidth(200);
                ImGui.InputULong("Gil Threshold", ref gilThreshold);
                if (ImGui.IsItemDeactivatedAfterEdit())
                {
                    var clamped = Math.Clamp(gilThreshold, 0, ulong.MaxValue);
                    configManager.Current.GilThreshhold = clamped;
                }
                Tooltip("Gil threshold for features controled by checkbox above.");

                ImGui.EndGroup();
                if (configManager.Current.SettingLockLevels >= Enums.SettingLockLevels.Basic) { ImGui.EndDisabled(); }
                #endregion


                ImGui.Spacing();

                ImGui.EndTabItem();
            }

            if (ImGui.BeginTabItem("About you"))
            {
                string nameBuffer = configManager.Current.DisplayName;
                if (ImGui.InputText("Name", ref nameBuffer, 30))
                {
                    configManager.Current.DisplayName = nameBuffer;
                }
                Tooltip("Your new name for translate and client side cosmetics.");


                string commandNameBuffer = configManager.Current.CommandName;
                if (ImGui.InputText("Name for commands", ref commandNameBuffer, 30))
                {
                    configManager.Current.CommandName = string.IsNullOrEmpty(commandNameBuffer) ?
                        configManager.Current.DisplayName.ToLower() : commandNameBuffer;
                }
                Tooltip("Name used for puppetmaster command matching.\n"
                        + "If left empty - lowercase display name will be used");


                var colorBuf = configManager.Current.AliasColorHex ?? "#FFFFFF";                
                if (ImGui.InputText("Color for chat alias##color", ref colorBuf, 16,
                    ImGuiInputTextFlags.CharsHexadecimal | ImGuiInputTextFlags.CharsNoBlank))
                {
                    configManager.Current.AliasColorHex = NormalizeHex(colorBuf);
                }                

                ImGui.EndTabItem();
            }

            if (ImGui.BeginTabItem("About owner"))
            {
                DrawOwners();                

                ImGui.EndTabItem();
            }

            if (ImGui.BeginTabItem("About others"))
            {
                DrawOthers();

                ImGui.EndTabItem();
            }

            ImGui.EndTabBar();
        }
        

        /*using (var child = ImRaii.Child("AboutYou", new Vector2(800, 150), true))
        {
            // Check if this child is drawing
            if (child.Success)
            {
                
            }
        }
        ImGui.Spacing();*/

        //if (configManager.Current.SomePropertyToBeSavedAndWithADefault) { ImGui.BeginDisabled(); }
        /*var movable = configuration.IsConfigWindowMovable;
        if (ImGui.Checkbox("Movable Config Window", ref movable))
        {
            configuration.IsConfigWindowMovable = movable;
            //configManager.Current.Save();
        }*/
        //if (configManager.Current.SomePropertyToBeSavedAndWithADefault) { ImGui.EndDisabled(); }
        
    }

    private void DrawOwners()
    {

        ImGui.TextUnformatted("Aliases");
        ImGui.Separator();

        // Filter
        ImGui.InputText("Filter", ref filterBuffer, 128);
        Tooltip("Search for owner char list");

        // Add row
        ImGui.InputText("Character (Name@World)", ref addKeyBuffer, 128);
        ImGui.InputText("Alias", ref addAliasBuffer, 128);

        ImGui.SameLine();
        if (ImGui.Button("Add / Update"))
        {
            if (CharacterKey.TryParse(addKeyBuffer.Trim(), out var key) && key is not null)
            {
                var keyText = addKeyBuffer.Trim();
                var aliasText = addAliasBuffer.Trim();
                var colorText = addColorBuffer;

                if (aliasText.Length == 0)
                {
                    ImGui.OpenPopup("AliasRequired");
                }
                else
                {
                    string newKeyString = key.ToString();

                    var currentAliasListUnion = configManager.Current.OwnerChars.Union(configManager.Current.OtherChars).ToDictionary();

                    bool comboExists = currentAliasListUnion.Any(kvp =>
                    {
                        // Ignore the entry we are updating (same dictionary key)
                        if (string.Equals(kvp.Key, newKeyString, StringComparison.OrdinalIgnoreCase))
                            return false;

                        // Parse existing dictionary key into CharacterKey
                        if (!CharacterKey.TryParse(kvp.Key, out var existingKey) || existingKey is null)
                            return false;

                        // Compare World + Alias
                        if (!existingKey.World.Equals(key.World, StringComparison.OrdinalIgnoreCase))
                            return false;

                        var existingAlias = kvp.Value?.Alias?.Trim();
                        if (string.IsNullOrEmpty(existingAlias))
                            return false;

                        return existingAlias.Equals(aliasText, StringComparison.OrdinalIgnoreCase);
                    });

                    if (comboExists)
                    {
                        ImGui.OpenPopup("WorldAliasExists");
                    }
                    else
                    {
                        configManager.Current.OwnerChars[newKeyString] = new CharData
                        {
                            Alias = aliasText,
                            ColorHex = NormalizeHex(colorText)
                        };

                        // configManager.Save();
                    }
                }
            }
        }

        #region PopUps
        if (ImGui.BeginPopupModal("WorldAliasExists", ImGuiWindowFlags.AlwaysAutoResize))
        {
            ImGui.Text("This World + Alias already exists.");
            ImGui.Separator();

            if (ImGui.Button("OK"))
                ImGui.CloseCurrentPopup();

            ImGui.EndPopup();
        }
        if (ImGui.BeginPopupModal("AliasRequired", ImGuiWindowFlags.AlwaysAutoResize))
        {
            ImGui.Text("Alias is required.");
            ImGui.Separator();

            if (ImGui.Button("OK"))
                ImGui.CloseCurrentPopup();

            ImGui.EndPopup();
        }
        #endregion

        ImGui.SameLine();
        CharacterKey? owner;
        if (ImGui.Button("Add from Target"))
        {
            owner = targetingManager.GetTargetedPlayerName();
            if (owner != null)
            {
                var name = owner.Name;
                var world = owner.World;
                addKeyBuffer = $"{name}@{world}";
            }

        }

        ImGui.Spacing();

        // List
        if (ImGui.BeginTable("AliasesTable", 4,
    ImGuiTableFlags.RowBg | ImGuiTableFlags.Borders | ImGuiTableFlags.ScrollY,
    new System.Numerics.Vector2(0, 250)))
        {
            ImGui.TableSetupColumn("Character", ImGuiTableColumnFlags.WidthStretch);
            ImGui.TableSetupColumn("Alias", ImGuiTableColumnFlags.WidthStretch);
            ImGui.TableSetupColumn("Color", ImGuiTableColumnFlags.WidthFixed, 110);
            ImGui.TableSetupColumn("##Actions", ImGuiTableColumnFlags.WidthFixed, 80);
            ImGui.TableHeadersRow();

            foreach (var kv in configManager.Current.OwnerChars.OrderBy(k => k.Key, StringComparer.OrdinalIgnoreCase).ToList())
            {
                var charKey = kv.Key;
                var entry = kv.Value ?? new CharData();

                ImGui.TableNextRow();

                // Character
                ImGui.TableSetColumnIndex(0);
                ImGui.TextUnformatted(charKey);

                ImGui.PushID(charKey);

                // Alias editable
                ImGui.TableSetColumnIndex(1);
                var aliasBuf = entry.Alias ?? "";
                if (ImGui.InputText("##alias", ref aliasBuf, 128))
                {
                    aliasBuf = aliasBuf.Trim();

                    if (aliasBuf.Length > 0)
                    {
                        entry.Alias = aliasBuf;
                        // configManager.Save();
                    }
                }

                // Color editable (hex)
                ImGui.TableSetColumnIndex(2);
                var colorBuf = entry.ColorHex ?? "#FFFFFF";
                ImGui.SetNextItemWidth(-1);
                if (ImGui.InputText("##color", ref colorBuf, 16,
                    ImGuiInputTextFlags.CharsHexadecimal | ImGuiInputTextFlags.CharsNoBlank))
                {
                    entry.ColorHex = NormalizeHex(colorBuf);
                    //configManager.Save();
                }

                // Actions
                ImGui.TableSetColumnIndex(3);
                if (ImGui.Button("Delete"))
                {
                    configManager.Current.OwnerChars.Remove(charKey);
                    //configManager.Save();
                    ImGui.PopID();
                    break;
                }

                ImGui.PopID();
            }

            ImGui.EndTable();
        }
    }

    private void DrawOthers()
    {

        ImGui.TextUnformatted("Aliases");
        ImGui.Separator();

        // Filter
        ImGui.InputText("Filter", ref filterBufferOthers, 128);
        Tooltip("Search for others char list");

        // Add row
        ImGui.InputText("Character (Name@World)", ref addKeyBufferOthers, 128);
        ImGui.InputText("Alias", ref addAliasBufferOthers, 128);

        ImGui.SameLine();
        if (ImGui.Button("Add / Update"))
        {
            if (CharacterKey.TryParse(addKeyBufferOthers.Trim(), out var key) && key is not null)
            {
                var keyText = addKeyBufferOthers.Trim();
                var aliasText = addAliasBufferOthers.Trim();
                var colorText = addColorBufferOthers;

                if (aliasText.Length == 0)
                {
                    ImGui.OpenPopup("AliasRequired");
                }
                else
                {
                    string newKeyString = key.ToString();

                    var currentAliasListUnion = configManager.Current.OwnerChars.Union(configManager.Current.OtherChars).ToDictionary();

                    bool comboExists = currentAliasListUnion.Any(kvp =>
                    {
                        // Ignore the entry we are updating (same dictionary key)
                        if (string.Equals(kvp.Key, newKeyString, StringComparison.OrdinalIgnoreCase))
                            return false;

                        // Parse existing dictionary key into CharacterKey
                        if (!CharacterKey.TryParse(kvp.Key, out var existingKey) || existingKey is null)
                            return false;

                        // Compare World + Alias
                        if (!existingKey.World.Equals(key.World, StringComparison.OrdinalIgnoreCase))
                            return false;

                        var existingAlias = kvp.Value?.Alias?.Trim();
                        if (string.IsNullOrEmpty(existingAlias))
                            return false;

                        return existingAlias.Equals(aliasText, StringComparison.OrdinalIgnoreCase);
                    });

                    if (comboExists)
                    {
                        ImGui.OpenPopup("WorldAliasExists");
                    }
                    else
                    {
                        configManager.Current.OtherChars[newKeyString] = new CharData
                        {
                            Alias = aliasText,
                            ColorHex = NormalizeHex(colorText)
                        };

                        // configManager.Save();
                    }
                }
            }
        }

        #region PopUps
        if (ImGui.BeginPopupModal("WorldAliasExists", ImGuiWindowFlags.AlwaysAutoResize))
        {
            ImGui.Text("This World + Alias already exists.");
            ImGui.Separator();

            if (ImGui.Button("OK"))
                ImGui.CloseCurrentPopup();

            ImGui.EndPopup();
        }
        if (ImGui.BeginPopupModal("AliasRequired", ImGuiWindowFlags.AlwaysAutoResize))
        {
            ImGui.Text("Alias is required.");
            ImGui.Separator();

            if (ImGui.Button("OK"))
                ImGui.CloseCurrentPopup();

            ImGui.EndPopup();
        }
        #endregion

        ImGui.SameLine();
        CharacterKey? other;
        if (ImGui.Button("Add from Target"))
        {
            other = targetingManager.GetTargetedPlayerName();
            if (other != null)
            {
                var name = other.Name;
                var world = other.World;
                addKeyBufferOthers = $"{name}@{world}";
            }

        }

        ImGui.Spacing();

        // List
        if (ImGui.BeginTable("AliasesTable", 4,
            ImGuiTableFlags.RowBg | ImGuiTableFlags.Borders | ImGuiTableFlags.ScrollY,
            new System.Numerics.Vector2(0, 250)))
        {
            ImGui.TableSetupColumn("Character", ImGuiTableColumnFlags.WidthStretch);
            ImGui.TableSetupColumn("Alias", ImGuiTableColumnFlags.WidthStretch);
            ImGui.TableSetupColumn("Color", ImGuiTableColumnFlags.WidthFixed, 110);
            ImGui.TableSetupColumn("##Actions", ImGuiTableColumnFlags.WidthFixed, 80);
            ImGui.TableHeadersRow();

            foreach (var kv in configManager.Current.OtherChars.OrderBy(k => k.Key, StringComparer.OrdinalIgnoreCase).ToList())
            {
                var charKey = kv.Key;
                var entry = kv.Value ?? new CharData();

                ImGui.TableNextRow();

                // Character
                ImGui.TableSetColumnIndex(0);
                ImGui.TextUnformatted(charKey);

                ImGui.PushID(charKey);

                // Alias editable
                ImGui.TableSetColumnIndex(1);
                var aliasBuf = entry.Alias ?? "";
                if (ImGui.InputText("##alias", ref aliasBuf, 128))
                {
                    aliasBuf = aliasBuf.Trim();

                    if (aliasBuf.Length > 0)
                    {
                        entry.Alias = aliasBuf;
                        // configManager.Save();
                    }
                }

                // Color editable (hex)
                ImGui.TableSetColumnIndex(2);
                var colorBuf = entry.ColorHex ?? "#FFFFFF";
                ImGui.SetNextItemWidth(-1);
                if (ImGui.InputText("##color", ref colorBuf, 16,
                    ImGuiInputTextFlags.CharsHexadecimal | ImGuiInputTextFlags.CharsNoBlank))
                {
                    entry.ColorHex = NormalizeHex(colorBuf);
                    //configManager.Save();
                }

                // Actions
                ImGui.TableSetColumnIndex(3);
                if (ImGui.Button("Delete"))
                {
                    configManager.Current.OtherChars.Remove(charKey);
                    //configManager.Save();
                    ImGui.PopID();
                    break;
                }

                ImGui.PopID();
            }

            ImGui.EndTable();
        }
    }

    private static string NormalizeHex(string s)
    {
        s = (s ?? "").Trim();

        if (s.Length == 0) return "#FFFFFF";
        if (s[0] != '#') s = "#" + s;

        // Allow #RGB -> #RRGGBB
        if (s.Length == 4)
            s = $"#{s[1]}{s[1]}{s[2]}{s[2]}{s[3]}{s[3]}";

        // Clamp to #RRGGBB or #AARRGGBB
        if (s.Length > 9) s = s[..9];
        if (s.Length != 7 && s.Length != 9) return "#FFFFFF";

        // Ensure hex chars
        for (int i = 1; i < s.Length; i++)
            if (!Uri.IsHexDigit(s[i])) return "#FFFFFF";

        return s.ToUpperInvariant();
    }

    private void Tooltip(string text)
    {
        ImGui.SameLine();
        ImGui.PushFont(UiBuilder.IconFont);
        ImGui.TextDisabled($"{FontAwesomeIcon.QuestionCircle.ToIconString()}");
        ImGui.PopFont();
        if (ImGui.IsItemHovered())
        {
            ImGui.SetTooltip(text);
        }
    }
}
