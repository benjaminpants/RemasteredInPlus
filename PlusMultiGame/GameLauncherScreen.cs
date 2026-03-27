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
using System.Collections;
using System.Reflection;

namespace PlusMultiGame
{
    public class GameLauncherScreen : MonoBehaviour
    {

        CanvasScaler canvasScaler;

        StandardMenuButton CreateButton(string name, Transform parent, Vector3 localPosition)
        {
            Image image = new GameObject().AddComponent<Image>();
            image.name = name;
            image.transform.SetParent(parent, false);
            image.transform.localScale = Vector3.one;
            image.transform.localPosition = localPosition;
            image.name = "Button";
            image.sprite = MultiGamePlugin.assetMan.Get<Sprite>("ButtonNormal");
            image.rectTransform.sizeDelta = new Vector2(84f, 16f);
            image.gameObject.layer = LayerMask.NameToLayer("UI");
            image.type = Image.Type.Sliced;
            StandardMenuButton stm = image.gameObject.ConvertToButton<StandardMenuButton>();
            stm.swapOnHold = true;
            stm.unhighlightedSprite = MultiGamePlugin.assetMan.Get<Sprite>("ButtonNormal");
            stm.heldSprite = MultiGamePlugin.assetMan.Get<Sprite>("ButtonClicked");
            return stm;
        }

        GameObject CreateIconForGame(GameLauncherDefinition def, string thirdButtonName, Action thirdButtonAction)
        {
            GameObject obj = new GameObject();
            obj.gameObject.layer = LayerMask.NameToLayer("UI");
            obj.transform.SetParent(transform, false);
            obj.name = "Game";

            Image backImage = new GameObject().AddComponent<Image>();
            backImage.transform.SetParent(obj.transform, false);
            backImage.gameObject.layer = LayerMask.NameToLayer("UI");
            backImage.name = "BG";
            backImage.type = Image.Type.Sliced;
            backImage.sprite = MultiGamePlugin.assetMan.Get<Sprite>("ButtonNormal");
            backImage.transform.localPosition = Vector3.zero;
            backImage.rectTransform.sizeDelta = def.sprite.rect.size + (Vector2.one * 4f);
            backImage.transform.localScale = Vector3.one;


            Image coverimage = new GameObject().AddComponent<Image>();
            coverimage.transform.SetParent(obj.transform, false);
            coverimage.gameObject.layer = LayerMask.NameToLayer("UI");
            coverimage.name = "Cover";
            coverimage.sprite = def.sprite;
            coverimage.transform.localPosition = Vector3.zero;
            coverimage.rectTransform.sizeDelta = def.sprite.rect.size;
            coverimage.transform.localScale = Vector3.one;

            StandardMenuButton playButton = CreateButton("PlayButton",obj.transform, new Vector3(-92f, -171, 0f));
            StandardMenuButton websiteButton = CreateButton("WebsiteButton",obj.transform, new Vector3(0f, -171, 0f));
            StandardMenuButton mysteriousThirdButton = CreateButton("ThirdButton",obj.transform, new Vector3(92f, -171, 0f));
            playButton.OnPress.AddListener(() =>
            {
                StopAllCoroutines();
                StartCoroutine(DelayBeforeAction(() =>
                {
                    MultiGamePlugin.currentGame = def.gameId;
                    if (def.autoFileName != "")
                    {
                        Singleton<PlayerFileManager>.Instance.fileName = "!" + def.autoFileName;
                        Singleton<PlayerFileManager>.Instance.Load();
                    }
                    GameObject.DestroyImmediate(this.gameObject); //bye bye
                    def.onPlayPressed();
                    Singleton<GlobalStateManager>.Instance.skipNameEntry = true;
                    MultiGamePlugin.CreateTitleScreen(def);
                }));
            });
            websiteButton.OnPress.AddListener(() =>
            {
                StopAllCoroutines();
                StartCoroutine(DelayBeforeAction(() => { Application.OpenURL(def.website); }));
            });
            TextMeshProUGUI playText = UIHelpers.CreateText<TextMeshProUGUI>(BaldiFonts.ComicSans12, "Play", playButton.transform, Vector3.zero, false);
            playText.color = Color.black;
            playText.rectTransform.sizeDelta = playButton.GetComponent<RectTransform>().sizeDelta;
            playText.horizontalAlignment = HorizontalAlignmentOptions.Center;

            TextMeshProUGUI websiteText = UIHelpers.CreateText<TextMeshProUGUI>(BaldiFonts.ComicSans12, "Website", websiteButton.transform, Vector3.zero, false);
            websiteText.color = Color.black;
            websiteText.rectTransform.sizeDelta = playButton.GetComponent<RectTransform>().sizeDelta;
            websiteText.horizontalAlignment = HorizontalAlignmentOptions.Center;

            TextMeshProUGUI mysteriousText = UIHelpers.CreateText<TextMeshProUGUI>(BaldiFonts.ComicSans12, thirdButtonName, mysteriousThirdButton.transform, Vector3.zero, false);
            mysteriousText.color = Color.black;
            mysteriousText.rectTransform.sizeDelta = playButton.GetComponent<RectTransform>().sizeDelta;
            mysteriousText.horizontalAlignment = HorizontalAlignmentOptions.Center;

            mysteriousThirdButton.OnPress.AddListener(() => {
                StopAllCoroutines();
                StartCoroutine(DelayBeforeAction(thirdButtonAction));
            });

            playButton.audConfirmOverride = def.buttonClick;
            websiteButton.audConfirmOverride = def.buttonClick;
            mysteriousThirdButton.audConfirmOverride = def.buttonClick;
            return obj;
        }


