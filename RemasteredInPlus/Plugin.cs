using BepInEx;
using HarmonyLib;
using MTM101BaldAPI;
using MTM101BaldAPI.AssetTools;
using MTM101BaldAPI.Components;
using MTM101BaldAPI.Reflection;
using MTM101BaldAPI.Registers;
using MTM101BaldAPI.UI;
using PlusStudioLevelFormat;
using PlusStudioLevelLoader;
using PlusMultiGame;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Events;
using UnityEngine.UI;
using static UnityEngine.UI.Image;
using MTM101BaldAPI.Components.Animation;
using MTM101BaldAPI.PlusExtensions;
using BepInEx.Bootstrap;
using RemasteredInPlus.EditorSupport;

namespace RemasteredInPlus
{
    [BepInDependency("mtm101.rulerp.bbplus.baldidevapi")]
    [BepInDependency("mtm101.rulerp.baldiplus.levelstudioloader", BepInDependency.DependencyFlags.HardDependency)]
    [BepInDependency("mtm101.rulerp.baldiplus.levelstudio", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInPlugin("mtm101.rulerp.bbplus.remasteredinplus", "Classic Reimplemented", "0.0.0.0")]
    public class RemasteredInPlusPlugin : BaseUnityPlugin
    {

        public static RemasteredInPlusPlugin Instance;

        public static ClassicGameManager mainGameManager;
        public static AssetManager assetMan = new AssetManager();
        public static ElevatorScreen elevatorScreen;
        public static CoreGameManager coreGamePrefab;

        internal static bool trackingCoroutines = false;
        internal static List<Coroutine> foundCoroutines = new List<Coroutine>();

        public static void ApplyPlayerMods(PlayerManager pm)
        {
            PlayerMovementStatModifier stat = pm.GetMovementStatModifier();
            stat.baseStats["walkSpeed"] = 10f;
            stat.baseStats["runSpeed"] = 16f;
            pm.itm.defaultInventorySize = 3;
            pm.itm.UpdateTargetInventorySize();
        }

        public static void StartTrackingCoroutines()
        {
            foundCoroutines.Clear();
            trackingCoroutines = true;
        }

        public static List<Coroutine> StopTrackingCoroutines()
        {
            List<Coroutine> newCoros = new List<Coroutine>(foundCoroutines);
            trackingCoroutines = false;
            foundCoroutines.Clear();
            return newCoros;
        }

        public Dictionary<string, SceneObject> sceneObj = new Dictionary<string, SceneObject>();
        void Awake()
        {
            Instance = this;
            Harmony harmony = new Harmony("mtm101.rulerp.bbplus.remasteredinplus");
            LoadingEvents.RegisterOnAssetsLoaded(this.Info, LoadStuff(), LoadingEventOrder.Pre);
            harmony.PatchAllConditionals();
            AssetLoader.LocalizationFromMod(this);
        }

        /*public void LoadLevel(string obj)
        {
            GameLoader loader = new GameObject("GameLoader").AddComponent<GameLoader>();
            ElevatorScreen screen = GameObject.Instantiate<ElevatorScreen>(elevatorScreen);
            loader.cgmPre = coreGamePrefab;
            loader.Initialize(0);
            loader.AssignElevatorScreen(screen);
            loader.LoadLevel(sceneObj[obj]);
            screen.Initialize();
            loader.SetSave(false); //no saving!
        }*/

        SceneObject AddLevelAsset(string name, BaseGameManager manager)
        {
            string mapPath = Path.Combine(AssetLoader.GetModPath(this), "Maps");
            BinaryReader reader = new BinaryReader(File.OpenRead(Path.Combine(mapPath, name + ".bpl")));
            sceneObj.Add(name, LevelImporter.CreateSceneObject(BaldiLevel.Read(reader)));
            sceneObj[name].name = name + "StyleScene";
            sceneObj[name].manager = manager;
            sceneObj[name].levelAsset.name = name + "LevelAsset";
            sceneObj[name].extraAsset.name = name + "ExtraAsset";
            Debug.Log("Clearing: " + sceneObj[name].levelAsset.lights.RemoveAll(x => x.color == new Color(0f, 0f, 0f, 0f)));
            reader.Close();
            return sceneObj[name];
        }

        T CreateCharacterDuplicate<T>(T toClone) where T : NPC
        {
            GameObject dummyObj = new GameObject();
            dummyObj.SetActive(false);
            T newNpc = GameObject.Instantiate<T>(toClone, dummyObj.transform);
            newNpc.gameObject.ConvertToPrefab(true);
            Destroy(dummyObj);
            return newNpc;
        }

        T2 CreateCharacterDuplicateWithDifferentClass<T, T2>(T originalType) where T : NPC where T2 : T
        {
            T originalScript = CreateCharacterDuplicate<T>(originalType);
            T2 newScript = originalScript.gameObject.AddComponent<T2>();
            // transfer the data
            List<FieldInfo> foes = new List<FieldInfo>();
            foes.AddRange(typeof(T).GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.FlattenHierarchy));
            foes.AddRange(typeof(NPC).GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.FlattenHierarchy));
            foes = foes.Distinct().ToList();
            foreach (FieldInfo fo in foes)
            {
                fo.SetValue(newScript, fo.GetValue(originalScript));
            }
            originalScript.gameObject.GetComponent<Looker>().ReflectionSetVariable("npc", newScript);
            originalScript.gameObject.GetComponent<Navigator>().ReflectionSetVariable("npc", newScript);
            DestroyImmediate(originalScript);
            return newScript;
        }

        static Image CreateImage(Transform parent)
        {
            Image image = new GameObject().AddComponent<Image>();
            image.gameObject.layer = LayerMask.NameToLayer("UI");
            image.transform.SetParent(parent);
            image.gameObject.transform.localScale = Vector3.one;
            return image;
        }

        public static Sprite[] happyBaldiFrames;

        public static Sprite[] angryBaldiFrames;

        public static string yctpThemeMidi;

        public static List<YCTPCode> codes = new List<YCTPCode>();

        public static void AddYCTPCode(string code, Action<YCTP> action)
        {
            codes.Add(new YCTPCode()
            {
                action=action,
                code=code
            });
        }

        public static List<ClassicStyleDefinition> styles = new List<ClassicStyleDefinition>();

        public static void AddStyle(ClassicStyleDefinition def)
        {
            styles.Add(def);
        }

        static void AddCodes()
        {
            AddYCTPCode("09241993", (yctp) =>
            {
                Application.OpenURL("https://gamebanana.com/mods/542418");
                yctp.problemText.text = "Seriously?";
                Application.Quit();
            });
            AddYCTPCode("10181996", (yctp) =>
            {
                yctp.problemText.text = "I don't feel like fixing authentic mode yet...";
            });
            AddYCTPCode("11211994", (yctp) =>
            {
                if (yctp.cbm.spoopMode)
                {
                    yctp.problemText.text = "when the placeholder chaos mode is UNAVAILABLE!!";
                    return;
                }
                yctp.problemText.text = "Mom can we have chaos mode?\nChaos mode at home:";
                NPC bald = yctp.cbm.Ec.npcsToSpawn.First(x => x.Character == Character.Baldi);
                for (int i = 0; i < yctp.cbm.Ec.npcsToSpawn.Count; i++)
                {
                    yctp.cbm.Ec.npcsToSpawn[i] = bald;
                }

            });
            AddYCTPCode("10241994", (yctp) =>
            {
                yctp.problemText.text = "Going bananas for bananas!";
                ItemObject nana = ItemMetaStorage.Instance.FindByEnum(Items.NanaPeel).value;
                yctp.cbm.Ec.items.ForEach(x =>
                {
                    if ((x.item.itemType != Items.Quarter))
                    {
                        x.AssignItem(nana);
                    }
                });
                NanaPeelRoomFunction rf = GameObject.Instantiate<NanaPeelRoomFunction>(Resources.FindObjectsOfTypeAll<NanaPeelRoomFunction>().First(x => x.GetInstanceID() >= 0));
                yctp.cbm.Ec.rooms.ForEach(x =>
                {
                    rf.Initialize(x);
                    rf.OnGenerationFinished();
                });
                SodaMachine[] sodas = Resources.FindObjectsOfTypeAll<SodaMachine>();
                Destroy(rf.gameObject);
                SodaMachine[] ingameSodas = GameObject.FindObjectsOfType<SodaMachine>();
                ingameSodas.Do(x =>
                {
                    /*if (x.name.Contains("SodaMachine"))
                    {
                        SodaMachine templateMach = sodas.First(z => z.name == "CrazyVendingMachineBSODA");
                        x.ReflectionSetVariable("outOfStockMat", templateMach.ReflectionGetVariable("outOfStockMat"));
                        Material[] sharedMats = x.GetComponent<MeshRenderer>().sharedMaterials;
                        sharedMats[1] = templateMach.GetComponent<MeshRenderer>().sharedMaterials[1];
                        templateMach.GetComponent<MeshRenderer>().sharedMaterials = sharedMats;
                    }
                    if (x.name.Contains("ZestyMachine"))
                    {
                        SodaMachine templateMach = sodas.First(z => z.name == "CrazyVendingMachineZesty");
                        x.ReflectionSetVariable("outOfStockMat", templateMach.ReflectionGetVariable("outOfStockMat"));
                        Material[] sharedMats = x.GetComponent<MeshRenderer>().sharedMaterials;
                        sharedMats[1] = templateMach.GetComponent<MeshRenderer>().sharedMaterials[1];
                        templateMach.GetComponent<MeshRenderer>().sharedMaterials = sharedMats;
                    }*/
                    x.ReflectionSetVariable("item", nana);
                });
            });
            AddYCTPCode("315", (yctp) =>
            {
                if (yctp.cbm.spoopMode)
                {
                    yctp.problemText.text = "School is already in session...";
                    return;
                }
                yctp.problemText.text = "3:15 PM already?!";
                Singleton<CoreGameManager>.Instance.sceneObject.usesMap = true;
                NPC principal = NPCMetaStorage.Instance.Get(Character.Principal).prefabs["ClassicPrincipalAllSeeing"];
                for (int i = 0; i < yctp.cbm.Ec.npcsToSpawn.Count; i++)
                {
                    if ((yctp.cbm.Ec.npcsToSpawn[i].Character != Character.Baldi))
                    {
                        yctp.cbm.Ec.npcsToSpawn[i] = principal;
                    }
                }

                yctp.cbm.BeginSpoopMode();

                yctp.cbm.Ec.Npcs.ForEach(x =>
                {
                    if (x.Character == Character.Principal)
                    {
                        yctp.cbm.Ec.map.AddArrow(x.GetComponent<Entity>(), Color.gray);
                    }
                    if (x.Character == Character.Baldi)
                    {
                        x.transform.position = yctp.cbm.Ec.RealRoomMid(yctp.cbm.Ec.offices[0]);
                        x.GetComponent<Entity>().ExternalActivity.moveMods.Add(new MovementModifier(Vector3.zero, 0f));
                        x.GetComponent<Entity>().SetFrozen(true);
                    }
                });

                ItemObject chalk = ItemMetaStorage.Instance.FindByEnum(Items.ChalkEraser).value;
                yctp.cbm.Ec.items.ForEach(x =>
                {
                    if ((x.item.itemType != Items.ZestyBar))
                    {
                        x.AssignItem(chalk);
                    }
                });
                Singleton<CoreGameManager>.Instance.GetPlayer(0).itm.AddItem(chalk);
                Singleton<CoreGameManager>.Instance.GetPlayer(0).itm.AddItem(chalk);
                Singleton<CoreGameManager>.Instance.GetPlayer(0).itm.AddItem(chalk);
                yctp.cbm.Ec.map.CompleteMap();
                Singleton<CoreGameManager>.Instance.GetPlayer(0).RuleBreak("AfterHours", 1000000f);
            });
            AddYCTPCode("02262024", (yctp) =>
            {
                if (yctp.cbm.spoopMode)
                {
                    yctp.problemText.text = "TOoOO SloW!!";
                    return;
                }
                yctp.problemText.text = "THIIIINK FAST!";
                for (int i = 0; i < yctp.cbm.Ec.npcsToSpawn.Count; i++)
                {
                    if ((yctp.cbm.Ec.npcsToSpawn[i].Character != Character.Baldi) && (yctp.cbm.Ec.npcsToSpawn[i].Character != Character.Principal))
                    {
                        yctp.cbm.Ec.npcsToSpawn[i] = NPCMetaStorage.Instance.Get(Character.DrReflex).value;
                    }
                }
            });
        }

