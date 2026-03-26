using BepInEx;
using HarmonyLib;
using MTM101BaldAPI.AssetTools;
using MTM101BaldAPI.Registers;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.UI;
using static System.Net.Mime.MediaTypeNames;

namespace PlusMultiGame
{
    [BepInDependency("mtm101.rulerp.bbplus.baldidevapi")]
    [BepInPlugin("mtm101.rulerp.bbplus.multigame", "Multigame", "0.0.0.0")]
    public class MultiGamePlugin : BaseUnityPlugin
    {
        internal static Sprite blackBGSprite;
        public static MultiGamePlugin Instance;
        public static AssetManager assetMan = new AssetManager();

        public static string currentGame { internal set; get; } = "unselected";

        public static List<GameLauncherDefinition> possibleGames = new List<GameLauncherDefinition>();

        void Awake()
        {
            Harmony harmony = new Harmony("mtm101.rulerp.bbplus.multigame");
            Texture2D blackTex = new Texture2D(480, 360);
            blackTex.name = "BlackBG";
            List<Color> pixels = new List<Color>();
            for (int i = 0; i < 480 * 360; i++)
            {
                pixels.Add(Color.black);
            }
            blackTex.SetPixels(pixels.ToArray());
            blackTex.Apply();
            blackBGSprite = AssetLoader.SpriteFromTexture2D(blackTex, 1f);
            harmony.PatchAll();
            LoadingEvents.RegisterOnAssetsLoaded(this.Info, LoadStuff(), LoadingEventOrder.Start);
            Instance = this;
        }

        public static void CreateTitleScreen(GameLauncherDefinition def)
        {
            Instance.StartCoroutine(WaitForAdditiveManager(def));
        }

        static IEnumerator WaitForAdditiveManager(GameLauncherDefinition def)
        {
            while (Singleton<AdditiveSceneManager>.Instance.Busy)
            {
                yield return null;
            }
            GameTitleHander th = (GameTitleHander)new GameObject("TitleHandler").AddComponent(def.titleHandler);
            th.CreateTitleScreen();
        }

        IEnumerator LoadStuff()
        {
            yield return 1;
            yield return "Initializing...";
            Sprite launcherSprite = AssetLoader.SpriteFromMod(this, Vector2.one / 2f, 1f, "LauncherIcon.png");
            possibleGames.Add(new GameLauncherDefinition()
            {
                gameId = "plus",
                onPlayPressed = () =>
                {
                    GameObject nameEntry = Resources.FindObjectsOfTypeAll<GameObject>().First(x => (x.name == "NameEntry") && (x.GetInstanceID() >= 0));
                    nameEntry.SetActive(true);
                    nameEntry.transform.Find("BlackCover").gameObject.SetActive(true);
                    Singleton<GlobalCam>.Instance.Transition(UiTransition.Dither, 0.01666667f * 2f);
                    nameEntry.transform.Find("BlackCover").gameObject.SetActive(false);
                },
                sprite = launcherSprite,
                buttonClick = Resources.FindObjectsOfTypeAll<SoundObject>().First(x => x.name == "BAL_Slap"),
                website = "https://www.basicallygames.com/baldis-basics-plus",
                titleHandler = typeof(PlusTitleHandler)
            });
            Texture2D[] textures = AssetLoader.TexturesFromMod(this, "*.png", "Button");
            for (int i = 0; i < textures.Length; i++)
            {
                Texture2D tex = textures[i];
                Sprite createdSprite = Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), Vector2.one / 2f, 1f, 0, SpriteMeshType.Tight, new Vector4(2f, 2f, 2f, 2f));
                createdSprite.name = tex.name;
                assetMan.Add<Sprite>(textures[i].name, createdSprite);
            }
            assetMan.Add<AudioClip>("BaldiLauncher", AssetLoader.AudioClipFromMod(this, "BaldiLauncher.wav"));
            assetMan.Add<Sprite>("cursor", AssetLoader.SpriteFromMod(this, Vector2.one / 2f, 1f, "ComputerCursor.png"));
            assetMan.Add<CursorController>("cursorController", Resources.FindObjectsOfTypeAll<CursorController>().First(x => x.GetInstanceID() >= 0));
            yield break;
        }
    }
}
