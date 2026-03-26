using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Text;
using MTM101BaldAPI;
using MTM101BaldAPI.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using MTM101BaldAPI.AssetTools;
using MTM101BaldAPI.UI;
using System.Linq;

namespace PlusMultiGame
{
    [HarmonyPatch(typeof(ModLoadingScreenManager))]
    [HarmonyPatch("Start")]
    class LoadingScreenStartPatch
    {
        static void Postfix(ModLoadingScreenManager __instance)
        {
            __instance.transform.GetComponentsInChildren<TextMeshProUGUI>().Do(x => x.color = Color.white);
            __instance.GetComponent<Image>().color = Color.black;
        }
    }

    [HarmonyPatch(typeof(ModLoadingScreenManager))]
    [HarmonyPatch("LoadingEnded")]
    class LoadingScreenLoadCompletePatch
    {
        static bool Prefix(ModLoadingScreenManager __instance)
        {
            //Singleton<GlobalCam>.Instance.Transition(UiTransition.Dither, 0.01666667f * 2.5f);
            Canvas newCanva = UIHelpers.CreateBlankUIScreen("GamePicker", true);
            newCanva.gameObject.SetActive(false);
            if (GameObject.Find("NameList")) { GameObject.Find("NameList").GetComponent<AudioSource>().enabled = true; }
            __instance.transform.parent.gameObject.SetActive(false); // disable the name screen
            newCanva.gameObject.AddComponent<GameLauncherScreen>();
            newCanva.gameObject.SetActive(true);
            newCanva.GetComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            newCanva.GetComponent<CanvasScaler>().referenceResolution = new Vector2(288*2f,380f);
            newCanva.GetComponent<CanvasScaler>().referencePixelsPerUnit = 1f;
            newCanva.worldCamera = Singleton<GlobalCam>.Instance.Cam;
            //UIHelpers.AddBordersToCanvas(newCanva);

            // create the black bg
            Image image1 = new GameObject("Background").AddComponent<Image>();
            image1.transform.SetParent(newCanva.transform, false);
            image1.transform.localPosition = Vector3.zero;
            image1.rectTransform.anchorMin = Vector2.one / 2f;
            image1.rectTransform.anchorMax = Vector2.one / 2f;
            image1.rectTransform.sizeDelta = new Vector2(99999f, 99999f);
            image1.transform.localScale = Vector3.one;
            image1.color = Color.black;

            GameObject.Destroy(__instance.gameObject);
            return false;
        }
    }
}
