using System;
using System.Collections.Generic;
using System.Text;
using HarmonyLib;
using UnityEngine.SceneManagement;
using UnityEngine;
using System.Security.Cryptography;

namespace PlusMultiGame
{
    [HarmonyPatch(typeof(MenuInitializer))]
    [HarmonyPatch("Start")]
    static class MenuInitPatch
    {
        static bool Prefix()
        {
            if (MultiGamePlugin.currentGame == "unselected") return true;
            if (MultiGamePlugin.currentGame == "plus") return true;
            GameLauncherDefinition def = MultiGamePlugin.possibleGames.Find(x => x.gameId == MultiGamePlugin.currentGame);
            Singleton<HighlightManager>.Instance.SetTimelineGameMode(TimelineGameMode.Menus);
            Singleton<HighlightManager>.Instance.ClearTimelineStateDescription();
            MultiGamePlugin.CreateTitleScreen(def);
            return false;
        }
    }
}
