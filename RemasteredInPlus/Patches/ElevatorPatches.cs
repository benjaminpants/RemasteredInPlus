using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Text;

namespace RemasteredInPlus.Patches
{
    [HarmonyPatch(typeof(Elevator))]
    [HarmonyPatch("Update")]
    static class ElevatorUpdatePatch
    {
        static bool Prefix(Elevator __instance, ElevatorManager ___manager)
        {
            if (__instance is ReimplementedClassicExit)
            {
                if (___manager.ExitAvailable)
                {
                    __instance.ButtonPressed();
                }
                return false;
            }
            return true;
        }
    }
}
