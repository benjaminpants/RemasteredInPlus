using MTM101BaldAPI.UI;
using PlusMultiGame;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RemasteredInPlus
{

    public class ClassicTitleHandler : GameTitleHander
    {

        Canvas titleScreenCanvas;
        Canvas menuCanvas;
        Canvas styleSelectCanvas;
        Canvas modeSelectCanvas;
        Canvas loadingCanvas;

        public void LoadLevel(SceneObject sceneOb)
        {
            Singleton<GlobalCam>.Instance.Transition(UiTransition.Dither, 0.033333f);
            Singleton<MusicManager>.Instance.StopMidi();
            modeSelectCanvas.gameObject.SetActive(false);
            loadingCanvas.gameObject.SetActive(true);

            DontDestroyOnLoad(loadingCanvas);

            GameLoader loader = new GameObject("ClassicGameLoader").AddComponent<GameLoader>();
            loader.cgmPre = RemasteredInPlusPlugin.coreGamePrefab;
            loader.Initialize(0);
            loader.SetMode(0);
            loader.SetSave(false);
            StartCoroutine(LoadDelay(loader, sceneOb));
        }

        private IEnumerator LoadDelay(GameLoader loader, SceneObject sceneOb)
        {
            float delay = 1f;
            while (Singleton<GlobalCam>.Instance.TransitionActive)
            {
                yield return null;
            }
            while (delay > 0f)
            {
                delay -= Time.unscaledDeltaTime;
                yield return null;
            }
            loader.LoadLevel(sceneOb);
        }


        void CreateLoadingBaldiHead(Transform parent, Vector3 localPosition, List<Image> list)
        {
            Image baldiHead = new GameObject("BaldiHead").AddComponent<Image>();
            baldiHead.transform.SetParent(parent, false);
            baldiHead.transform.localPosition = localPosition;
            baldiHead.rectTransform.anchorMin = Vector2.one / 2f;
            baldiHead.rectTransform.anchorMax = Vector2.one / 2f;
            baldiHead.rectTransform.sizeDelta = new Vector2(128f, 128f);
            baldiHead.sprite = RemasteredInPlusPlugin.assetMan.Get<Sprite>("BaldiHead");
            list.Add(baldiHead);
        }

        Canvas CreateLoadingCanvas()
        {
            Canvas canvas = UIHelpers.CreateBlankUIScreen("LoadingScreen", false);
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.gameObject.SetActive(false);
            canvas.worldCamera = Singleton<GlobalCam>.Instance.Cam;
            AutoCursorLocker autoLocker = canvas.gameObject.AddComponent<AutoCursorLocker>();
            Image bgImage = new GameObject("BG").AddComponent<Image>();
            bgImage.transform.SetParent(canvas.transform, false);
            bgImage.transform.localPosition = new Vector3(0f, 0f, 0f);
            bgImage.rectTransform.anchorMin = Vector2.one / 2f;
            bgImage.rectTransform.anchorMax = Vector2.one / 2f;
            bgImage.rectTransform.sizeDelta = new Vector2(480f, 360f);

            Transform facesTransform = new GameObject("Faces").transform;
            facesTransform.SetParent(canvas.transform, false);
            facesTransform.localPosition = Vector3.zero;
            List<Image> baldiHeads = new List<Image>();
            CreateLoadingBaldiHead(facesTransform, new Vector3(0f, 0f, 0f), baldiHeads);
            CreateLoadingBaldiHead(facesTransform, new Vector3(-96f, -96f, 0f), baldiHeads);
            CreateLoadingBaldiHead(facesTransform, new Vector3(-96f, 96f, 0f), baldiHeads);
            CreateLoadingBaldiHead(facesTransform, new Vector3(96f, 96f, 0f), baldiHeads);
            CreateLoadingBaldiHead(facesTransform, new Vector3(96f, -96f, 0f), baldiHeads);
            CreateLoadingBaldiHead(facesTransform, new Vector3(-192f, 0f, 0f), baldiHeads);
            CreateLoadingBaldiHead(facesTransform, new Vector3(192f, 0f, 0f), baldiHeads);
            CreateLoadingBaldiHead(facesTransform, new Vector3(192f, 192f, 0f), baldiHeads);
            CreateLoadingBaldiHead(facesTransform, new Vector3(-192f, 192f, 0f), baldiHeads);
            CreateLoadingBaldiHead(facesTransform, new Vector3(0f, 192f, 0f), baldiHeads);
            CreateLoadingBaldiHead(facesTransform, new Vector3(192f, -192f, 0f), baldiHeads);
            CreateLoadingBaldiHead(facesTransform, new Vector3(-192f, -192f, 0f), baldiHeads);
            CreateLoadingBaldiHead(facesTransform, new Vector3(0f, -192f, 0f), baldiHeads);
            CreateLoadingBaldiHead(facesTransform, new Vector3(-288f, -96f, 0f), baldiHeads);
            CreateLoadingBaldiHead(facesTransform, new Vector3(-288f, 96f, 0f), baldiHeads);
            CreateLoadingBaldiHead(facesTransform, new Vector3(-384f, 0f, 0f), baldiHeads);
            CreateLoadingBaldiHead(facesTransform, new Vector3(-384f, 192f, 0f), baldiHeads);
            CreateLoadingBaldiHead(facesTransform, new Vector3(-384f, -192f, 0f), baldiHeads);
            CreateLoadingBaldiHead(facesTransform, new Vector3(-96f, 288f, 0f), baldiHeads);
            CreateLoadingBaldiHead(facesTransform, new Vector3(96f, 288f, 0f), baldiHeads);
            CreateLoadingBaldiHead(facesTransform, new Vector3(-288f, 288f, 0f), baldiHeads);
            CreateLoadingBaldiHead(facesTransform, new Vector3(-96f, -288f, 0f), baldiHeads);
            CreateLoadingBaldiHead(facesTransform, new Vector3(96f, -288f, 0f), baldiHeads);
            CreateLoadingBaldiHead(facesTransform, new Vector3(-288f, -288f, 0f), baldiHeads);

            ClassicLoadScreen classicLoad = canvas.gameObject.AddComponent<ClassicLoadScreen>();
            if (UnityEngine.Random.Range(0, 256) == 0)
            {
                classicLoad.theChosenOne = baldiHeads[17];
                classicLoad.badli = RemasteredInPlusPlugin.assetMan.Get<Sprite>("BadliHead");
            }
            classicLoad.faceAnchor = facesTransform.transform;

            TextMeshProUGUI loadText = UIHelpers.CreateText<TextMeshProUGUI>(BaldiFonts.ComicSans36, Singleton<LocalizationManager>.Instance.GetLocalizedText("Men_Load"), canvas.transform, Vector3.right * 0.5f);
            loadText.color = Color.green;
            loadText.alignment = TextAlignmentOptions.Center;
            loadText.rectTransform.sizeDelta = new Vector2(460f, 128f);
            loadText.transform.localPosition = Vector3.right * 0.5f;

            UIHelpers.AddBordersToCanvas(canvas);

            return canvas;
        }

        StandardMenuButton CreateStyleButton(Transform parent, ClassicStyleDefinition style, Vector3 localPosition, TMP_Text textToChange)
        {
            Image styleImage = new GameObject(style.id + "_Door").AddComponent<Image>();
            styleImage.transform.SetParent(parent, false);
            styleImage.transform.localPosition = localPosition;
            styleImage.rectTransform.anchorMin = Vector2.one / 2f;
            styleImage.rectTransform.anchorMax = Vector2.one / 2f;
            styleImage.rectTransform.sizeDelta = new Vector2(128f, 192f);
            styleImage.sprite = RemasteredInPlusPlugin.assetMan.Get<Sprite>("StyleShut");

            StandardMenuButton styleButton = styleImage.gameObject.ConvertToButton<StandardMenuButton>();
            styleButton.swapOnHigh = true;
            styleButton.unhighlightedSprite = styleImage.sprite;
            styleButton.highlightedSprite = style.hoverSprite;

            TextMeshProUGUI styleText = UIHelpers.CreateText<TextMeshProUGUI>(BaldiFonts.ComicSans12, Singleton<LocalizationManager>.Instance.GetLocalizedText(style.name), styleImage.transform, new Vector3(-28f, 32f, 0f), false);
            styleText.rectTransform.sizeDelta = new Vector2(128f, 50f);
            styleText.alignment = TextAlignmentOptions.Center;
            styleText.color = Color.black;

            styleButton.OffHighlight = new UnityEvent();
            styleButton.eventOnHigh = true;
            if (style.isWIP)
            {
                styleButton.swapOnHigh = false;
                Image wipImage = new GameObject("Back").AddComponent<Image>();
                wipImage.transform.SetParent(styleImage.transform, false);
                wipImage.transform.localPosition = Vector3.zero;
                wipImage.rectTransform.anchorMin = Vector2.one / 2f;
                wipImage.rectTransform.anchorMax = Vector2.one / 2f;
                wipImage.rectTransform.sizeDelta = new Vector2(128f, 192f);
                wipImage.sprite = RemasteredInPlusPlugin.assetMan.Get<Sprite>("StyleWIP");
                wipImage.raycastTarget = false;
                styleButton.audConfirmOverride = RemasteredInPlusPlugin.assetMan.Get<SoundObject>("RattleSound");
                styleButton.OnHighlight.AddListener(() => { textToChange.text = Singleton<LocalizationManager>.Instance.GetLocalizedText("Men_WIPStyleDesc"); });
                return styleButton;
            }

            styleButton.OnHighlight.AddListener(() => { styleText.gameObject.SetActive(false); });
            styleButton.OffHighlight.AddListener(() => { styleText.gameObject.SetActive(true); });
            styleButton.OnHighlight.AddListener(() => { textToChange.text = Singleton<LocalizationManager>.Instance.GetLocalizedText(style.desc); });

            return styleButton;
        }

        Canvas CreateStyleScreen()
        {
            Canvas canvas = UIHelpers.CreateBlankUIScreen("ModeSelect", false);
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.gameObject.SetActive(false);
            canvas.worldCamera = Singleton<GlobalCam>.Instance.Cam;
            CursorInitiator cri = canvas.gameObject.AddComponent<CursorInitiator>();
            cri.graphicRaycaster = canvas.gameObject.GetComponent<GraphicRaycaster>();
            cri.cursorPre = MultiGamePlugin.assetMan.Get<CursorController>("cursorController");
            Image bgImage = new GameObject("BG").AddComponent<Image>();
            bgImage.transform.SetParent(canvas.transform, false);
            bgImage.transform.localPosition = new Vector3(0f, 0f, 0f);
            bgImage.rectTransform.anchorMin = Vector2.one / 2f;
            bgImage.rectTransform.anchorMax = Vector2.one / 2f;
            bgImage.rectTransform.sizeDelta = new Vector2(480f, 360f);
            bgImage.sprite = RemasteredInPlusPlugin.assetMan.Get<Sprite>("UnderConstruction");

            ModeSelector modeSelect = canvas.gameObject.AddComponent<ModeSelector>();

            Image storyModeImage = new GameObject("PlayStoryMode").AddComponent<Image>();
            storyModeImage.transform.SetParent(canvas.transform, false);
            storyModeImage.transform.localPosition = new Vector3(-160f, 96f, 0f);
            storyModeImage.rectTransform.anchorMin = Vector2.one / 2f;
            storyModeImage.rectTransform.anchorMax = Vector2.one / 2f;
            storyModeImage.rectTransform.sizeDelta = new Vector2(128f, 128f);
            storyModeImage.sprite = RemasteredInPlusPlugin.assetMan.Get<Sprite>("StoryMode");
            StandardMenuButton storyModeButton = storyModeImage.gameObject.ConvertToButton<StandardMenuButton>();
            storyModeButton.swapOnHigh = true;
            storyModeButton.unhighlightedSprite = storyModeImage.sprite;
            storyModeButton.highlightedSprite = RemasteredInPlusPlugin.assetMan.Get<Sprite>("StoryModeHover");

            storyModeButton.OnPress.AddListener(() =>
            {
                modeSelect.LoadCurrent();
            });

            Image endlessModeImage = new GameObject("PlayEndlessMode").AddComponent<Image>();
            endlessModeImage.transform.SetParent(canvas.transform, false);
            endlessModeImage.transform.localPosition = new Vector3(160f, 96f, 0f);
            endlessModeImage.rectTransform.anchorMin = Vector2.one / 2f;
            endlessModeImage.rectTransform.anchorMax = Vector2.one / 2f;
            endlessModeImage.rectTransform.sizeDelta = new Vector2(128f, 128f);
            endlessModeImage.sprite = RemasteredInPlusPlugin.assetMan.Get<Sprite>("EndlessMode");
            StandardMenuButton endlessModeButton = endlessModeImage.gameObject.ConvertToButton<StandardMenuButton>();
            endlessModeButton.swapOnHigh = true;
            endlessModeButton.unhighlightedSprite = endlessModeImage.sprite;
            endlessModeButton.highlightedSprite = RemasteredInPlusPlugin.assetMan.Get<Sprite>("EndlessModeHover");
            endlessModeButton.audConfirmOverride = RemasteredInPlusPlugin.assetMan.Get<SoundObject>("NotYet");

            Image currentStyle = new GameObject("CurrentStyle").AddComponent<Image>();
            currentStyle.transform.SetParent(canvas.transform, false);
            currentStyle.transform.localPosition = new Vector3(0f, 96f, 0f);
            currentStyle.rectTransform.anchorMin = Vector2.one / 2f;
            currentStyle.rectTransform.anchorMax = Vector2.one / 2f;
            currentStyle.rectTransform.sizeDelta = new Vector2(128f, 128f);
            currentStyle.sprite = RemasteredInPlusPlugin.assetMan.Get<Sprite>("ChalkBlank16");

            TextMeshProUGUI styleText = UIHelpers.CreateText<TextMeshProUGUI>(BaldiFonts.ComicSans24, "Sigma\nStyle", currentStyle.transform, Vector3.zero);
            styleText.rectTransform.sizeDelta = new Vector2(128f, 128f);
            styleText.alignment = TextAlignmentOptions.Center;

            AddBackButton(canvas.transform, () =>
            {
                Singleton<GlobalCam>.Instance.Transition(UiTransition.Dither, 0.033333f);
                modeSelectCanvas.gameObject.SetActive(false);
                styleSelectCanvas.gameObject.SetActive(true);
            });

            modeSelect.styleText = styleText;

            UIHelpers.AddBordersToCanvas(canvas);

            return canvas;
        }


        Transform styleSlideTransform;
        GameObject swipeLeftObj;
        GameObject swipeRightObj;
        float currentTargetSlideX;
        int currentPage = 0;
        IEnumerator SlideToPos(float time, float targetX)
        {
            currentTargetSlideX = targetX;
            float currentLerp = 0f;
            Vector3 startPos = styleSlideTransform.transform.localPosition;
            Vector3 targetPos = Vector3.left * currentTargetSlideX;
            while (currentLerp < 1f)
            {
                currentLerp += Time.unscaledDeltaTime / time;
                styleSlideTransform.transform.localPosition = Vector3.Lerp(startPos, targetPos, EaseBack(currentLerp));
                yield return null;
            }
            styleSlideTransform.transform.localPosition = targetPos;
        }



        float EaseBack(float x)
        {
            return 1f - (1f - x) * (1f - x);
        }

        IEnumerator currentSlide;
        void ChangeStylePage(int amount)
        {
            int oldPage = currentPage;
            currentPage = Mathf.Clamp(currentPage + amount, 0, Mathf.CeilToInt(RemasteredInPlusPlugin.styles.Count / 3f) - 1);
            swipeLeftObj.SetActive(currentPage != 0);
            swipeRightObj.SetActive((currentPage != (Mathf.CeilToInt(RemasteredInPlusPlugin.styles.Count / 3f) - 1)));
            if (oldPage == currentPage) return;
            if (currentSlide != null)
            {
                StopCoroutine(currentSlide);
            }
            currentSlide = SlideToPos(1f, (currentPage * 3) * 160f);
            StartCoroutine(currentSlide);
        }

        Canvas CreateStyleSelect()
        {
            Canvas canvas = UIHelpers.CreateBlankUIScreen("ClassicMenu", false);
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.gameObject.SetActive(false);
            canvas.worldCamera = Singleton<GlobalCam>.Instance.Cam;
            CursorInitiator cri = canvas.gameObject.AddComponent<CursorInitiator>();
            cri.graphicRaycaster = canvas.gameObject.GetComponent<GraphicRaycaster>();
            cri.cursorPre = MultiGamePlugin.assetMan.Get<CursorController>("cursorController");
            Image bgImage = new GameObject("BG").AddComponent<Image>();
            bgImage.transform.SetParent(canvas.transform, false);
            bgImage.transform.localPosition = new Vector3(0f, 0f, 0f);
            bgImage.rectTransform.anchorMin = Vector2.one / 2f;
            bgImage.rectTransform.anchorMax = Vector2.one / 2f;
            bgImage.rectTransform.sizeDelta = new Vector2(480f, 360f);

            Image baldiTalk = new GameObject("BaldiTalk").AddComponent<Image>();
            baldiTalk.transform.SetParent(canvas.transform, false);
            baldiTalk.transform.localPosition = new Vector3(-176f, -116f, 0f);
            baldiTalk.rectTransform.anchorMin = Vector2.one / 2f;
            baldiTalk.rectTransform.anchorMax = Vector2.one / 2f;
            baldiTalk.rectTransform.sizeDelta = new Vector2(128f, 128f);
            baldiTalk.sprite = RemasteredInPlusPlugin.assetMan.Get<Sprite>("BaldiMenuTalk");

            string desc = Singleton<LocalizationManager>.Instance.GetLocalizedText("Men_StyleDesc");
            if (RemasteredInPlusPlugin.styles.Count <= 9)
            {
                desc = desc.Replace("%", Singleton<LocalizationManager>.Instance.GetLocalizedText("Men_StyleDescNum" + RemasteredInPlusPlugin.styles.Count));
            }
            else
            {
                desc = desc.Replace("%", Singleton<LocalizationManager>.Instance.GetLocalizedText("Men_StyleDescNumAbove"));
            }

            TextMeshProUGUI styleText = UIHelpers.CreateText<TextMeshProUGUI>(BaldiFonts.ComicSans24, desc, canvas.transform, new Vector3(64f, -96f, 0f), false);
            styleText.rectTransform.sizeDelta = new Vector2(340f, 128f);
            styleText.alignment = TextAlignmentOptions.Top;
            styleText.color = Color.black;

            Transform styleContainer = new GameObject("StyleContainer").transform;
            styleContainer.transform.SetParent(canvas.transform, false);
            styleContainer.transform.localPosition = Vector3.zero;
            styleContainer.transform.localScale = Vector3.one;

            //160
            styleSlideTransform = styleContainer.transform;

            Image slideImageLeft = new GameObject("SlideArrowLeft").AddComponent<Image>();
            slideImageLeft.transform.SetParent(canvas.transform, false);
            slideImageLeft.transform.localPosition = new Vector3(-224f, 64f, 0f);
            slideImageLeft.rectTransform.anchorMin = Vector2.one / 2f;
            slideImageLeft.rectTransform.anchorMax = Vector2.one / 2f;
            slideImageLeft.rectTransform.sizeDelta = new Vector2(32f, 32f);
            slideImageLeft.sprite = RemasteredInPlusPlugin.assetMan.Get<Sprite>("MenuArrowLeft");

            Image slideImageRight = new GameObject("SlideArrowRight").AddComponent<Image>();
            slideImageRight.transform.SetParent(canvas.transform, false);
            slideImageRight.transform.localPosition = new Vector3(224f, 64f, 0f);
            slideImageRight.rectTransform.anchorMin = Vector2.one / 2f;
            slideImageRight.rectTransform.anchorMax = Vector2.one / 2f;
            slideImageRight.rectTransform.sizeDelta = new Vector2(32f, 32f);
            slideImageRight.sprite = RemasteredInPlusPlugin.assetMan.Get<Sprite>("MenuArrowRight");
            StandardMenuButton slideArrowLeft = slideImageLeft.gameObject.ConvertToButton<StandardMenuButton>();
            slideArrowLeft.swapOnHigh = true;
            slideArrowLeft.unhighlightedSprite = RemasteredInPlusPlugin.assetMan.Get<Sprite>("MenuArrowLeft");
            slideArrowLeft.highlightedSprite = RemasteredInPlusPlugin.assetMan.Get<Sprite>("MenuArrowLeftHighlight");
            slideArrowLeft.OnPress.AddListener(() => { ChangeStylePage(-1); });

            StandardMenuButton slideArrowRight = slideImageRight.gameObject.ConvertToButton<StandardMenuButton>();
            slideArrowRight.swapOnHigh = true;
            slideArrowRight.unhighlightedSprite = RemasteredInPlusPlugin.assetMan.Get<Sprite>("MenuArrowRight");
            slideArrowRight.highlightedSprite = RemasteredInPlusPlugin.assetMan.Get<Sprite>("MenuArrowRightHighlight");
            slideArrowRight.OnPress.AddListener(() => { ChangeStylePage(1); });

            swipeLeftObj = slideArrowLeft.gameObject;
            swipeRightObj = slideArrowRight.gameObject;

            ChangeStylePage(0);

            for (int i = 0; i < RemasteredInPlusPlugin.styles.Count; i++)
            {
                ClassicStyleDefinition styleDef = RemasteredInPlusPlugin.styles[i];
                StandardMenuButton stm = CreateStyleButton(styleContainer.transform, styleDef, new Vector3(-134f + (i * 160f), 64f, 0f), styleText);
                if (styleDef.isWIP) continue;
                stm.OnPress.AddListener(() =>
                {
                    Singleton<GlobalCam>.Instance.Transition(UiTransition.Dither, 0.033333f);
                    styleSelectCanvas.gameObject.SetActive(false);
                    modeSelectCanvas.gameObject.SetActive(true);
                    modeSelectCanvas.GetComponent<ModeSelector>().Initialize(styleDef);
                });
            }

            AddBackButton(canvas.transform, () =>
            {
                Singleton<GlobalCam>.Instance.Transition(UiTransition.Dither, 0.033333f);
                styleSelectCanvas.gameObject.SetActive(false);
                menuCanvas.gameObject.SetActive(true);
            });
            UIHelpers.AddBordersToCanvas(canvas);
            return canvas;
        }


        StandardMenuButton AddBackButton(Transform parent, UnityAction evnt)
        {
            Image backImage = new GameObject("Back").AddComponent<Image>();
            backImage.transform.SetParent(parent, false);
            backImage.rectTransform.pivot = Vector2.zero;
            backImage.transform.localPosition = new Vector3(-240f, 148f, 0f);
            backImage.rectTransform.anchorMin = Vector2.one / 2f;
            backImage.rectTransform.anchorMax = Vector2.one / 2f;
            backImage.rectTransform.sizeDelta = new Vector2(32f, 32f);
            backImage.sprite = RemasteredInPlusPlugin.assetMan.Get<Sprite>("BackArrow");

            StandardMenuButton backButton = backImage.gameObject.ConvertToButton<StandardMenuButton>();

            backButton.swapOnHigh = true;
            backButton.unhighlightedSprite = backImage.sprite;
            backButton.highlightedSprite = RemasteredInPlusPlugin.assetMan.Get<Sprite>("BackArrowHighlight");

            backButton.OnPress.AddListener(evnt);

            return backButton;
        }

        StandardMenuButton CreateMenuButton(Transform parent, string name, string text, Vector3 localPosition)
        {
            Image mainButton = new GameObject(name).AddComponent<Image>();
            mainButton.transform.SetParent(parent, false);
            mainButton.transform.localPosition = new Vector3(0f, 0f, 0f);
            mainButton.rectTransform.anchorMin = Vector2.one / 2f;
            mainButton.rectTransform.anchorMax = Vector2.one / 2f;
            mainButton.rectTransform.sizeDelta = new Vector2(140f, 38f);
            mainButton.color = Color.clear;
            TextMeshProUGUI textObj = UIHelpers.CreateText<TextMeshProUGUI>(BaldiFonts.ComicSans24, text, mainButton.transform, Vector3.zero, false);
            textObj.rectTransform.sizeDelta = new Vector2(200f, 40f);
            textObj.alignment = TextAlignmentOptions.Center;


            mainButton.transform.localPosition = localPosition;
            StandardMenuButton but = mainButton.gameObject.ConvertToButton<StandardMenuButton>();
            but.text = textObj;
            but.underlineOnHigh = true;
            return but;
        }

        Canvas CreateMenu()
        {
            Canvas canvas = UIHelpers.CreateBlankUIScreen("ClassicMenu", false);
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.gameObject.SetActive(false);
            canvas.worldCamera = Singleton<GlobalCam>.Instance.Cam;
            CursorInitiator cri = canvas.gameObject.AddComponent<CursorInitiator>();
            cri.graphicRaycaster = canvas.gameObject.GetComponent<GraphicRaycaster>();
            cri.cursorPre = MultiGamePlugin.assetMan.Get<CursorController>("cursorController");
            Image bgImage = new GameObject("BG").AddComponent<Image>();
            bgImage.transform.SetParent(canvas.transform, false);
            bgImage.transform.localPosition = new Vector3(0f, 0f, 0f);
            bgImage.rectTransform.anchorMin = Vector2.one / 2f;
            bgImage.rectTransform.anchorMax = Vector2.one / 2f;
            bgImage.rectTransform.sizeDelta = new Vector2(480f, 360f);
            bgImage.sprite = RemasteredInPlusPlugin.assetMan.Get<Sprite>("ChalkBackground");
            CreateMenuButton(canvas.transform, "Play", "Play!", new Vector3(0f, 96f, 0f)).OnPress.AddListener(() =>
            {
                Singleton<GlobalCam>.Instance.Transition(UiTransition.Dither, 0.033333f);
                styleSelectCanvas.gameObject.SetActive(true);
                menuCanvas.gameObject.SetActive(false);
            });
            CreateMenuButton(canvas.transform, "Options", "Options", new Vector3(0f, 32f, 0f)).OnPress.AddListener(() => { OpenOptionsMenu(); });
            CreateMenuButton(canvas.transform, "HowTo", "How To Play", new Vector3(0f, -32f, 0f)).audConfirmOverride = RemasteredInPlusPlugin.assetMan.Get<SoundObject>("NotYet");
            CreateMenuButton(canvas.transform, "Credits", "Credits", new Vector3(0f, -96f, 0f)).audConfirmOverride = RemasteredInPlusPlugin.assetMan.Get<SoundObject>("NotYet");

            AddBackButton(canvas.transform, () =>
            {
                Singleton<GlobalCam>.Instance.Transition(UiTransition.Dither, 0.033333f);
                titleScreenCanvas.gameObject.SetActive(true);
                menuCanvas.gameObject.SetActive(false);
            });

            UIHelpers.AddBordersToCanvas(canvas);

            return canvas;
        }

        public override void CreateTitleScreen()
        {
            Canvas canvas = UIHelpers.CreateBlankUIScreen("TitleScreen", false);
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.gameObject.SetActive(false);
            canvas.worldCamera = Singleton<GlobalCam>.Instance.Cam;
            CursorInitiator cri = canvas.gameObject.AddComponent<CursorInitiator>();
            cri.graphicRaycaster = canvas.gameObject.GetComponent<GraphicRaycaster>();
            cri.cursorPre = MultiGamePlugin.assetMan.Get<CursorController>("cursorController"); //dont think i should be doing this?
            Image titleImage = new GameObject("Title").AddComponent<Image>();
            titleImage.transform.SetParent(canvas.transform, false);
            titleImage.transform.localPosition = new Vector3(0f, 0f, 0f);
            titleImage.rectTransform.anchorMin = Vector2.one / 2f;
            titleImage.rectTransform.anchorMax = Vector2.one / 2f;
            titleImage.rectTransform.sizeDelta = new Vector2(480f, 360f);
            titleImage.sprite = RemasteredInPlusPlugin.assetMan.Get<Sprite>("titleScreen");

            // create copyright and version texts

            // what the fuck
            TextMeshProUGUI copyrightText = UIHelpers.CreateText<TextMeshProUGUI>(BaldiFonts.ComicSans24, "©2022 Basically Games", canvas.transform, new Vector3(0f, 0f, 0f), false);
            copyrightText.color = Color.black;
            copyrightText.rectTransform.sizeDelta = new Vector2(460f, 50f);
            copyrightText.alignment = TextAlignmentOptions.TopRight;
            copyrightText.rectTransform.anchorMin = new Vector2(0.5f, 0f);
            copyrightText.rectTransform.anchorMax = new Vector2(0.5f, 0f);
            copyrightText.rectTransform.anchoredPosition = new Vector2(0f, -12f);
            copyrightText.rectTransform.offsetMax = new Vector2(230f, 38f);
            copyrightText.rectTransform.offsetMin = new Vector2(-230f, -12f);
            //copyrightText.transform.localPosition = new Vector3(0f -192f, 0f);

            TextMeshProUGUI versionText = UIHelpers.CreateText<TextMeshProUGUI>(BaldiFonts.ComicSans12, "Reimplemented 0.2", canvas.transform, new Vector3(-198f, 156f, 0f), false);
            versionText.color = new Color(0.502f, 0.502f, 0.502f, 1f);
            versionText.rectTransform.sizeDelta = new Vector2(80f, 50f);
            versionText.alignment = TextAlignmentOptions.TopLeft;


            // play button
            Image playImage = new GameObject("Play").AddComponent<Image>();
            playImage.transform.SetParent(canvas.transform, false);
            playImage.transform.localPosition = new Vector3(101.6667f, -108.3333f, 0f);
            playImage.rectTransform.anchorMin = Vector2.one / 2f;
            playImage.rectTransform.anchorMax = Vector2.one / 2f;
            playImage.rectTransform.sizeDelta = new Vector2(128f, 64f);
            playImage.sprite = RemasteredInPlusPlugin.assetMan.Get<Sprite>("PlayButton");
            StandardMenuButton playButton = playImage.gameObject.ConvertToButton<StandardMenuButton>();
            playButton.swapOnHigh = true;
            playButton.unhighlightedSprite = playImage.sprite;
            playButton.highlightedSprite = RemasteredInPlusPlugin.assetMan.Get<Sprite>("PlayButtonHover");


            // exit button
            Image exitImage = new GameObject("Exit").AddComponent<Image>();
            exitImage.transform.SetParent(canvas.transform, false);
            exitImage.transform.localPosition = new Vector3(-240f, -116f, 0f);
            exitImage.rectTransform.anchorMin = Vector2.one / 2f;
            exitImage.rectTransform.anchorMax = Vector2.one / 2f;
            exitImage.rectTransform.pivot = new Vector2(0f,1f);
            exitImage.rectTransform.sizeDelta = new Vector2(64f, 64f);
            exitImage.sprite = RemasteredInPlusPlugin.assetMan.Get<Sprite>("ExitTransparent");

            StandardMenuButton exitButton = exitImage.gameObject.ConvertToButton<StandardMenuButton>();
            exitButton.swapOnHigh = true;
            exitButton.unhighlightedSprite = exitImage.sprite;
            exitButton.highlightedSprite = RemasteredInPlusPlugin.assetMan.Get<Sprite>("Exit");
            exitButton.OnPress.AddListener(() => { Application.Quit(); });


            // start title screen
            cri.Inititate();
            CursorController.Instance.transform.SetAsLastSibling();
            canvas.gameObject.SetActive(true);
            UIHelpers.AddBordersToCanvas(canvas);

            Image blackImage = new GameObject("BLACK").AddComponent<Image>();
            blackImage.transform.SetParent(canvas.transform, false);
            blackImage.transform.localPosition = new Vector3(0f, 0f, 0f);
            blackImage.rectTransform.anchorMin = Vector2.one / 2f;
            blackImage.rectTransform.anchorMax = Vector2.one / 2f;
            blackImage.rectTransform.sizeDelta = new Vector2(480f, 360f);
            blackImage.color = Color.black;
            Singleton<GlobalCam>.Instance.Transition(UiTransition.Dither, 0.0667f);
            GameObject.Destroy(blackImage.gameObject);

            titleScreenCanvas = canvas;

            menuCanvas = CreateMenu();
            styleSelectCanvas = CreateStyleSelect();
            modeSelectCanvas = CreateStyleScreen();
            loadingCanvas = CreateLoadingCanvas();
            playButton.OnPress.AddListener(() =>
            {
                Singleton<GlobalCam>.Instance.Transition(UiTransition.Dither, 0.033333f);
                titleScreenCanvas.gameObject.SetActive(false);
                menuCanvas.gameObject.SetActive(true);
            });

            Singleton<MusicManager>.Instance.PlayMidi("titleFixed", false);
            AudioManager audMan = gameObject.AddComponent<AudioManager>();
            audMan.audioDevice = gameObject.AddComponent<AudioSource>();
            audMan.useUnscaledPitch = true;
            audMan.positional = false;
            StartCoroutine(WaitBeforePlaying(audMan));
        }

        IEnumerator WaitBeforePlaying(AudioManager audMan)
        {
            yield return new WaitForSeconds(1.5f);
            audMan.PlaySingle(RemasteredInPlusPlugin.assetMan.Get<SoundObject>("BaldiMenuIntro"));
        }

        public override void OpenOptionsMenu()
        {
            Singleton<GlobalCam>.Instance.Transition(UiTransition.Dither, 0.033333f);
            menuCanvas.gameObject.SetActive(false);
            base.OpenOptionsMenu();
        }

        public override UnityAction RerouteOptionsButton()
        {
            return () =>
            {
                Singleton<GlobalCam>.Instance.Transition(UiTransition.Dither, 0.033333f);
                optionsMenu.gameObject.SetActive(false);
                menuCanvas.gameObject.SetActive(true);
            };
        }
    }
}
