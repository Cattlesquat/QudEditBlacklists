using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ConsoleLib.Console;
using Qud.UI;
using XRL.UI;
using XRL.UI.Framework;
using UnityEngine;

namespace XRL.World.Parts
{
    public class AutogetBlacklistHELPER : IPlayerSystem
    {
        public static async Task<bool> Edit()
        {
            Dictionary<string, string> Blueprints = new Dictionary<string, string>();
            foreach (var GameStateKey in The.Game.BooleanGameState.Keys)
            {
                if (!GameStateKey.StartsWith(AutogetBlacklist.AUTOGET_BLACKLIST_KEY)) continue;
                var Blueprint = GameStateKey.Substring(AutogetBlacklist.AUTOGET_BLACKLIST_KEY.Length);
                if (!Blueprint.IsNullOrEmpty())
                {
                    Blueprints[Blueprint] = GameStateKey;
                }
            }

            int LastChoice = 0;

            List<string> Options = new List<string>();
            List<string> BlueprintList = new List<string>();

            again:
            Options.Clear();
            BlueprintList.Clear();
            foreach (var (Blueprint, GameStateKey) in Blueprints)
            {
                var BP = GameObjectFactory.Factory.GetBlueprint(Blueprint);
                var DisplayName = BP?.GetPartParameter<string>("Render", "DisplayName") ?? "Unknown";
                Options.Add(DisplayName + " | " + (The.Game.GetBooleanGameState(GameStateKey) ? "{{Y|don't autoget}}" : "{{K|allow autoget}}"));
                BlueprintList.Add(Blueprint);
            }
            int Choice = await Popup.PickOptionAsync(
                Title: "Toggle Autoget Blacklist Filters", 
                Options: Options,
                Spacing: 1,
                MaxWidth: 74,
                AllowEscape: true,
                DefaultSelected: LastChoice,
                RespectOptionNewlines: true
                );
            
            Messages.MessageQueue.AddPlayerMessage("Choice: " + Choice);
            UnityEngine.Debug.Log("Choice: " + Choice);
            
            if (Choice >= 0)
            {
                LastChoice = Choice;
                The.Game.SetBooleanGameState(Blueprints[BlueprintList[Choice]], !The.Game.GetBooleanGameState(Blueprints[BlueprintList[Choice]]));
                goto again;
            }

            return true;
        }
    }

    public class EditBlacklists
    {
        public static async void EditAutoget()
        {
            await AutogetBlacklistHELPER.Edit();
            //await Popup.ShowAsync("Autoget");
        }
        
        public static async void EditScrap()
        {
            //if (!Options.ModernUI)
            //{
            //    XRL.UI.KeyMappingUI.Show();
            //    return false;
            //}
            //
            //return await instance.KeybindsMenu();
            await Popup.ShowAsync("Scrap");
        }
    }

    /*
    [Qud.UI.OptionsUIPlugin]
    public class CattlesquatEditBlacklists : Qud.UI.IOptionsUIPlugin
    {
        private OptionsScreen TheScreen;
        
        public static MenuOption CMD_EDIT_BLACKLISTS = new MenuOption
        {
            Id = "ModCmdEditBlacklists",
            InputCommand = "ModCmdEditBlacklists",
            Description = "Edit Blacklists", 
        };
        
        public static List<MenuOption> extendedMenuOptions = new List<MenuOption>
        {
            OptionsScreen.NAVIGATE_OPTION,
            OptionsScreen.COLLAPSE_ALL,
            OptionsScreen.EXPAND_ALL,
            OptionsScreen.SELECT_OPTION,
            CMD_EDIT_BLACKLISTS,
            OptionsScreen.HELP_TEXT,
        };

        public override void Init()
        {
        }
        
        public override IReadOnlyList<MenuOption> UpdateMenuBars(OptionsScreen Screen, IReadOnlyList<MenuOption> OriginalMenuOptions)
        {
            return extendedMenuOptions;
        }
        
        
    }
    */
}