        // todo: investigate random freezes.

        Sprite[] yctpButtonSprites;

        YCTPButton CreateYCTPButtonBase(int spriteIndex, Vector3 position, Transform transform)
        {
            Image image = UIHelpers.CreateImage(yctpButtonSprites[spriteIndex], transform, position, false);
            image.rectTransform.anchorMax = Vector2.one / 2f;
            image.rectTransform.anchorMin = Vector2.one / 2f;
            image.transform.localPosition = position;
            YCTPButton button = image.gameObject.ConvertToButton<YCTPButton>();
            button.swapOnHigh = true;
            button.unhighlightedSprite = yctpButtonSprites[spriteIndex];
            button.highlightedSprite = yctpButtonSprites[spriteIndex + 4];
            return button;
        }

        YCTPButton CreateYCTPNumberButton(int spriteIndex, int number, Vector3 position, Transform transform, YCTP yctp)
        {
            YCTPButton button = CreateYCTPButtonBase(spriteIndex, position, transform);
            button.name = "Button_" + number;
            button.ownerYCTP = yctp;
            button.number = number;
            return button;
        }

        public static Shader tileAlphaShader => assetMan.Get<Shader>("Shader Graphs/TileStandard_AlphaClip");
        public static Material spriteBillboard => assetMan.Get<Material>("billboardMat");

