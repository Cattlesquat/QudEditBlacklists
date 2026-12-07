using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ConsoleLib.Console;
using Qud.UI;
using XRL;
using XRL.UI;
using XRL.World;
using XRL.World.Parts;

namespace OldVersions
{
    [HasCallAfterGameLoaded]
    public class EditBlacklistsOldVersions : IPlayerPart
    {
        public static readonly string MOD_NAME = "{{cloudy|Autoget}} {{shimmering|Blacklists}}";
        [CallAfterGameLoaded]
        public static void LoadGameCallback()
        {
            XRL.UI.Popup.ShowFail("The " + MOD_NAME + " mod presently only works on the lang-experimental and Diaspora branches.");
        }
	}

    [PlayerMutator]
    public class EditBlacklistsMyPlayerMutator : IPlayerMutator
    {
        public static readonly string MOD_NAME = "{{cloudy|Autoget}} {{shimmering|Blacklists}}";
        public void mutate(GameObject player)
        {
            XRL.UI.Popup.ShowFail("The " + MOD_NAME + " mod presently only works on the lang-experimental and Diaspora branches.");
        }
    }
}
