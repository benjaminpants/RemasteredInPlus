using HarmonyLib;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace RemasteredInPlus.Patches
{
    [HarmonyPatch(typeof(MonoBehaviour))]
    [HarmonyPatch("StartCoroutine")]
    [HarmonyPatch(new Type[] { typeof(IEnumerator)})]
    class StartCoroutinePatch
    {
        static void Postfix(Coroutine __result)
        {
            if (!RemasteredInPlusPlugin.trackingCoroutines) return;
            RemasteredInPlusPlugin.foundCoroutines.Add(__result);
        }
    }
}
