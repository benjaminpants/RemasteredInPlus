using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MTM101BaldAPI;
using MTM101BaldAPI.AssetTools;
using PlusLevelStudio;
using PlusLevelStudio.Editor;
using PlusLevelStudio.Editor.Tools;
using PlusStudioLevelLoader;
using UnityEngine;

namespace RemasteredInPlus.EditorSupport
{
    public static class RemasteredStudioSupport
    {
        static Sprite frameSprite;
        public static void AddStudioSupport()
        {
            frameSprite = AssetLoader.SpriteFromMod(RemasteredInPlusPlugin.Instance, Vector2.one / 2f, 1f, "Editor", "SlotBBCR.png");
            EditorInterface.AddWindow("classic", LevelLoaderPlugin.Instance.windowObjects["classic"]);
            Material[] mats = AssetFinder.FindAllOfType<Material>(true);
            Material twoBookSwingMat = new Material(mats.First(x => x.name == "SwingDoorTexture_Closed"));
            twoBookSwingMat.SetMainTexture(AssetLoader.TextureFromMod(RemasteredInPlusPlugin.Instance, "Editor", "SwingDoorClassic.png"));
            EditorInterface.AddDoor<DoorDisplay>("swingclassic", DoorIngameStatus.AlwaysObject, mats.First(x => x.name == "SwingDoorMask"), new Material[] { twoBookSwingMat , twoBookSwingMat });
            EditorInterface.AddNPCExtraVisual("classicbaldi","baldi");
            EditorInterface.AddNPCExtraVisual("classicsweep", "sweep");
            EditorInterface.AddNPCExtraVisual("classicplaytime", "playtime");
            EditorInterface.AddNPCExtraVisual("classicprize", "prize");
            EditorInterface.AddNPCExtraVisual("classicprincipal", "principal");
            EditorInterface.AddObjectVisualWithCustomBoxCollider("busbg", LevelLoaderPlugin.Instance.basicObjects["busbg"], new Vector3(50f,50f,1f), new Vector3(-1f, 5f, 3.95f));
            EditorInterface.AddObjectVisualWithCustomSphereCollider("giantglobe", LevelLoaderPlugin.Instance.basicObjects["giantglobe"], 2.5f, Vector3.up * 5f);
            EditorInterface.AddObjectVisual("bbcr_hatch", LevelLoaderPlugin.Instance.basicObjects["bbcr_hatch"], true);
            EditorInterface.AddExit("classicexit", RemasteredInPlusPlugin.assetMan.Get<Elevator>("classicExitPre"));
            LevelStudioPlugin.Instance.defaultRoomTextures.Add("classiccafe", new PlusStudioLevelFormat.TextureContainer(LevelStudioPlugin.Instance.defaultRoomTextures["cafeteria"]));
            ClassicGameManagerEditor gmEd = GameObject.Instantiate<ClassicGameManager>((ClassicGameManager)RemasteredInPlusPlugin.styles[0].sceneObject.manager, MTM101BaldiDevAPI.prefabTransform).gameObject.SwapComponent<ClassicGameManager, ClassicGameManagerEditor>();
            gmEd.name = "ClassicGameManagerEditor";
            LevelStudioPlugin.Instance.gameModeAliases.Add("classic", new EditorGameMode()
            {
                nameKey = "Ed_GameMode_Classic",
                descKey = "Ed_GameMode_Classic_Desc",
                hasSettingsPage = false,
                prefab = gmEd
            });
            EditorInterfaceModes.AddModeCallback(ModeCallback);
        }

        static Sprite DoSprite(string name)
        {
            return AssetLoader.SpriteFromMod(RemasteredInPlusPlugin.Instance, Vector2.one / 2f, 1f, "Editor", name + ".png");
        }

        static void ModeCallback(EditorMode mode, bool vanillaComplaint)
        {
            EditorInterfaceModes.AddToolToCategory(mode, "doors", new WindowTool("classic", DoSprite("window_classic")) { frameOverride = frameSprite });
            EditorInterfaceModes.InsertToolInCategory(mode, "doors", "door_swinging", new DoorTool("swingclassic", DoSprite("door_swingclassic")) { frameOverride = frameSprite });
            EditorInterfaceModes.AddToolsToCategory(mode, "posters", new EditorTool[]
            {
                new PosterTool("HNT_Windows") { frameOverride = frameSprite},
                new PosterTool("Chk_Lore") { frameOverride = frameSprite},
                new PosterTool("Chk_SoLong") { frameOverride = frameSprite}
            });
            if (mode.id != "rooms")
            {
                mode.availableGameModes.Add("classic");
            }
            try
            {
                if (mode.availableTools.ContainsKey("npcs"))
                {
                    EditorInterfaceModes.AddToolsToCategory(mode, "npcs", new EditorTool[]
                    {
                    new NPCExtraTool("classicbaldi", mode.availableTools["npcs"].Find(x => x.id == "npc_baldi").sprite) { frameOverride = frameSprite },
                    new NPCExtraTool("classicsweep", mode.availableTools["npcs"].Find(x => x.id == "npc_sweep").sprite) { frameOverride = frameSprite },
                    new NPCExtraTool("classicprincipal", mode.availableTools["npcs"].Find(x => x.id == "npc_principal").sprite) { frameOverride = frameSprite },
                    new NPCExtraTool("classicprize", mode.availableTools["npcs"].Find(x => x.id == "npc_prize").sprite) { frameOverride = frameSprite },
                    new NPCExtraTool("classicplaytime", mode.availableTools["npcs"].Find(x => x.id == "npc_playtime").sprite) { frameOverride = frameSprite },
                    });
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning(e);
            }
            if (mode.caresAboutSpawn)
            {
                EditorInterfaceModes.InsertToolsInCategory(mode, "tools", "exit_elevator_plantless", new EditorTool[]
                {
                    new ElevatorTool("classicexit", DoSprite("exit_classicexit_start"), true) { frameOverride = frameSprite },
                    new ElevatorTool("classicexit", DoSprite("exit_classicexit"), false) { frameOverride = frameSprite }
                });
            }
            EditorInterfaceModes.AddToolsToCategory(mode, "objects", new EditorTool[]
            {
                new ObjectToolNoRotation("giantglobe", DoSprite("object_giantglobe")) { frameOverride = frameSprite },
                new ObjectToolNoRotation("busbg", null) { frameOverride = frameSprite }
            });
            EditorInterfaceModes.AddToolToCategory(mode, "rooms", new RoomTool("classiccafe", DoSprite("room_classiccafe")) { frameOverride = frameSprite });
        }

        public class ClassicGameManagerEditor : ClassicGameManager
        {
            public override void LoadNextLevel()
            {
                if (secretAvailable)
                {
                    EditorPlayModeManager.Instance.Win("Uh oh... you may need some pointers...\nGood job?");
                    return;
                }
                EditorPlayModeManager.Instance.Win();
            }

            public override void Initialize()
            {
                base.Initialize();
                GameObject.Destroy(GameObject.FindObjectOfType<ElevatorScreen>().gameObject);
            }
        }
    }
}
