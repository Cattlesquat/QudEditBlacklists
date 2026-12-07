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
using XRL.Core;

namespace XRL.World.Parts
{
    public class AutogetBlacklistHELPER : IPlayerSystem
    {
        public static async Task<bool> Edit()
        {
            if ((The.Game == null) || !The.Game.Running)
            {
                await Popup.ShowFailAsync("That option is only available while a game is running.");
                return true;
            }
            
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
            
            if (Choice >= 0)
            {
                LastChoice = Choice;
                The.Game.SetBooleanGameState(Blueprints[BlueprintList[Choice]], !The.Game.GetBooleanGameState(Blueprints[BlueprintList[Choice]]));
                goto again;
            }

            return true;
        }
    }

    public class Tinkering_DisassembleHELPER
    {
        /// <summary>
        /// Puts Humpty Dumpty back together again to get a display name
        /// </summary>
        /// <param name="Scrappable">Blueprint+ModThis+ModThat+ModEtc</param>
        /// <param name="StripColor">with or without color</param>
        /// <returns>Display name from a Blueprint+ModsProfile</returns>
        public static string GetModdedDisplayName(string Scrappable, bool StripColor = false)
        {
            string[] Keys = Scrappable.Split('+');
            
            GameObject Sample = GameObject.CreateSample(Keys[0]);
            if (Sample == null) return Scrappable;

            try
            {
                foreach (string Mod in Keys.Skip(1))
                {
                    Type Type = ModManager.ResolveType("XRL.World.Parts." + Mod);
                    if (Type != null && Activator.CreateInstance(Type) is IPart Part)
                    {
                        Sample.AddPart(Part);
                    }
                }

                return Sample.GetDisplayName(
                    AsIfKnown: true,
                    Stripped: StripColor,
                    Short: true
                );
            }
            finally
            {
                Sample.Obliterate();
            }
        }
        
        public static async Task<bool> Edit()
        {
            if ((The.Game == null) || !The.Game.Running)
            {
                await Popup.ShowFailAsync("That option is only available while a game is running.");
                return true;
            }
            
            Dictionary<string, string> Scrappables = new Dictionary<string, string>();
            foreach (var GameStateKey in The.Game.BooleanGameState.Keys)
            {
                if (!GameStateKey.StartsWith("ScrapToggle_")) continue;
                var ToggleKey = GameStateKey.Substring("ScrapToggle_".Length);
                if (!ToggleKey.IsNullOrEmpty())
                {
                    Scrappables[ToggleKey] = GameStateKey;
                }
            }
            
            int LastChoice = 0;

            List<string> Options = new List<string>();
            List<string> ScrappableList = new List<string>();

            again:
            Options.Clear();
            ScrappableList.Clear();
            foreach (var (Scrappable, GameStateKey) in Scrappables)
            {
                Options.Add(GetModdedDisplayName(Scrappable) + " | " + (The.Game.GetBooleanGameState(GameStateKey) ? "{{Y|consider scrap}}" : "{{K|not scrap}}"));
                ScrappableList.Add(Scrappable);
            }
            int Choice = await Popup.PickOptionAsync(
                Title: "Toggle Consider Scrap Filters", 
                Options: Options,
                Spacing: 1,
                MaxWidth: 74,
                AllowEscape: true,
                DefaultSelected: LastChoice,
                RespectOptionNewlines: true
            );
            
            if (Choice >= 0)
            {
                LastChoice = Choice;
                The.Game.SetBooleanGameState(Scrappables[ScrappableList[Choice]], !The.Game.GetBooleanGameState(Scrappables[ScrappableList[Choice]]));
                goto again;
            }

            return true;
        }
    }
    
    public class EditBlacklists : IPlayerSystem
    {
        public static async void EditAutoget()
        {
            await AutogetBlacklistHELPER.Edit();
        }

        public static async void EditScrap()
        {
            await Tinkering_DisassembleHELPER.Edit();
        }

        public override void RegisterPlayer(GameObject Player, IEventRegistrar Registrar)
        {
            Registrar.Register(CommandEvent.ID);
        }

        public override bool HandleEvent(CommandEvent E)
        {
            if (E.Command == "EditBlacklistsModCmdEditBlacklist")
            {
                EditAutoget();
            } else if (E.Command == "EditBlacklistsModCmdEditScraplist")
            {
                EditScrap();
            }

            return base.HandleEvent(E);
        }
    }
    
    /// <summary>
    /// This badboy just bootstraps the system into the game
    /// </summary>
    [HasCallStartOfGameSession]
    public class MODEditBlacklistsBootstrapper
    {
        [CallStartOfGameSession]
        public static void Bootstrap()
        {
            var Game = XRLCore.Core?.Game;
            if (Game != null)
            {
                Game.RequireSystem<EditBlacklists>();
            }
        }
    }
}