        static FieldInfo _soundSource = AccessTools.Field(typeof(MusicManager), "soundSource");

        IEnumerator DelayBeforeAction(Action act)
        {
            AudioManager audM = (AudioManager)_soundSource.GetValue(Singleton<MusicManager>.Instance);
            yield return null;
            while (audM.AnyAudioIsPlaying)
            {
                yield return null;
            }
            act();
            yield break;
        }

        void AddCursor()
        {
            // todo: how to tackle?
            gameObject.SetActive(false);
            CursorInitiator cri = gameObject.AddComponent<CursorInitiator>();
            cri.screenSize = canvasScaler.referenceResolution;
            cri.cursorPre = MultiGamePlugin.assetMan.Get<CursorController>("cursorController");
            cri.graphicRaycaster = GetComponent<GraphicRaycaster>();
            cri.cursorSprite = MultiGamePlugin.assetMan.Get<Sprite>("cursor");
            cri.useRawPosition = true;
            gameObject.SetActive(true);
            cri.Inititate();
            CursorController.Instance.transform.SetAsLastSibling();
            this.gameObject.AddComponent<AudioSource>().PlayOneShot(MultiGamePlugin.assetMan.Get<AudioClip>("BaldiLauncher"));
        }

        IEnumerator AddCursorWithDelay()
        {
            yield return null;
            AddCursor();
            yield break;
        }

        int page = 0;

        void PopulatePage(int page)
        {
            int pageIndex = page * 2;
            GameLauncherDefinition game1 = MultiGamePlugin.possibleGames[pageIndex];
            if ((pageIndex + 1) < MultiGamePlugin.possibleGames.Count)
            {
                GameLauncherDefinition game2 = MultiGamePlugin.possibleGames[pageIndex + 1];
                CreateIconForGame(game1, "Previous", () => { ChangePage(-1); }).transform.localPosition = Vector3.left * 146f;
                CreateIconForGame(game2, "Next", () => { ChangePage(1); }).transform.localPosition = Vector3.right * 146f;
                return;
            }
            if (MultiGamePlugin.possibleGames.Count == 1)
            {
                CreateIconForGame(game1, "Exit", () => { Application.Quit(0); });
                return;
            }
            CreateIconForGame(game1, "Previous", () => { ChangePage(-1); });
        }

        void ChangePage(int amount)
        {
            while (transform.Find("Game"))
            {
                GameObject.DestroyImmediate(transform.Find("Game").gameObject);
            }
            page = Mathf.Clamp((page + amount), 0, Mathf.CeilToInt(MultiGamePlugin.possibleGames.Count / 2f) - 1);
            PopulatePage(page);
            CursorController.Instance.transform.SetAsLastSibling();
        }

        void Start()
        {
            canvasScaler = GetComponent<CanvasScaler>();
            PopulatePage(0);
            //CreateIconForGame(MultiGamePlugin.possibleGames[0]).transform.localPosition = Vector3.left * 146f;
            //CreateIconForGame(MultiGamePlugin.possibleGames[0]).transform.localPosition = Vector3.right * 146f;
            StartCoroutine(AddCursorWithDelay());
        }


        void Update()
        {
            UpdateScreen();
        }
        private void UpdateScreen()
        {
            canvasScaler.scaleFactor = Mathf.Min(Screen.height / 380f, Singleton<PlayerFileManager>.Instance.resolutionY / 380f);
            if (canvasScaler.scaleFactor > 1f)
            {
                canvasScaler.scaleFactor = Mathf.FloorToInt(canvasScaler.scaleFactor);
            }
        }
    }
}