        IEnumerator LoadStuff()
        {
            yield return 9 + (Chainloader.PluginInfos.ContainsKey("mtm101.rulerp.baldiplus.levelstudio") ? 1 : 0);
            yield return "Loading Textures/Audio/Midi...";
            GameObject dummyObject = new GameObject();
            dummyObject.SetActive(false);
            assetMan.AddRange<Texture2D>(AssetLoader.TexturesFromMod(this, "*.png", "Textures"));
            assetMan.Add<Sprite>("yctpSprite",AssetLoader.SpriteFromTexture2D(assetMan.Get<Texture2D>("YCTP_Base"), 1f));
            assetMan.Add<Sprite>("yctpCheck", AssetLoader.SpriteFromTexture2D(assetMan.Get<Texture2D>("YCTP_IndicatorsCheck"), 1f));
            assetMan.Add<Sprite>("yctpCross", AssetLoader.SpriteFromTexture2D(assetMan.Get<Texture2D>("YCTP_IndicatorsCross"), 1f));
            assetMan.Add<Sprite>("yctpOK", AssetLoader.SpriteFromTexture2D(assetMan.Get<Texture2D>("YCTP_ButtonBig"), 1f));
            assetMan.Add<Sprite>("yctpOKHover", AssetLoader.SpriteFromTexture2D(assetMan.Get<Texture2D>("YCTP_ButtonBigHover"), 1f));
            assetMan.Add<AudioClip>("ElectricBuzz", AssetLoader.AudioClipFromMod(this, "Sounds", "ElectricBuzz.wav"));
            assetMan.AddFromResources<Shader>();
            assetMan.AddFromResources<Mesh>();
            assetMan.Add<Material>("billboardMat", Resources.FindObjectsOfTypeAll<Material>().First(x => x.name == "SpriteStandard_Billboard"));
            assetMan.Add<Texture2D>("Ceiling", Resources.FindObjectsOfTypeAll<Texture2D>().First(x => x.name == "CeilingNoLight"));
            AudioMixerGroup effectGroup = Resources.FindObjectsOfTypeAll<AudioMixerGroup>().First(x => x.name == "Effects");
            LoopingSoundObject lso1 = ScriptableObject.CreateInstance<LoopingSoundObject>();
            lso1.clips = new AudioClip[]
            {
                AssetLoader.AudioClipFromMod(this, "Sounds", "Chaos_EarlyLoopStart.wav"),
                AssetLoader.AudioClipFromMod(this, "Sounds", "Chaos_EarlyLoop.wav")
            };
            lso1.mixer = effectGroup;
            lso1.name = "ChaosAmbience1";
            assetMan.Add<LoopingSoundObject>("ChaosAmbience1", lso1);
            LoopingSoundObject lso2 = ScriptableObject.CreateInstance<LoopingSoundObject>();
            lso2.clips = new AudioClip[]
            {
                AssetLoader.AudioClipFromMod(this, "Sounds", "Chaos_Buildup.wav"),
                AssetLoader.AudioClipFromMod(this, "Sounds", "Chaos_FinalLoop.wav")
            };
            lso2.mixer = effectGroup;
            lso2.name = "ChaosAmbience2";
            assetMan.Add<LoopingSoundObject>("ChaosAmbience2", lso2);
            assetMan.Add<Texture2D>("Wall", Resources.FindObjectsOfTypeAll<Texture2D>().First(x => x.name == "Wall"));
            yctpThemeMidi = AssetLoader.MidiFromMod("learnNew", this, "Midi", "learnNew.mid");

            // create happy baldi sprites
            happyBaldiFrames = AssetLoader.SpritesFromSpritesheet(7, 1, 1f, Vector2.one / 2f, assetMan.Get<Texture2D>("BaldiDisplaySheetHappy"));
            angryBaldiFrames = AssetLoader.SpritesFromSpritesheet(10, 2, 1f, Vector2.one / 2f, assetMan.Get<Texture2D>("BaldiDisplaySheetAngry"));
            yctpButtonSprites = AssetLoader.SpritesFromSpritesheet(8, 3, 1f, Vector2.one / 2f, assetMan.Get<Texture2D>("YCTP_ButtonSheet"));


            // create baldi soundobjects
            // TODO: make the lengths of these match 1:1 with their BBCR counterparts!
            Color baldiColor = Color.green;
            assetMan.Add<SoundObject>("baldiyctpIntro1",ObjectCreators.CreateSoundObject(AssetLoader.AudioClipFromMod(this, "Voicelines", "Baldi", "BAL_Math_Intro1.wav"), "Vfx_BAL_Math_Intro1", SoundType.Voice, baldiColor));
            assetMan.Add<SoundObject>("baldiyctpIntro2", ObjectCreators.CreateSoundObject(AssetLoader.AudioClipFromMod(this, "Voicelines", "Baldi", "BAL_Math_Intro2.wav"), "Vfx_BAL_Math_Intro2", SoundType.Voice, baldiColor));
            assetMan.Add<SoundObject>("baldiyctpIntro3", ObjectCreators.CreateSoundObject(AssetLoader.AudioClipFromMod(this, "Voicelines", "Baldi", "BAL_Math_Intro3.wav"), "Vfx_BAL_Math_Intro3", SoundType.Voice, baldiColor));

            // math operators
            assetMan.Add<SoundObject>("baldiopPlus", ObjectCreators.CreateSoundObject(AssetLoader.AudioClipFromMod(this, "Voicelines", "Baldi", "BAL_Math_Plus.wav"), "Vfx_BAL_Math_Plus", SoundType.Voice, baldiColor));
            assetMan.Add<SoundObject>("baldiopMinus", ObjectCreators.CreateSoundObject(AssetLoader.AudioClipFromMod(this, "Voicelines", "Baldi", "BAL_Math_Minus.wav"), "Vfx_BAL_Math_Minus", SoundType.Voice, baldiColor));
            assetMan.Add<SoundObject>("baldiopTimes", ObjectCreators.CreateSoundObject(AssetLoader.AudioClipFromMod(this, "Voicelines", "Baldi", "BAL_Math_Times.wav"), "Vfx_BAL_Math_Times", SoundType.Voice, baldiColor));
            assetMan.Add<SoundObject>("baldiopDivided", ObjectCreators.CreateSoundObject(AssetLoader.AudioClipFromMod(this, "Voicelines", "Baldi", "BAL_Math_Divided.wav"), "Vfx_BAL_Math_Divided", SoundType.Voice, baldiColor));
            assetMan.Add<SoundObject>("baldiopEquals", ObjectCreators.CreateSoundObject(AssetLoader.AudioClipFromMod(this, "Voicelines", "Baldi", "BAL_Math_Equals.wav"), "Vfx_BAL_Math_Equals", SoundType.Voice, baldiColor));
            assetMan.AddRange<SoundObject>(Resources.FindObjectsOfTypeAll<SoundObject>().Where(x => x.name.StartsWith("BAL_Math_")).ToArray());

            // problem
            assetMan.Add<SoundObject>("baldiProblem1", ObjectCreators.CreateSoundObject(AssetLoader.AudioClipFromMod(this, "Voicelines", "Baldi", "BAL_YCTP_Problem1.wav"), "Vfx_BAL_YCTP_Problem1", SoundType.Voice, baldiColor));
            assetMan.Add<SoundObject>("baldiProblem2", ObjectCreators.CreateSoundObject(AssetLoader.AudioClipFromMod(this, "Voicelines", "Baldi", "BAL_YCTP_Problem2.wav"), "Vfx_BAL_YCTP_Problem2", SoundType.Voice, baldiColor));
            assetMan.Add<SoundObject>("baldiProblem3", ObjectCreators.CreateSoundObject(AssetLoader.AudioClipFromMod(this, "Voicelines", "Baldi", "BAL_YCTP_Problem3.wav"), "Vfx_BAL_YCTP_Problem3", SoundType.Voice, baldiColor));

            assetMan.Add<SoundObject>("baldiNotebookDoors", ObjectCreators.CreateSoundObject(AssetLoader.AudioClipFromMod(this, "Voicelines", "Baldi", "BAL_Doors.wav"), "Vfx_BAL_Doors", SoundType.Voice, baldiColor));
            assetMan.Add<SoundObject>("baldiOhHi", ObjectCreators.CreateSoundObject(AssetLoader.AudioClipFromMod(this, "Voicelines", "Baldi", "BAL_OhHi.wav"), "Vfx_BAL_OhHi", SoundType.Voice, baldiColor));
            assetMan.Add<SoundObject>("baldiOhHiDemo", ObjectCreators.CreateSoundObject(AssetLoader.AudioClipFromMod(this, "Voicelines", "Baldi", "BAL_WelcomeDemo.wav"), "Vfx_BAL_WelcomeDemo", SoundType.Voice, baldiColor));

            // quarter dialogue
            assetMan.Add<SoundObject>("baldiQuarter1", ObjectCreators.CreateSoundObject(AssetLoader.AudioClipFromMod(this, "Voicelines", "Baldi", "BAL_GetPrize1.wav"), "Vfx_BAL_GetPrize1", SoundType.Voice, baldiColor));
            assetMan.Add<SoundObject>("baldiQuarter2", ObjectCreators.CreateSoundObject(AssetLoader.AudioClipFromMod(this, "Voicelines", "Baldi", "BAL_GetPrize2.wav"), "Vfx_BAL_GetPrize2", SoundType.Voice, baldiColor));
            assetMan.Add<SoundObject>("baldiQuarter3", ObjectCreators.CreateSoundObject(AssetLoader.AudioClipFromMod(this, "Voicelines", "Baldi", "BAL_GetPrize3.wav"), "Vfx_BAL_GetPrize3", SoundType.Voice, baldiColor));
            assetMan.Add<SoundObject>("baldiQuarter4", ObjectCreators.CreateSoundObject(AssetLoader.AudioClipFromMod(this, "Voicelines", "Baldi", "BAL_GetPrize4.wav"), "Vfx_BAL_GetPrize4", SoundType.Voice, baldiColor));
            assetMan.Add<SoundObject>("baldiQuarter5", ObjectCreators.CreateSoundObject(AssetLoader.AudioClipFromMod(this, "Voicelines", "Baldi", "BAL_GetPrize5.wav"), "Vfx_BAL_GetPrize5", SoundType.Voice, baldiColor));
            assetMan.Add<SoundObject>("baldiQuarter6", ObjectCreators.CreateSoundObject(AssetLoader.AudioClipFromMod(this, "Voicelines", "Baldi", "BAL_GetPrize6.wav"), "Vfx_BAL_GetPrize6", SoundType.Voice, baldiColor));

            SoundObject introSound = ObjectCreators.CreateSoundObject(AssetLoader.AudioClipFromMod(this, "Voicelines", "Baldi", "BAL_MenuIntro.wav"), "Vfx_BAL_MenuIntro1", SoundType.Voice, baldiColor);

            introSound.additionalKeys = new SubtitleTimedKey[]
            {
                new SubtitleTimedKey()
                {
                    key="Vfx_BAL_MenuIntro2",
                    encrypted=false,
                    time = 4.5f
                }
            };
            assetMan.Add<SoundObject>("BaldiMenuIntro", introSound);

            SoundObject allNotebooksSound = ObjectCreators.CreateSoundObject(AssetLoader.AudioClipFromMod(this, "Voicelines", "Baldi", "BAL_AllNotebooksNorm.wav"), "Vfx_BAL_AllNotebooks1", SoundType.Voice, baldiColor);

            allNotebooksSound.additionalKeys = new SubtitleTimedKey[]
            {
                new SubtitleTimedKey()
                {
                    key="Vfx_BAL_AllNotebooks2",
                    encrypted=false,
                    time = 5.35f
                },
                new SubtitleTimedKey()
                {
                    key="Vfx_BAL_AllNotebooks3",
                    encrypted=false,
                    time = 8.65f
                },
                new SubtitleTimedKey()
                {
                    key="Vfx_BAL_AllNotebooks4",
                    encrypted=false,
                    time = 13.25f
                }
            };
            assetMan.Add<SoundObject>("AllNotebooksNormal", allNotebooksSound);

            // create title screen assets
            assetMan.Add<Sprite>("titleScreen", AssetLoader.SpriteFromMod(this, Vector2.one / 2f, 1f, "Textures", "Menus", "Title_Remastered.png"));
            assetMan.Add<Sprite>("UnderConstruction", AssetLoader.SpriteFromMod(this, Vector2.one / 2f, 1f, "Textures", "Menus", "UnderConstruction.png"));

            assetMan.Add<Sprite>("PlayButton", AssetLoader.SpriteFromMod(this, Vector2.one / 2f, 1f, "Textures", "Menus", "PlayButton.png"));
            assetMan.Add<Sprite>("PlayButtonHover", AssetLoader.SpriteFromMod(this, Vector2.one / 2f, 1f, "Textures", "Menus", "PlayButtonHover.png"));

            assetMan.Add<Sprite>("ChalkBackground", AssetLoader.SpriteFromMod(this, Vector2.one / 2f, 1f, "Textures", "Menus", "ChalkWMath480_256c.png"));

            assetMan.Add<Sprite>("BaldiMenuTalk", AssetLoader.SpriteFromMod(this, Vector2.one / 2f, 1f, "Textures", "Menus", "BaldiMenuTalk.png"));
            assetMan.Add<Sprite>("StyleClassic", AssetLoader.SpriteFromMod(this, Vector2.one / 2f, 1f, "Textures", "Menus", "StyleClassic.png"));
            assetMan.Add<Sprite>("StyleDemo", AssetLoader.SpriteFromMod(this, Vector2.one / 2f, 1f, "Textures", "Menus", "StyleDemo.png"));
            assetMan.Add<Sprite>("StylePlus", AssetLoader.SpriteFromMod(this, Vector2.one / 2f, 1f, "Textures", "Menus", "StylePlus.png"));
            assetMan.Add<Sprite>("StyleShut", AssetLoader.SpriteFromMod(this, Vector2.one / 2f, 1f, "Textures", "Menus", "StyleShut.png"));
            assetMan.Add<Sprite>("StyleWIP", AssetLoader.SpriteFromMod(this, Vector2.one / 2f, 1f, "Textures", "Menus", "StyleWIP.png"));
            assetMan.Add<Sprite>("StoryMode", AssetLoader.SpriteFromMod(this, Vector2.one / 2f, 1f, "Textures", "Menus", "StoryMode.png"));
            assetMan.Add<Sprite>("StoryModeHover", AssetLoader.SpriteFromMod(this, Vector2.one / 2f, 1f, "Textures", "Menus", "StoryModeHover.png"));
            assetMan.Add<Sprite>("ChalkBlank16", AssetLoader.SpriteFromMod(this, Vector2.one / 2f, 1f, "Textures", "Menus", "ChalkBlank128_16c.png"));

            assetMan.Add<Sprite>("EndlessMode", AssetLoader.SpriteFromMod(this, Vector2.one / 2f, 1f, "Textures", "Menus", "EndlessModeCostr.png"));
            assetMan.Add<Sprite>("EndlessModeHover", AssetLoader.SpriteFromMod(this, Vector2.one / 2f, 1f, "Textures", "Menus", "EndlessModeCostrHover.png"));

            assetMan.Add<Sprite>("BaldiHead", AssetLoader.SpriteFromMod(this, Vector2.one / 2f, 1f, "Textures", "Menus", "BaldiHead.png"));

            assetMan.Add<Sprite>("BadliHead", AssetLoader.SpriteFromMod(this, Vector2.one / 2f, 1f, "Textures", "Menus", "BadliHead.png"));

            Sprite[] baseSprites = Resources.FindObjectsOfTypeAll<Sprite>().Where(x => x.GetInstanceID() >= 0).ToArray();

            assetMan.Add<Sprite>("BackArrow", baseSprites.First(x => x.name == "BackArrow_0"));
            assetMan.Add<Sprite>("BackArrowHighlight", baseSprites.First(x => x.name == "BackArrow_1"));

            assetMan.Add<Sprite>("MenuArrowLeft", baseSprites.First(x => x.name == "MenuArrowSheet_2"));
            assetMan.Add<Sprite>("MenuArrowLeftHighlight", baseSprites.First(x => x.name == "MenuArrowSheet_0"));

            assetMan.Add<Sprite>("MenuArrowRight", baseSprites.First(x => x.name == "MenuArrowSheet_3"));
            assetMan.Add<Sprite>("MenuArrowRightHighlight", baseSprites.First(x => x.name == "MenuArrowSheet_1"));

            assetMan.Add<Sprite>("Exit", baseSprites.First(x => x.name == "exit"));
            assetMan.Add<Sprite>("ExitTransparent", baseSprites.First(x => x.name == "exit_transparent"));

            assetMan.Add<SoundObject>("RattleSound", Resources.FindObjectsOfTypeAll<SoundObject>().First(x => x.name == "Doors_StandardLocked"));
            assetMan.Add<SoundObject>("NotYet", Resources.FindObjectsOfTypeAll<SoundObject>().First(x => x.name == "ErrorMaybe"));

            PosterObject windowsHint = ScriptableObject.CreateInstance<PosterObject>();
            windowsHint.name = "HNT_Windows";
            windowsHint.baseTexture = AssetLoader.TextureFromMod(this, "Textures", "hnt_windows.png");
            windowsHint.textData = new PosterTextData[]
            {
                new PosterTextData()
                {
                    alignment=TextAlignmentOptions.Center,
                    color=Color.black,
                    font=BaldiFonts.ComicSans12.FontAsset(),
                    fontSize=(int)BaldiFonts.ComicSans12.FontSize(),
                    position=new IntVector2(64,64),
                    size=new IntVector2(128,160),
                    style=FontStyles.Normal,
                    textKey="PST_HNT_Windows"
                }
            };
            LevelLoaderPlugin.Instance.posterAliases.Add(windowsHint.name, windowsHint);
            LevelLoaderPlugin.Instance.posterAliases.Add("Chk_SoLong", ObjectCreators.CreatePosterObject(AssetLoader.TextureFromMod(this, "Textures", "chk_quit.png"), new PosterTextData[0]));
            LevelLoaderPlugin.Instance.posterAliases.Add("TestPoster1", LevelLoaderPlugin.Instance.posterAliases["PHT_What"]);
            PosterObject chkLore = ScriptableObject.CreateInstance<PosterObject>();
            chkLore.name = "Chk_Lore";
            chkLore.baseTexture = AssetFinder.FindOfTypeWithName<Texture2D>("chk_blank", true);
            chkLore.textData = new PosterTextData[]
            {
                new PosterTextData()
                {
                    font=BaldiFonts.SmoothComicSans36.FontAsset(),
                    fontSize=(int)BaldiFonts.SmoothComicSans36.FontSize(),
                    size=new IntVector2(208,128),
                    position=new IntVector2(24,72),
                    alignment=TextAlignmentOptions.Top,
                    style=FontStyles.Normal,
                    color=Color.white,
                    textKey="PST_CHK_Lore"
                }
            };
            LevelLoaderPlugin.Instance.posterAliases.Add("Chk_Lore", chkLore);

            yield return "Creating Prefabs...";
            
            // create classic exit
            Elevator classicElev = GameObject.Instantiate<Elevator>(LevelLoaderPlugin.Instance.exitDatas["elevator"].prefab, dummyObject.transform);
            classicElev.gameObject.ConvertToPrefab(true);
            ClassicExit classicExit = classicElev.gameObject.SwapComponent<Elevator, ReimplementedClassicExit>();
            /*ClassicExit classicExit = classicElev.gameObject.AddComponent<ReimplementedClassicExit>();
            classicExit.ReflectionSetVariable("colliderGroup", classicElev.ReflectionGetVariable("colliderGroup"));
            classicExit.ReflectionSetVariable("insideCollider", classicElev.ReflectionGetVariable("insideCollider"));
            classicExit.ReflectionSetVariable("audMan", classicElev.ReflectionGetVariable("audMan"));
            classicExit.ReflectionSetVariable("audGateClose", classicElev.ReflectionGetVariable("audGateClose"));
            //classicExit.ReflectionSetVariable("animator", classicElev.ReflectionGetVariable("animator"));
            classicExit.ReflectionSetVariable("gateCollider", classicElev.ReflectionGetVariable("gateCollider"));
            classicExit.ReflectionSetVariable("mapIconPre", classicElev.ReflectionGetVariable("mapIconPre"));
            classicExit.ReflectionSetVariable("lockedIconSprite", classicElev.ReflectionGetVariable("lockedIconSprite"));
            classicExit.ReflectionSetVariable("openIconSprite", classicElev.ReflectionGetVariable("openIconSprite"));*/
            classicExit.transform.Find("DigitalClock").gameObject.SetActive(false);
            classicExit.transform.Find("DigitalClock_1").gameObject.SetActive(false);
            GameObject.Destroy(((Door)classicElev.ReflectionGetVariable("door")).gameObject);
            //GameObject.Destroy(classicElev);
            classicExit.gameObject.name = "ClassicExit";
            classicExit.ReflectionSetVariable("door", classicExit.gameObject.AddComponent<DummyDoor>());
            ((GameButton)classicExit.ReflectionGetVariable("button")).gameObject.SetActive(false);
            GameObject gate = classicExit.transform.Find("Gate").gameObject;
            gate.GetComponentsInChildren<MeshRenderer>().Do(x => x.material.SetMainTexture(assetMan.Get<Texture2D>("Wall")));
            gate.transform.position += Vector3.down * 10f;
            gate.SetActive(false);
            gate.name = "Wall";
            GameObject gateMap = GameObject.Instantiate(gate, classicExit.transform);
            gateMap.name = "WallWithMap";
            classicExit.ReflectionSetVariable("wall", gate);
            classicExit.ReflectionSetVariable("wallWithMap", gateMap);
            Destroy(classicExit.transform.Find("Elevator").Find("Quads").gameObject);

            // create room asset for classic exit
            // do annoying cast to get the ACTUAL NAME MYSTMAN12 WHY DO YOU HAVE A DUPLICATE NAME PROPERTY
            RoomAsset elevatorAssetClone = ScriptableObject.Instantiate<RoomAsset>(Resources.FindObjectsOfTypeAll<RoomAsset>().First(x => ((UnityEngine.Object)x).name == "Room_Elevator"));
            elevatorAssetClone.blockedWallCells.RemoveAll(x => x.z == 0);
            elevatorAssetClone.cells.RemoveAll(x => x.pos.z == 0);
            elevatorAssetClone.name = "Exit";
            ((UnityEngine.Object)elevatorAssetClone).name = "Classic_Exit";
            assetMan.Add<RoomAsset>("exitRoom", elevatorAssetClone);
            assetMan.Add<Elevator>("classicExitPre", classicExit);
            // add plants to classic exit prefab
            /*GameObject plantObj = new GameObject("Plants");
            plantObj.transform.SetParent(classicExit.transform, false);
            GameObject.Instantiate<GameObject>(LevelLoaderPlugin.Instance.basicObjects["plant"], plantObj.transform).transform.position = new Vector3(-12f, 0f, -7f);
            GameObject.Instantiate<GameObject>(LevelLoaderPlugin.Instance.basicObjects["plant"], plantObj.transform).transform.position = new Vector3(12f, 0f, -7f);
            plantObj.transform.localPosition = new Vector3(0f, 0f, 5f);*/

            // WHY THE ACTUAL FUCK DO I HAVE TO DO THIS
            /*
            GameObject dummyExitSign = new GameObject("DummyExitSign");
            dummyExitSign.transform.SetParent(classicExit.transform);

            GameObject exitSign = Resources.FindObjectsOfTypeAll<RendererContainer>().First(x => x.name == "Decor_ExitSign" && x.GetInstanceID() >= 0).gameObject;
            GameObject.Instantiate(exitSign).transform.SetParent(dummyExitSign.transform);
            exitSign.transform.localPosition = new Vector3(0f, 10f, 0f);

            dummyExitSign.transform.localPosition = new Vector3(0f, 0f, 10f);*/

            coreGamePrefab = Resources.FindObjectsOfTypeAll<CoreGameManager>().First(x => x.GetInstanceID() >= 0);
            // create classic characters
            Playtime classicPlaytime = CreateCharacterDuplicate((Playtime)MTM101BaldiDevAPI.npcMetadata.Get(Character.Playtime).value);
            classicPlaytime.ReflectionSetVariable("normSpeed", 15f);
            classicPlaytime.ReflectionSetVariable("runSpeed", 20f);
            classicPlaytime.ReflectionSetVariable("initialCooldown", 15f);
            classicPlaytime.transform.name = "ClassicPlaytime";
            classicPlaytime.AddMetaPrefab();

            Principal classicPrincipal = CreateCharacterDuplicate((Principal)MTM101BaldiDevAPI.npcMetadata.Get(Character.Principal).value);
            classicPrincipal.Navigator.maxSpeed = 22;
            classicPrincipal.transform.name = "ClassicPrincipal";
            classicPrincipal.AddMetaPrefab();

            Principal classicPrincipalAllSeeing = CreateCharacterDuplicate(classicPrincipal);
            classicPrincipalAllSeeing.transform.name = "ClassicPrincipalAllSeeing";
            classicPrincipalAllSeeing.ReflectionSetVariable("allKnowing", true);
            classicPrincipalAllSeeing.ReflectionSetVariable("ignorePlayerOnSpawn", true);
            classicPrincipalAllSeeing.AddMetaPrefab();

            FirstPrize classicFirstPrize = CreateCharacterDuplicate((FirstPrize)MTM101BaldiDevAPI.npcMetadata.Get(Character.Prize).value);
            classicFirstPrize.chaseSpeed = 100f;
            classicFirstPrize.minPushSpeed = 2f;
            classicFirstPrize.slamSpeed = 50f;
            classicFirstPrize.turnSpeed = 15f;
            classicFirstPrize.wanderSpeed = 5f;
            classicFirstPrize.randomAudioChance = 2f;
            classicFirstPrize.transform.name = "ClassicFirstPrize";
            classicFirstPrize.AddMetaPrefab();

            GottaSweep classicSweep = CreateCharacterDuplicate((GottaSweep)MTM101BaldiDevAPI.npcMetadata.Get(Character.Sweep).value);
            classicSweep.ReflectionSetVariable("maxDelay", 180f);
            classicSweep.ReflectionSetVariable("maxActive", 75f);
            classicSweep.ReflectionSetVariable("minDelay", 120f);
            classicSweep.ReflectionSetVariable("moveModMultiplier", 0.95f);
            classicSweep.ReflectionSetVariable("speed", 50f);
            classicSweep.transform.name = "ClassicGottaSweep";
            classicSweep.AddMetaPrefab();

            ClassicBaldi classicBaldi = CreateCharacterDuplicateWithDifferentClass<Baldi, ClassicBaldi>((Baldi)MTM101BaldiDevAPI.npcMetadata.Get(Character.Baldi).value);

            Cumulo classicCloudy = CreateCharacterDuplicate<Cumulo>((Cumulo)MTM101BaldiDevAPI.npcMetadata.Get(Character.Cumulo).value);
            classicCloudy.ReflectionSetVariable("windSpeed", 8f);
            classicCloudy.name = "ClassicCumulo";
            classicCloudy.AddMetaPrefab();

            AnimationCurve slapCurve = new AnimationCurve();
            slapCurve.AddKey(new Keyframe()
            {
                inTangent = 0f,
                inWeight = 0.3333333f,
                outTangent = -1.541912f,
                outWeight = 0.05833872f,
                time = 0f,
                value = 3f,
                weightedMode = WeightedMode.Out
            });
            slapCurve.AddKey(new Keyframe()
            {
                inTangent = -0.06119999f,
                inWeight = 0.3333333f,
                outTangent = -0.06119999f,
                outWeight = 0.3333333f,
                time = 10f,
                value = 0.706f,
                weightedMode = WeightedMode.None
            });
            slapCurve.AddKey(new Keyframe()
            {
                inTangent = -0.01944835f,
                inWeight = 0.3016476f,
                outTangent = -0.01121283f,
                outWeight = 0.2946216f,
                time = 20f,
                value = 0.4f,
                weightedMode = WeightedMode.Both
            });
            slapCurve.AddKey(new Keyframe()
            {
                inTangent = 0f,
                inWeight = 0.3333333f,
                outTangent = 0f,
                outWeight = 0.3333333f,
                time = 100f,
                value = 0.09f,
                weightedMode = WeightedMode.None
            });
            AnimationCurve speedCurve = new AnimationCurve();
            speedCurve.AddKey(new Keyframe()
            {
                inTangent = 0f,
                inWeight = 0.3333333f,
                outTangent = 1.55f,
                outWeight = 0.3333333f,
                time = 0f,
                value = 0f,
                weightedMode = WeightedMode.None
            });
            speedCurve.AddKey(new Keyframe()
            {
                inTangent = 1.55f,
                inWeight = 0.3333333f,
                outTangent = 1.661111f,
                outWeight = 0.3333333f,
                time = 10f,
                value = 15.5f,
                weightedMode = WeightedMode.None
            });
            speedCurve.AddKey(new Keyframe()
            {
                inTangent = 1.661111f,
                inWeight = 0.3333333f,
                outTangent = 0f,
                outWeight = 0.3333333f,
                time = 100f,
                value = 165f,
                weightedMode = WeightedMode.None
            });

            classicBaldi.ReflectionSetVariable("speedCurve", speedCurve);
            classicBaldi.ReflectionSetVariable("slapCurve", slapCurve);
            classicBaldi.name = "ClassicBaldi";

            classicBaldi.AddMetaPrefab();

            // create classic CafteriaRoomFunction
            RoomFunctionContainer classicCafeRoom = GameObject.Instantiate<RoomFunctionContainer>(Resources.FindObjectsOfTypeAll<RoomFunctionContainer>().First(x => x.name == "CafeteriaRoomFunction"), MTM101BaldiDevAPI.prefabTransform);
            classicCafeRoom.name = "ClassicCafeteriaRoomFunction";
            classicCafeRoom.gameObject.ConvertToPrefab(false);
            classicCafeRoom.AddFunction(classicCafeRoom.gameObject.AddComponent<HackyClassicTallRoomFunction>());
            ((List<RoomFunction>)classicCafeRoom.ReflectionGetVariable("functions")).RemoveAll(x => x.GetType() == typeof(NanaPeelRoomFunction) || x.GetType() == typeof(SkyboxRoomFunction));
            Destroy(classicCafeRoom.GetComponent<NanaPeelRoomFunction>()); // remove nana peels
            Destroy(classicCafeRoom.GetComponent<SkyboxRoomFunction>()); // remove original skybox room function
            Destroy(classicCafeRoom.transform.Find("Skybox_Lower").gameObject);
            Destroy(classicCafeRoom.transform.Find("Skybox_Top").gameObject);

            // create humm prefab
            GameObject lightBuzzPrefab = new GameObject("LightBuzz");
            lightBuzzPrefab.ConvertToPrefab(true);
            BoxCollider collider = lightBuzzPrefab.AddComponent<BoxCollider>();
            collider.center = new Vector3(40f, 0f, 40f);
            collider.size = new Vector3(50f, 1f, 50f);
            collider.isTrigger = false;
            collider.enabled = true;
            lightBuzzPrefab.AddComponent<VA_Box>();
            GameObject lightBuzzAudio = new GameObject("Audio");
            lightBuzzAudio.transform.SetParent(lightBuzzPrefab.transform, false);
            AudioSource lightBuzzSource = lightBuzzAudio.AddComponent<AudioSource>();
            lightBuzzSource.clip = assetMan.Get<AudioClip>("ElectricBuzz");
            lightBuzzSource.maxDistance = 25f;
            lightBuzzSource.minDistance = 0f;
            lightBuzzSource.loop = true;
            lightBuzzSource.spatialBlend = 1f; //forgor
            lightBuzzSource.playOnAwake = true;
            lightBuzzAudio.AddComponent<VA_AudioSource>().Shapes = new List<VA_Shape>() { lightBuzzPrefab.GetComponent<VA_Box>() };
            assetMan.Add<GameObject>("lightBuzzPrefab",lightBuzzPrefab);

            // create classic happy baldi
            BaseGameManager baseManagerToCopy = Resources.FindObjectsOfTypeAll<BaseGameManager>().First(x => x.name == "Lvl1_MainGameManager");

            HappyBaldi classicHappyBaldi = GameObject.Instantiate<HappyBaldi>((HappyBaldi)baseManagerToCopy.ReflectionGetVariable("happyBaldiPre"), dummyObject.transform);
            classicHappyBaldi.gameObject.ConvertToPrefab(true);
            classicHappyBaldi.name = "ClassicHappyBaldi";
            classicHappyBaldi.transform.Find("Sprite").transform.localPosition = new Vector3(-2f, -1f, 0f);
            Destroy(classicHappyBaldi.GetComponent<Collider>());
            GameObject quarterSpawn = new GameObject("QuarterSpawn");
            quarterSpawn.transform.SetParent(classicHappyBaldi.transform);
            classicHappyBaldi.ReflectionSetVariable("audIntro",assetMan.Get<SoundObject>("baldiOhHi"));
            quarterSpawn.transform.localPosition = new Vector3(1f, 5f, 2f);

            HappyBaldi demoHappyBaldi = GameObject.Instantiate<HappyBaldi>(classicHappyBaldi, dummyObject.transform);
            demoHappyBaldi.gameObject.ConvertToPrefab(true);
            demoHappyBaldi.name = "DemoHappyBaldi";
            Destroy(demoHappyBaldi.GetComponent<Collider>()); // why is this still here
            demoHappyBaldi.ReflectionSetVariable("audIntro", assetMan.Get<SoundObject>("baldiOhHiDemo"));

            // create giant globe
            GameObject giantGlobeBase = new GameObject();
            giantGlobeBase.ConvertToPrefab(true);
            giantGlobeBase.name = "GiantGlobe";
            GameObject giantGlobe = GameObject.Instantiate<GameObject>(Resources.FindObjectsOfTypeAll<RendererContainer>().First(x => x.name == "Decor_Globe").gameObject, giantGlobeBase.transform);
            giantGlobe.transform.localScale *= 3;
            giantGlobe.transform.localPosition += Vector3.down * 5f;
            giantGlobe.name = "Decor_Globe";
            GameObject giantGlobeSign = GameObject.Instantiate<GameObject>(LevelLoaderPlugin.Instance.basicObjects["exitsign"], giantGlobeBase.transform);
            giantGlobeSign.name = "Decor_ExitSign";
            giantGlobeSign.transform.localPosition = new Vector3(0f, 10f, 0f);

            // create bbcr offsetted plants
            GameObject bbcrOffsetPlants = GameObject.Instantiate(AssetFinder.FindOfTypeWithName<GameObject>("Plant_Offset", true), MTM101BaldiDevAPI.prefabTransform);
            bbcrOffsetPlants.name = "Planets_Offset_BBCR";
            bbcrOffsetPlants.transform.Find("Sprite").localPosition = new Vector3(0f, 0f, 4f);
            LevelLoaderPlugin.Instance.basicObjects.Add("plants_bbcroff", bbcrOffsetPlants);

            // create classic swinging door
            SwingDoor swingDoor = GameObject.Instantiate<SwingDoor>((SwingDoor)LevelLoaderPlugin.Instance.doorPrefabs["swinging"], dummyObject.transform);
            ClassicSwingDoor classicSwingDoor = swingDoor.gameObject.AddComponent<ClassicSwingDoor>();
            classicSwingDoor.door = swingDoor;
            classicSwingDoor.audYouNeed = assetMan.Get<SoundObject>("baldiNotebookDoors");
            swingDoor.gameObject.ConvertToPrefab(true);

            // create classic bus stuff
            GameObject classicBus = new GameObject("ClassicBusBackdrop");
            classicBus.ConvertToPrefab(true);
            GameObject busBG = new GameObject("BG");
            busBG.transform.SetParent(classicBus.transform);
            busBG.AddComponent<MeshFilter>().mesh = assetMan.Get<Mesh>("Quad");
            busBG.AddComponent<MeshCollider>();
            Material bgMat = new Material(tileAlphaShader);
            bgMat.name = "BGMaterial";
            bgMat.SetMainTexture(assetMan.Get<Texture2D>("OutDoors"));
            busBG.AddComponent<MeshRenderer>().material = bgMat;
            busBG.transform.localPosition = new Vector3(-1f, 5f, 3.95f);
            busBG.transform.localScale = new Vector3(50f,50f,1f);

            GameObject busBus = new GameObject("Bus");
            busBus.transform.SetParent(classicBus.transform);
            busBus.transform.localPosition = Vector3.down * 0.5f;
            busBus.AddComponent<MeshFilter>().mesh = assetMan.Get<Mesh>("Quad");
            busBus.AddComponent<MeshCollider>();
            busBus.AddComponent<MeshRenderer>().material = Resources.FindObjectsOfTypeAll<Material>().First(x => x.name == "Bus");
            busBus.transform.localScale = new Vector3(35f, 17.5f, 1f);

            // create demo style hatch
            GameObject demoHatch = new GameObject("HatchTrigger");
            demoHatch.ConvertToPrefab(true);
            CapsuleCollider hatchCollider = demoHatch.AddComponent<CapsuleCollider>();
            hatchCollider.isTrigger = true;
            hatchCollider.center = new Vector3(0f,5f,0f);
            hatchCollider.direction = 1;
            hatchCollider.height = 8f;
            hatchCollider.radius = 3f;
            SpecialManagerFunctionTrigger hatchFuncTrig = demoHatch.AddComponent<SpecialManagerFunctionTrigger>();
            hatchFuncTrig.ReflectionSetVariable("triggerOnce", true);
            hatchFuncTrig.ReflectionSetVariable("functionIndexVal", 0);
            GameObject hatchDecor = new GameObject("Decor_Hatch");
            hatchDecor.transform.SetParent(demoHatch.transform);
            hatchDecor.transform.localPosition = Vector3.zero;
            SpriteRenderer hatchRenderer = hatchDecor.AddComponent<SpriteRenderer>();
            hatchRenderer.sprite = AssetLoader.SpriteFromMod(this, new Vector2(0.5f,0f), 20f, "Textures", "HatchSprite.png");
            hatchRenderer.material = spriteBillboard;
            hatchDecor.layer = LayerMask.NameToLayer("Billboard");

            // create corded light
            /*
            Sprite cordedCordSprite = AssetLoader.SpriteFromTexture2D(assetMan.Get<Texture2D>("CordSquare"), 256f);
            Sprite cordedLightSprite = AssetLoader.SpriteFromTexture2D(assetMan.Get<Texture2D>("CordedHangingLight"), new Vector2(0.5f, 1f), 25f);
            GameObject cordedLight = new GameObject("CordedHangingLight");
            cordedLight.ConvertToPrefab(true);
            SpriteRenderer cordRenderer = new GameObject("Cord").AddComponent<SpriteRenderer>();
            cordRenderer.sprite = cordedCordSprite;
            cordRenderer.material = new Material(spriteBillboard);
            cordRenderer.transform.localPosition = new Vector3(0f, 78f, 0f);
            cordRenderer.transform.localScale = new Vector3(0.5f, 100f, 1f);
            cordRenderer.transform.SetParent(cordedLight.transform, true);

            SpriteRenderer cordLightRenderer = new GameObject("Sprite").AddComponent<SpriteRenderer>();
            cordLightRenderer.sprite = cordedLightSprite;
            cordLightRenderer.material = new Material(spriteBillboard);
            cordLightRenderer.transform.localPosition = new Vector3(0f, 30f, 0f);
            cordLightRenderer.transform.SetParent(cordedLight.transform, true);*/

            yield return "Generating YCTP prefab...";

            Canvas canvasTemplate = GameObject.Instantiate<Canvas>(Resources.FindObjectsOfTypeAll<Canvas>().First(x => x.name == "EndingError")); // old code. REPLACE
            canvasTemplate.gameObject.SetActive(false);
            for (int i = 0; i < canvasTemplate.transform.childCount; i++)
            {
                if (canvasTemplate.transform.GetChild(i).name == "Bottom")
                {
                    continue;
                }
                GameObject.DestroyImmediate(canvasTemplate.transform.GetChild(i).gameObject);
            }

            YCTP yctp = new GameObject("YCTP").AddComponent<YCTP>();
            yctp.gameObject.ConvertToPrefab(true);

            Canvas YCTPCanvas = GameObject.Instantiate<Canvas>(canvasTemplate, yctp.transform);
            YCTPCanvas.gameObject.SetActive(true);
            YCTPCanvas.name = "Canvas";
            Image bgImage = CreateImage(YCTPCanvas.transform);
            bgImage.name = "BG";
            bgImage.color = Color.black;
            bgImage.rectTransform.sizeDelta = new Vector2(480f, 360f);

            Image whiteBgImage = CreateImage(YCTPCanvas.transform);
            whiteBgImage.name = "YCTP_BG";
            whiteBgImage.color = Color.white;
            whiteBgImage.rectTransform.sizeDelta = new Vector2(300f, 200f);
            whiteBgImage.transform.localPosition = new Vector3(-21.3333f, -31f, 0f);

            // baldi's stupid face
            Image baldiFace = UIHelpers.CreateImage(RemasteredInPlusPlugin.happyBaldiFrames[0], YCTPCanvas.transform, new Vector3(-116f, -90f, 0f), false);
            baldiFace.rectTransform.sizeDelta = Vector2.one * 64f;
            baldiFace.rectTransform.anchorMin = Vector2.one / 2f;
            baldiFace.rectTransform.anchorMax = Vector2.one / 2f;
            baldiFace.name = "YCTP_Baldi";

            AudioSource audSrc = baldiFace.gameObject.AddComponent<AudioSource>();
            AudioManager baldiAudMan = baldiFace.gameObject.AddComponent<AudioManager>();
            baldiAudMan.ignoreListenerPause = true;
            baldiAudMan.useUnscaledPitch = true;
            baldiAudMan.audioDevice = audSrc;
            baldiAudMan.positional = false;
            baldiAudMan.ReflectionSetVariable("subtitleColor", new Color(0f, 1f, 0f, 1f));
            baldiAudMan.ReflectionSetVariable("overrideSubtitleColor", true);
            CustomImageAnimator customImageAnim = baldiFace.gameObject.AddComponent<CustomImageAnimator>();
            customImageAnim.image = baldiFace;
            customImageAnim.useScaledTime = true;
            CustomVolumeAnimator cva = baldiFace.gameObject.AddComponent<CustomVolumeAnimator>();
            cva.animator = customImageAnim;

            yctp.baldiAnimator = customImageAnim;
            yctp.baldiAudMan = baldiAudMan;
            yctp.volumeAnimator = cva;
            customImageAnim.useScaledTime = false;

            yctp.audIntro = new SoundObject[]
            {
                assetMan.Get<SoundObject>("baldiyctpIntro1"),
                assetMan.Get<SoundObject>("baldiyctpIntro2"),
                assetMan.Get<SoundObject>("baldiyctpIntro3")
            };

            // todo: investigate if Unity Explorer is rounding these down...
            cva.sensitivity = new AnimationCurve(new Keyframe()
            {
                inTangent = 0f,
                inWeight = 0.3333f,
                outTangent = 2.5527f,
                outWeight = 0.0369f,
                weightedMode = WeightedMode.None,
                time = 0f,
            },
            new Keyframe()
            {
                inTangent = 0f,
                inWeight = 0.3333f,
                outTangent = 0f,
                outWeight = 0.0369f,
                weightedMode = WeightedMode.None,
                time = 1f,
            });
            cva.audioSource = baldiAudMan.audioDevice;

            // baldi cover
            Image baldiCover = CreateImage(YCTPCanvas.transform);
            baldiCover.transform.localPosition = new Vector3(-116f, -95f, 0f);
            baldiCover.rectTransform.sizeDelta = new Vector2(90f, 75f);
            baldiCover.color = Color.black;
            baldiCover.name = "Baldi_Cover";
            baldiCover.gameObject.SetActive(false);

            yctp.baldiCover = baldiCover.gameObject;

            Transform textParent = new GameObject("Text").transform;
            textParent.SetParent(YCTPCanvas.transform, false);
            textParent.gameObject.layer = LayerMask.NameToLayer("UI");

            // problem text
            List<TextMeshProUGUI> problemFlows = new List<TextMeshProUGUI>();
            TextMeshProUGUI problemText = UIHelpers.CreateText<TextMeshProUGUI>(BaldiFonts.ComicSans18, "", textParent, new Vector3(5f, 8f, 0f), false);
            problemText.rectTransform.sizeDelta = new Vector2(190f, 80f);
            problemText.color = Color.black;
            problemText.name = "Problem";
            problemFlows.Add(problemText);
            for (int i = 0; i < 6; i++)
            {
                TextMeshProUGUI problemOverflow = UIHelpers.CreateText<TextMeshProUGUI>(BaldiFonts.ComicSans18, "", textParent, new Vector3(0f, -21f, 0f), false);
                problemOverflow.rectTransform.sizeDelta = new Vector2(180f, 40f);
                problemOverflow.name = "Overflow" + (i + 1);
                problemOverflow.color = Color.black;
                problemFlows.Add(problemOverflow);
            }
            for (int i = 0; i < (problemFlows.Count - 1); i++)
            {
                problemFlows[i].overflowMode = TextOverflowModes.Linked;
                problemFlows[i].linkedTextComponent = problemFlows[i + 1];
            }


            // submission text
            TextMeshProUGUI submissionText = UIHelpers.CreateText<TextMeshProUGUI>(BaldiFonts.ComicSans24, "", textParent, new Vector3(40f, -128f, 0f), false);
            submissionText.rectTransform.sizeDelta = new Vector2(180f, 100f);
            submissionText.color = Color.black;
            submissionText.name = "Submission";

            // indicators
            Transform indicatorParent = new GameObject("Indicators").transform;
            indicatorParent.SetParent(YCTPCanvas.transform, false);
            indicatorParent.gameObject.layer = LayerMask.NameToLayer("UI");

            Image indicator1 = UIHelpers.CreateImage(assetMan.Get<Sprite>("yctpCheck"), indicatorParent, new Vector3(-132f, 38f, 0f), false);
            indicator1.rectTransform.anchorMax = Vector2.one / 2f;
            indicator1.rectTransform.anchorMin = Vector2.one / 2f;
            indicator1.gameObject.SetActive(false); // lol
            indicator1.name = "Indicator1";
            Image indicator2 = GameObject.Instantiate<Image>(indicator1, indicatorParent);
            indicator2.transform.localPosition = new Vector3(-132f, 0f, 0f);
            indicator2.name = "Indicator2";
            Image indicator3 = GameObject.Instantiate<Image>(indicator1, indicatorParent);
            indicator3.transform.localPosition = new Vector3(-132f, -38f, 0f);
            indicator3.name = "Indicator3";

            yctp.indicators = new Image[]
            {
                indicator1,
                indicator2,
                indicator3,
            };

            yctp.signage[0] = assetMan.Get<Sprite>("yctpCross");
            yctp.signage[1] = assetMan.Get<Sprite>("yctpCheck");

            Image yctpBaseImage = UIHelpers.CreateImage(assetMan.Get<Sprite>("yctpSprite"), YCTPCanvas.transform, Vector3.zero, false);
            yctpBaseImage.rectTransform.pivot = Vector2.one / 2f;
            yctpBaseImage.rectTransform.anchorMax = Vector2.one / 2f;
            yctpBaseImage.rectTransform.anchorMin = Vector2.one / 2f;
            yctpBaseImage.name = "YCTP_Image";

            yctp.audNumbers = new SoundObject[]
            {
                assetMan.Get<SoundObject>("BAL_Math_0"),
                assetMan.Get<SoundObject>("BAL_Math_1"),
                assetMan.Get<SoundObject>("BAL_Math_2"),
                assetMan.Get<SoundObject>("BAL_Math_3"),
                assetMan.Get<SoundObject>("BAL_Math_4"),
                assetMan.Get<SoundObject>("BAL_Math_5"),
                assetMan.Get<SoundObject>("BAL_Math_6"),
                assetMan.Get<SoundObject>("BAL_Math_7"),
                assetMan.Get<SoundObject>("BAL_Math_8"),
                assetMan.Get<SoundObject>("BAL_Math_9"),
            };
            yctp.audOperators = new SoundObject[]
            {
                assetMan.Get<SoundObject>("baldiopPlus"),
                assetMan.Get<SoundObject>("baldiopMinus"),
                assetMan.Get<SoundObject>("baldiopTimes"),
                assetMan.Get<SoundObject>("baldiopDivided"),
            };
            yctp.audProblems = new SoundObject[]
            {
                assetMan.Get<SoundObject>("baldiProblem1"),
                assetMan.Get<SoundObject>("baldiProblem2"),
                assetMan.Get<SoundObject>("baldiProblem3")
            };
            yctp.audPraises = Resources.FindObjectsOfTypeAll<SoundObject>().Where(x => x.name.StartsWith("BAL_Praise")).ToArray();
            yctp.audEquals = assetMan.Get<SoundObject>("baldiopEquals");
            yctp.audGlitch = Resources.FindObjectsOfTypeAll<SoundObject>().First(x => x.name == "Lose_Buzz");

            yctp.problemText = problemText;
            yctp.submissionText = submissionText;

            // buttons time
            // indicators
            Transform buttonParent = new GameObject("Buttons").transform;
            buttonParent.SetParent(YCTPCanvas.transform, false);
            buttonParent.gameObject.layer = LayerMask.NameToLayer("UI");
            buttonParent.transform.localPosition = new Vector3(182f, -8f, 0f);

            CreateYCTPNumberButton(0, 1, new Vector3(-32f, -16f, 0f), buttonParent, yctp);
            CreateYCTPNumberButton(1, 2, new Vector3(0f, -16f, 0f), buttonParent, yctp);
            CreateYCTPNumberButton(2, 3, new Vector3(32f, -16f, 0f), buttonParent, yctp);
            CreateYCTPNumberButton(3, 4, new Vector3(-32f, 16f, 0f), buttonParent, yctp);
            CreateYCTPNumberButton(8, 5, new Vector3(0f, 16f, 0f), buttonParent, yctp);
            CreateYCTPNumberButton(9, 6, new Vector3(32f, 16f, 0f), buttonParent, yctp);
            CreateYCTPNumberButton(10, 7, new Vector3(-32f, 48f, 0f), buttonParent, yctp);
            CreateYCTPNumberButton(11, 8, new Vector3(0f, 48f, 0f), buttonParent, yctp);
            CreateYCTPNumberButton(16, 9, new Vector3(32f, 48f, 0f), buttonParent, yctp);
            CreateYCTPNumberButton(17, 0, new Vector3(0f, -48f, 0f), buttonParent, yctp);
            CreateYCTPNumberButton(19, -1, new Vector3(32f, -48f, 0f), buttonParent, yctp);
            CreateYCTPNumberButton(18, -2, new Vector3(-32f, -48f, 0f), buttonParent, yctp);

            Image okImage = UIHelpers.CreateImage(assetMan.Get<Sprite>("yctpOK"), buttonParent.transform, Vector3.zero, false);
            okImage.transform.localPosition = new Vector3(0f, -96f, 0f);
            okImage.rectTransform.anchorMax = Vector2.one / 2f;
            okImage.rectTransform.anchorMin = Vector2.one / 2f;
            YCTPButton okButton = okImage.gameObject.ConvertToButton<YCTPButton>();
            okButton.swapOnHigh = true;
            okButton.unhighlightedSprite = assetMan.Get<Sprite>("yctpOK");
            okButton.highlightedSprite = assetMan.Get<Sprite>("yctpOKHover");
            okButton.number = -3;
            okButton.ownerYCTP = yctp;
            okButton.name = "Button_OK";

            YCTPCanvas.transform.Find("Bottom").SetAsLastSibling();
            CursorInitiator yctpCursorInit = YCTPCanvas.gameObject.AddComponent<CursorInitiator>();
            yctpCursorInit.cursorPre = Resources.FindObjectsOfTypeAll<CursorController>().First(x => x.name == "CursorOrigin" && x.GetInstanceID() >= 0);
            yctpCursorInit.graphicRaycaster = YCTPCanvas.GetComponent<GraphicRaycaster>();

            Destroy(canvasTemplate.gameObject);

            yield return "Adding assets to Level Loader...";
            LevelLoaderPlugin.Instance.roomTextureAliases.Add("Connor", assetMan.Get<Texture2D>("NonCanonConnor"));
            WindowObject windowData = ObjectCreators.CreateWindowObject("ClassicWindow", assetMan.Get<Texture2D>("ClassicWindow"), assetMan.Get<Texture2D>("ClassicWindow_Broken"), assetMan.Get<Texture2D>("ClassicMask"));
            LevelLoaderPlugin.Instance.windowObjects.Add("classic", windowData);
            LevelLoaderPlugin.Instance.npcAliases.Add("classicplaytime", classicPlaytime);
            LevelLoaderPlugin.Instance.npcAliases.Add("classicprincipal", classicPrincipal);
            LevelLoaderPlugin.Instance.npcAliases.Add("classicprize", classicFirstPrize);
            LevelLoaderPlugin.Instance.npcAliases.Add("classicsweep", classicSweep);
            LevelLoaderPlugin.Instance.npcAliases.Add("classicbaldi", classicBaldi);
            LevelLoaderPlugin.Instance.doorPrefabs.Add("swingclassic", swingDoor);
            LevelLoaderPlugin.Instance.tileBasedObjectPrefabs.Add("swingclassic", swingDoor);
            LevelLoaderPlugin.Instance.exitDatas.Add("classicexit", new LoaderExitData() { prefab = classicExit, room = assetMan.Get<RoomAsset>("exitRoom") });
            LevelLoaderPlugin.Instance.basicObjects.Add("giantglobe", giantGlobeBase);
            LevelLoaderPlugin.Instance.basicObjects.Add("busbg", classicBus);
            LevelLoaderPlugin.Instance.basicObjects.Add("bbcr_hatch", demoHatch);
            //PlusLevelLoaderPlugin.Instance.lightAliases.Add("cordlight", cordedLight.transform);

            // add classic cafeteria
            RoomSettings rmSet = new RoomSettings(LevelLoaderPlugin.Instance.roomSettings["cafeteria"].category, LevelLoaderPlugin.Instance.roomSettings["cafeteria"].type, LevelLoaderPlugin.Instance.roomSettings["cafeteria"].color, LevelLoaderPlugin.Instance.roomSettings["cafeteria"].doorMat, LevelLoaderPlugin.Instance.roomSettings["cafeteria"].mapMaterial);
            rmSet.container = classicCafeRoom;
            LevelLoaderPlugin.Instance.roomSettings.Add("classiccafe", rmSet);
            yield return "Grabbing Resources...";
            elevatorScreen = Resources.FindObjectsOfTypeAll<ElevatorScreen>().Where(x => x.gameObject.transform.parent == null).First();
            yield return "Creating Managers...";
            GameObject newObject = new GameObject();
            newObject.SetActive(false);
            mainGameManager = newObject.AddComponent<ClassicGameManager>();
            /*GameObject ambienceChild = GameObject.Instantiate(toCopy.transform.Find("Ambience").gameObject, mainGameManager.transform);
            mainGameManager.ReflectionSetVariable("ambience", ambienceChild.GetComponent<Ambience>());*/
            mainGameManager.spawnNpcsOnInit = false;
            mainGameManager.spawnImmediately = false;
            mainGameManager.beginPlayImmediately = true;
            mainGameManager.ReflectionSetVariable("destroyOnLoad", true);
            mainGameManager.gameObject.name = "ClassicGameManager";
            mainGameManager.gameObject.ConvertToPrefab(true);
            mainGameManager.lightBuzzPre = lightBuzzPrefab;
            mainGameManager.chaos1 = lso1;
            mainGameManager.chaos2 = lso2;
            mainGameManager.happyBaldiPre = classicHappyBaldi;
            mainGameManager.yctpPrefab = yctp;
            mainGameManager.audQuarter = new SoundObject[]
            {
                assetMan.Get<SoundObject>("baldiQuarter1"),
                assetMan.Get<SoundObject>("baldiQuarter2"),
                assetMan.Get<SoundObject>("baldiQuarter3"),
                assetMan.Get<SoundObject>("baldiQuarter4"),
                assetMan.Get<SoundObject>("baldiQuarter5"),
                assetMan.Get<SoundObject>("baldiQuarter6"),
            };
            mainGameManager.allNotebooks = allNotebooksSound;
            mainGameManager.ReflectionSetVariable("finishLevelDelay", 0f);
            ChallengeWin classicWin = GameObject.Instantiate<ChallengeWin>(Resources.FindObjectsOfTypeAll<ChallengeWin>().First(x => x.GetInstanceID() >= 0 && x.transform.parent.name == "StealthyChallengeManager"), mainGameManager.transform);
            classicWin.name = "ClassicWin";
            classicWin.transform.Find("Canvas").Find("Image").GetComponent<Image>().sprite = AssetLoader.SpriteFromMod(this, Vector2.one / 2f, 1f, "Textures", "WinClassic.png");
            classicWin.ReflectionSetVariable("sound", AssetFinder.FindOfTypeWithName<SoundObject>("Silence", true));
            PlaceholderWinSpriteChange placeholderWin = classicWin.gameObject.AddComponent<PlaceholderWinSpriteChange>();
            placeholderWin.spr = AssetLoader.SpriteFromMod(this, Vector2.one / 2f, 1f, "Textures", "WinClassicAndSecret.png");
            placeholderWin.toSwitch = classicWin.transform.Find("Canvas").Find("Image").GetComponent<Image>();
            GameObject.Destroy(classicWin.transform.Find("Canvas").Find("Text (TMP)").gameObject);
            mainGameManager.winScreen = classicWin;

            ClassicDemoGameManager demoManager = GameObject.Instantiate<ClassicGameManager>(mainGameManager, MTM101BaldiDevAPI.prefabTransform).gameObject.SwapComponent<ClassicGameManager, ClassicDemoGameManager>();
            demoManager.potItems = new WeightedItemObject[]
            {
                new WeightedItemObject()
                {
                    selection=ItemMetaStorage.Instance.FindByEnum(Items.Quarter).value,
                    weight=25,
                },
                new WeightedItemObject()
                {
                    selection=ItemMetaStorage.Instance.FindByEnum(Items.Bsoda).value,
                    weight=20,
                },
                new WeightedItemObject()
                {
                    selection=ItemMetaStorage.Instance.FindByEnum(Items.Boots).value,
                    weight=10,
                },
                new WeightedItemObject()
                {
                    selection=ItemMetaStorage.Instance.FindByEnum(Items.Scissors).value,
                    weight=35,
                },
                new WeightedItemObject()
                {
                    selection=ItemMetaStorage.Instance.FindByEnum(Items.ZestyBar).value,
                    weight=40,
                },
                new WeightedItemObject()
                {
                    selection=ItemMetaStorage.Instance.FindByEnum(Items.AlarmClock).value,
                    weight=25,
                },
                new WeightedItemObject()
                {
                    selection=ItemMetaStorage.Instance.FindByEnum(Items.DetentionKey).value,
                    weight=20,
                },
                new WeightedItemObject()
                {
                    selection=ItemMetaStorage.Instance.FindByEnum(Items.DoorLock).value,
                    weight=25,
                },
                new WeightedItemObject()
                {
                    selection=ItemMetaStorage.Instance.FindByEnum(Items.Wd40).value,
                    weight=25,
                },
                new WeightedItemObject()
                {
                    selection=ItemMetaStorage.Instance.FindByEnum(Items.Tape).value,
                    weight=30,
                },
                new WeightedItemObject()
                {
                    selection=ItemMetaStorage.Instance.FindByEnum(Items.Nametag).value,
                    weight=20,
                },
                new WeightedItemObject()
                {
                    selection=ItemMetaStorage.Instance.FindByEnum(Items.Apple).value,
                    weight=1,
                },
            };
            demoManager.name = "ClassicDemoGameManager";
            demoManager.happyBaldiPre = demoHappyBaldi;

            ClassicPlusGameManager plusStyleManager = GameObject.Instantiate<ClassicDemoGameManager>(demoManager, MTM101BaldiDevAPI.prefabTransform).gameObject.SwapComponent<ClassicDemoGameManager, ClassicPlusGameManager>();
            plusStyleManager.name = "ClassicPlusGameManager";
            plusStyleManager.happyBaldiPre = demoHappyBaldi;
            plusStyleManager.potItems = new WeightedItemObject[]
            {
                new WeightedItemObject()
                {
                    selection=ItemMetaStorage.Instance.FindByEnum(Items.Quarter).value,
                    weight=20,
                },
                new WeightedItemObject()
                {
                    selection=ItemMetaStorage.Instance.FindByEnum(Items.Bsoda).value,
                    weight=14,
                },
                new WeightedItemObject()
                {
                    selection=ItemMetaStorage.Instance.FindByEnum(Items.DietBsoda).value,
                    weight=17,
                },
                new WeightedItemObject()
                {
                    selection=ItemMetaStorage.Instance.FindByEnum(Items.Boots).value,
                    weight=10,
                },
                new WeightedItemObject()
                {
                    selection=ItemMetaStorage.Instance.FindByEnum(Items.Scissors).value,
                    weight=10,
                },
                new WeightedItemObject()
                {
                    selection=ItemMetaStorage.Instance.FindByEnum(Items.ZestyBar).value,
                    weight=30,
                },
                new WeightedItemObject()
                {
                    selection=ItemMetaStorage.Instance.FindByEnum(Items.AlarmClock).value,
                    weight=20,
                },
                new WeightedItemObject()
                {
                    selection=ItemMetaStorage.Instance.FindByEnum(Items.DetentionKey).value,
                    weight=20,
                },
                new WeightedItemObject()
                {
                    selection=ItemMetaStorage.Instance.FindByEnum(Items.DoorLock).value,
                    weight=25,
                },
                new WeightedItemObject()
                {
                    selection=ItemMetaStorage.Instance.FindByEnum(Items.Wd40).value,
                    weight=25,
                },
                new WeightedItemObject()
                {
                    selection=ItemMetaStorage.Instance.FindByEnum(Items.Tape).value,
                    weight=30,
                },
                new WeightedItemObject()
                {
                    selection=ItemMetaStorage.Instance.FindByEnum(Items.NanaPeel).value,
                    weight=30,
                },
                new WeightedItemObject()
                {
                    selection=ItemMetaStorage.Instance.FindByEnum(Items.ReachExtender).value,
                    weight=32,
                },
                new WeightedItemObject()
                {
                    selection=ItemMetaStorage.Instance.FindByEnum(Items.InvisibilityElixir).value,
                    weight=10,
                },
                new WeightedItemObject()
                {
                    selection=ItemMetaStorage.Instance.FindByEnum(Items.Nametag).value,
                    weight=20,
                },
                new WeightedItemObject()
                {
                    selection=ItemMetaStorage.Instance.FindByEnum(Items.ChalkEraser).value,
                    weight=25,
                },
            };
            plusStyleManager.busPass = ItemMetaStorage.Instance.FindByEnum(Items.BusPass).value;
            ClassicTimeOut classicTimeOut = GameObject.Instantiate<TimeOut>((TimeOut)RandomEventMetaStorage.Instance.Get(RandomEventType.TimeOut).value, MTM101BaldiDevAPI.prefabTransform).gameObject.SwapComponent<TimeOut, ClassicTimeOut>();
            classicTimeOut.name = "ClassicTimeOut";
            classicTimeOut.ReflectionSetVariable("baldiAngerRate", (float)classicTimeOut.ReflectionGetVariable("baldiAngerRate") * 2f);
            plusStyleManager.timeOutEventPre = classicTimeOut;

            yield return "Loading Level Assets...";
            AddLevelAsset("classic", mainGameManager);
            SceneObject demoScene = AddLevelAsset("demo", demoManager);
            demoScene.extraAsset.minEventGap = 45f;
            demoScene.extraAsset.maxEventGap = 90f;
            demoScene.extraAsset.initialEventGap = 10f;
            demoScene.extraAsset.initialEventGap = 10f;
            demoScene.levelAsset.events = new List<RandomEvent>()
            {
                RandomEventMetaStorage.Instance.Get(RandomEventType.Snap).value,
                RandomEventMetaStorage.Instance.Get(RandomEventType.Flood).value,
                RandomEventMetaStorage.Instance.Get(RandomEventType.Fog).value,
                RandomEventMetaStorage.Instance.Get(RandomEventType.Gravity).value
            };
            demoScene.extraAsset.totalPotentialNpcsToSpawn = 4;
            demoScene.extraAsset.potentialNpcs.AddRange(new WeightedNPC[]
            {
                new WeightedNPC()
                {
                    selection = NPCMetaStorage.Instance.Get(Character.Beans).value,
                    weight=100
                },
                new WeightedNPC()
                {
                    selection = NPCMetaStorage.Instance.Get(Character.Bully).value,
                    weight=75
                },
                new WeightedNPC()
                {
                    selection = NPCMetaStorage.Instance.Get(Character.Prize).value,
                    weight=75
                },
                new WeightedNPC()
                {
                    selection = NPCMetaStorage.Instance.Get(Character.Chalkles).value,
                    weight=100
                },
                new WeightedNPC()
                {
                    selection = NPCMetaStorage.Instance.Get(Character.Crafters).value,
                    weight=75
                },
                new WeightedNPC()
                {
                    selection = classicCloudy,
                    weight=75
                }
            });

            //SceneObject plusScene = AddLevelAsset("plus", demoManager);
            BinaryReader reader = new BinaryReader(File.OpenRead(Path.Combine(AssetLoader.GetModPath(this), "Maps", "demo.bpl")));
            BaldiLevel toModify = BaldiLevel.Read(reader);
            toModify.minLightColor = new UnityColor(0f,0f,0f);
            foreach (var item in toModify.rooms)
            {
                if ((item.name == "Classroom5") || (item.name == "Classroom3") || ((item.name == "Classroom6")))
                {
                    item.activity.type = "balloonbuster";
                }
                // update textures
                switch (item.type)
                {
                    case "class":
                        item.textureContainer = new TextureContainer("BlueCarpet", "WallWithMolding", "Ceiling");
                        break;
                    case "faculty":
                        item.textureContainer = new TextureContainer("BlueCarpet", "SaloonWall", "Ceiling");
                        break;
                    case "office":
                        item.textureContainer = new TextureContainer("BlueCarpet", "WallWithMolding", "Ceiling");
                        break;
                }
                item.items.Clear(); // fix that one bug
                foreach (var obj in item.basicObjects)
                {
                    if (obj.prefab == "bsodamachine" && (item.type != "classiccafe"))
                    {
                        obj.prefab = "dietbsodamachine";
                    }
                    if (item.type == "faculty")
                    {
                        if (obj.prefab == "zestymachine")
                        {
                            obj.prefab = "crazymachine_zesty";
                        }
                    }
                }
            }
            RoomInfo plusHall = toModify.rooms.First(x => x.type == "hall");
            List<BasicObjectInfo> infos = plusHall.basicObjects.Where(x => x.prefab == "locker").ToList();
            System.Random rng = new System.Random(33);
            for (int i = 0; i < 8; i++)
            {
                int chosenIndex = rng.Next(0, infos.Count);
                BasicObjectInfo inf = infos[chosenIndex];
                inf.prefab = "bluelocker";
                infos.RemoveAt(chosenIndex);
            }
            sceneObj.Add("plus", LevelImporter.CreateSceneObject(toModify));
            sceneObj["plus"].name = "plus" + "StyleScene";
            sceneObj["plus"].manager = plusStyleManager;
            sceneObj["plus"].levelAsset.name = "plus" + "LevelAsset";
            sceneObj["plus"].extraAsset.name = "plus" + "ExtraAsset";
            Debug.Log("Clearing: " + sceneObj["plus"].levelAsset.lights.RemoveAll(x => x.color == new Color(0f, 0f, 0f, 0f)));
            reader.Close();

            SceneObject plusScene = sceneObj["plus"];

            plusScene.extraAsset.minEventGap = 45f;
            plusScene.extraAsset.maxEventGap = 90f;
            plusScene.extraAsset.initialEventGap = 10f;
            plusScene.extraAsset.initialEventGap = 10f;
            plusScene.levelAsset.events = new List<RandomEvent>()
            {
                RandomEventMetaStorage.Instance.Get(RandomEventType.Snap).value,
                RandomEventMetaStorage.Instance.Get(RandomEventType.Flood).value,
                RandomEventMetaStorage.Instance.Get(RandomEventType.Fog).value,
                RandomEventMetaStorage.Instance.Get(RandomEventType.Gravity).value,
                RandomEventMetaStorage.Instance.Get(RandomEventType.Party).value,
                RandomEventMetaStorage.Instance.Get(RandomEventType.BalderDash).value
            };
            plusScene.extraAsset.totalPotentialNpcsToSpawn = 5;
            plusScene.extraAsset.potentialNpcs.AddRange(new WeightedNPC[]
            {
                new WeightedNPC()
                {
                    selection = NPCMetaStorage.Instance.Get(Character.Beans).value,
                    weight=100
                },
                new WeightedNPC()
                {
                    selection = NPCMetaStorage.Instance.Get(Character.Bully).value,
                    weight=75
                },
                new WeightedNPC()
                {
                    selection = NPCMetaStorage.Instance.Get(Character.Prize).value,
                    weight=75
                },
                new WeightedNPC()
                {
                    selection = NPCMetaStorage.Instance.Get(Character.Chalkles).value,
                    weight=100
                },
                new WeightedNPC()
                {
                    selection = NPCMetaStorage.Instance.Get(Character.Crafters).value,
                    weight=75
                },
                new WeightedNPC()
                {
                    selection = NPCMetaStorage.Instance.Get(Character.Pomp).value,
                    weight=10
                },
                new WeightedNPC()
                {
                    selection = NPCMetaStorage.Instance.Get(Character.LookAt).value,
                    weight=99999
                },
                new WeightedNPC()
                {
                    selection = classicCloudy,
                    weight=75
                }
            });

            yield return "Cleaning up...";
            Destroy(dummyObject);
            AddCodes();
            AddStyle(new ClassicStyleDefinition()
            {
                id="classic",
                name="Men_ClassicStyle",
                desc= "Men_ClassicStyleDesc",
                isWIP=false,
                hoverSprite=assetMan.Get<Sprite>("StyleClassic"),
                sceneObject=sceneObj["classic"]
            });
            AddStyle(new ClassicStyleDefinition()
            {
                id = "party",
                name = "Men_PartyStyle",
                desc = "Men_PartyStyleDesc",
                isWIP = true,
                hoverSprite = null,
                sceneObject = null
            });
            AddStyle(new ClassicStyleDefinition()
            {
                id = "demo",
                name = "Men_DemoStyle",
                desc = "Men_DemoStyleDesc",
                isWIP = false,
                hoverSprite = assetMan.Get<Sprite>("StyleDemo"),
                sceneObject = sceneObj["demo"]
            });
            AddStyle(new ClassicStyleDefinition()
            {
                id = "plus",
                name = "Men_PlusStyle",
                desc = "Men_PlusStyleDesc",
                isWIP = false,
                hoverSprite = assetMan.Get<Sprite>("StylePlus"),
                sceneObject = sceneObj["plus"]
            });
            /*AddStyle(new ClassicStyleDefinition()
            {
                id = "modern",
                name = "Men_ModernStyle",
                desc = "Men_ModernStyleDesc",
                isWIP = true,
                hoverSprite = null,
                sceneObject = null
            });
            AddStyle(new ClassicStyleDefinition()
            {
                id = "retro",
                name = "Men_RetroStyle",
                desc = "Men_RetroStyleDesc",
                isWIP = true,
                hoverSprite = null,
                sceneObject = null
            });*/
            yield return "Adding to MultiGame...";
            MultiGamePlugin.possibleGames.Add(new GameLauncherDefinition()
            {
                gameId = "classicremastered",
                autoFileName = "BBCR",
                website = "https://www.basicallygames.com/baldis-basics-classic",
                buttonClick = Resources.FindObjectsOfTypeAll<SoundObject>().First(x => x.name == "BAL_Slap"),
                sprite = AssetLoader.SpriteFromTexture2D(assetMan.Get<Texture2D>("BBCRLauncherThingy"), 1f),
                onPlayPressed = () =>
                {
                },
                titleHandler = typeof(ClassicTitleHandler),
            });
            if (!Chainloader.PluginInfos.ContainsKey("mtm101.rulerp.baldiplus.levelstudio")) yield break;
            yield return "Adding Studio Support...";
            RemasteredStudioSupport.AddStudioSupport();
        }
    }
}
