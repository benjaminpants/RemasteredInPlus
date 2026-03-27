using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace RemasteredInPlus.Patches
{
    [HarmonyPatch(typeof(CoreGameManager))]
    [HarmonyPatch("AddPoints")]
    [HarmonyPatch(new Type[] { typeof(int), typeof(int), typeof(bool), typeof(bool), typeof(bool) })]
    class AddPointsPatch
    {
        static void Prefix(CoreGameManager __instance, int[] ___thoughtPoints, ref int points, int player, ref bool playAnimation, bool includeInLevelTotal, bool multiply)
        {
            if (!BaseGameManager.Instance) return;
            if (BaseGameManager.Instance is ClassicGameManagerBase)
            {
                playAnimation &= ((ClassicGameManagerBase)BaseGameManager.Instance).ShowYTPCounter();
            }
        }
    }
}
