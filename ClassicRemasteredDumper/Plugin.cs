using BepInEx;
using HarmonyLib;
using PlusStudioLevelFormat;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace ClassicRemasteredDumper
{
    [BepInPlugin("mtm101.rulerp.bbcr.remasterddumper", "Classic Remastered Dumper", "0.0.0.0")]
    public class DumperPlugin : BaseUnityPlugin
    {

        public static Dictionary<Activity, string> activityMap = new Dictionary<Activity, string>();
        public static Dictionary<Texture2D, string> textureMap = new Dictionary<Texture2D, string>();
        public static Dictionary<Transform, string> prefabMap = new Dictionary<Transform, string>();
        public static Dictionary<Character, string> characterMap = new Dictionary<Character, string>();
        public static Dictionary<Items, string> itemMap = new Dictionary<Items, string>();
        public static Dictionary<string, string> lightsMap = new Dictionary<string, string>();

        static void AddPrefab(string key, GameObject obj)
        {
            if (obj == null)
            {
                Debug.LogWarning("Can't add: " + key);
                return;
            }
            prefabMap.Add(obj.transform, key);
        }

        public static void GetAllAssets()
        {
            activityMap.Clear();
            textureMap.Clear();
            prefabMap.Clear();
            itemMap.Clear();
            characterMap.Clear();
            lightsMap.Clear();
            Activity[] actvs = Resources.FindObjectsOfTypeAll<Activity>();
            Texture2D[] texes = Resources.FindObjectsOfTypeAll<Texture2D>();
            activityMap.Add(actvs.First(x => x.name == "NoActivity"), "notebook");
            activityMap.Add(actvs.First(x => x.name == "MathMachine"), "mathmachine");
            textureMap.Add(texes.First(x => x.name == "TileFloor"), "HallFloor");
            textureMap.Add(texes.First(x => x.name == "Wall"), "Wall");
            textureMap.Add(texes.First(x => x.name == "CeilingNoLight"), "Ceiling");
            textureMap.Add(texes.First(x => x.name == "Carpet"), "BlueCarpet");
            textureMap.Add(texes.First(x => x.name == "WallWithMolding"), "FacultyWall");
            textureMap.Add(texes.First(x => x.name == "Grass"), "Grass");
            textureMap.Add(texes.First(x => x.name == "fence"), "Fence");
            textureMap.Add(texes.First(x => x.name == "Transparent"), "None");
            textureMap.Add(texes.First(x => x.name == "NonCanonConnor"), "Connor");
            textureMap.Add(texes.First(x => x.name == "SaloonWall"), "SaloonWall");

            GameObject[] objects = Resources.FindObjectsOfTypeAll<GameObject>().Where(x => ((x.GetInstanceID() >= 0) && (x.transform.parent == null))).ToArray();
            AddPrefab("desk", objects.First(x => x.name == "Table_Test"));
            AddPrefab("bigdesk", objects.First(x => x.name == "BigDesk"));
            AddPrefab("cabinet", objects.First(x => x.name == "FilingCabinet_Tall"));
            AddPrefab("chair", objects.First(x => x.name == "Chair_Test"));
            AddPrefab("computer", objects.First(x => x.name == "MyComputer"));
            AddPrefab("locker", objects.First(x => x.name == "Locker"));
            AddPrefab("bluelocker", objects.First(x => x.name == "BlueLocker"));
            AddPrefab("decor_pencilnotes", objects.First(x => x.name == "Decor_PencilNotes"));
            AddPrefab("decor_papers", objects.First(x => x.name == "Decor_Papers"));
            AddPrefab("decor_globe", objects.First(x => x.name == "Decor_Globe"));
            AddPrefab("decor_notebooks", objects.First(x => x.name == "Decor_Notebooks"));
            AddPrefab("decor_lunch", objects.First(x => x.name == "Decor_Lunch"));
            AddPrefab("cafeteriatable", objects.First(x => x.name == "CafeteriaTable"));
            AddPrefab("bsodamachine", objects.First(x => x.name == "SodaMachine"));
            AddPrefab("zestymachine", objects.First(x => x.name == "ZestyMachine"));
            AddPrefab("crazymachine_bsoda", objects.First(x => x.name == "CrazyVendingMachineBSODA"));
            AddPrefab("crazymachine_zesty", objects.First(x => x.name == "CrazyVendingMachineZesty"));
            AddPrefab("waterfountain", objects.First(x => x.name == "WaterFountain"));
            AddPrefab("tree", objects.First(x => x.name == "TreeCG"));
            AddPrefab("appletree", objects.First(x => x.name == "AppleTree"));
            AddPrefab("hoop", objects.First(x => x.name == "HoopBase"));
            AddPrefab("payphone", objects.First(x => x.name == "PayPhone"));
            AddPrefab("tapeplayer", objects.First(x => x.name == "TapePlayer"));
            AddPrefab("plants_bbcroff", objects.First(x => x.name == "Plant"));
            AddPrefab("decor_banana", objects.First(x => x.name == "Decor_Banana"));
            AddPrefab("chairsanddesk", objects.First(x => x.name == "Chairs_Desk_Perfect"));
            AddPrefab("desk", objects.First(x => x.name == "Chairs_Desk_Base"));
            AddPrefab("giantglobe", objects.First(x => x.name == "GiantGlobe"));
            AddPrefab("busbg", objects.First(x => x.name == "Bus"));
            AddPrefab("bbcr_hatch", objects.First(x => x.name == "HatchTrigger"));

            itemMap.Add(Items.Quarter, "quarter");
            itemMap.Add(Items.DetentionKey, "keys");
            itemMap.Add(Items.ZestyBar, "zesty");
            itemMap.Add(Items.Teleporter, "teleporter");
            itemMap.Add(Items.Bsoda, "bsoda");
            itemMap.Add(Items.Boots, "boots");
            itemMap.Add(Items.AlarmClock, "clock");
            itemMap.Add(Items.ChalkEraser, "dirtychalk");
            itemMap.Add(Items.GrapplingHook, "grapple");
            itemMap.Add(Items.Wd40, "nosquee");
            itemMap.Add(Items.Nametag, "nametag");
            itemMap.Add(Items.Tape, "tape");
            itemMap.Add(Items.Scissors, "scissors");
            itemMap.Add(Items.Apple, "apple");
            itemMap.Add(Items.DoorLock, "swinglock");
            itemMap.Add(Items.PortalPoster, "portalposter");
            characterMap.Add(Character.Baldi, "classicbaldi");
            characterMap.Add(Character.Principal, "classicprincipal");
            characterMap.Add(Character.Sweep, "classicsweep");
            characterMap.Add(Character.Playtime, "classicplaytime");
            characterMap.Add(Character.Chalkles, "chalkface");
            characterMap.Add(Character.Bully, "bully");
            characterMap.Add(Character.Beans, "beans");
            characterMap.Add(Character.Prize, "prize");
            characterMap.Add(Character.Crafters, "crafters");
            characterMap.Add(Character.LookAt, "test");
            characterMap.Add(Character.Cumulo, "cloudy");

            lightsMap.Add("FluorescentLight", "fluorescent");
            lightsMap.Add("HangingLight", "standardhanging");
            lightsMap.Add("", "null");
            lightsMap.Add("CordedHangingLight", "cordedhanging");
        }

        static string GetAlias(Texture2D tex)
        {
            if (textureMap.ContainsKey(tex))
            {
                return textureMap[tex];
            }
            return "placeholder";
        }

        static IntVector2[] GetAllTilesBelongingToRoom(LevelDataContainer asset, int roomId)
        {
            return asset.tile.Where(x => x.roomId == roomId).Select(x => x.pos).ToArray();
        }

        public static void Dump()
        {
            bool dumpItemSpawns = true;
            Debug.Log("Performing dump...");
            DumperPlugin.GetAllAssets();
            SceneObject sceneToDump = Singleton<CoreGameManager>.Instance.sceneObject;
            LevelDataContainer toDump = sceneToDump.levelContainer;
            BaldiLevel level = new BaldiLevel(new ByteVector2((byte)toDump.levelSize.x, (byte)toDump.levelSize.z));
            level.skybox = "daystandard";
            for (int i = 0; i < toDump.tile.Length; i++)
            {
                TileData data = toDump.tile[i];
                level.cells[data.pos.x, data.pos.z] = new Cell(data.pos.ToByte())
                {
                    roomId = (ushort)(data.type == 16 ? 0 : (data.roomId + 1)),
                    walls = (Nybble)data.type
                };
            }
            for (int i = 0; i < toDump.rooms.Count; i++)
            {
                RoomData room = toDump.rooms[i];
                RoomInfo properties = new RoomInfo()
                {
                    textureContainer = new TextureContainer(GetAlias(room.florTex), GetAlias(room.wallTex), GetAlias(room.ceilTex)),
                    activity = ((room.activity == null) || (room.activity.prefab == null)) ? null : new ActivityInfo()
                    {
                        type = DumperPlugin.activityMap[room.activity.prefab],
                        position = room.activity.position.ToData(),
                        direction = room.activity.direction.ToData(),
                    },
                    type = "reflex"
                };
                properties.name = room.name;
                room.basicObjects.ForEach(x =>
                {
                    if (x.prefab == null) return;
                    if (dumpItemSpawns)
                    {
                        for (int j = 0; j < x.prefab.childCount; j++)
                        {
                            if (x.prefab.GetChild(j).name.StartsWith("ItemSpawn"))
                            {
                                Vector3 position = x.rotation * x.prefab.GetChild(j).localPosition;
                                position += x.position;
                                properties.itemSpawns.Add(new ItemSpawnInfo()
                                {
                                    position = new UnityVector2(position.x, position.z),
                                    weight = 100
                                });
                            }
                        }
                    }
                    if (prefabMap.ContainsKey(x.prefab))
                    {
                        properties.basicObjects.Add(new BasicObjectInfo()
                        {
                            prefab = prefabMap[x.prefab],
                            position = x.position.ToData(),
                            rotation = x.rotation.ToData(),
                        });
                    }
                    else
                    {
                        Debug.LogWarning("Couldn't find appropiate alias for: " + x.prefab.name);
                    }
                });
                switch (room.category)
                {
                    default:
                        properties.type = "reflex";
                        break;
                    case RoomCategory.Hall:
                        properties.type = "hall";
                        break;
                    case RoomCategory.Class:
                        properties.type = "class";
                        break;
                    case RoomCategory.Faculty:
                        properties.type = "faculty";
                        break;
                    case RoomCategory.Office:
                        properties.type = "office";
                        break;
                    case RoomCategory.Closet:
                        properties.type = "closet";
                        break;
                    case RoomCategory.Null:
                        if (room.roomFunction != null)
                        {
                            switch (room.roomFunction.name)
                            {
                                case "PlaygroundRoomFunction":
                                    properties.type = "outside";
                                    break;
                                case "CafeteriaRoomFunction":
                                    properties.type = "classiccafe";
                                    break;
                            }
                        }
                        break;
                }
                room.items.Do(x =>
                {
                    properties.items.Add(new ItemInfo()
                    {
                        item = itemMap[x.item.itemType],
                        position = (new Vector2(x.position.x, x.position.y)).ToData()
                    });
                });
                properties.minItemValue = room.itemValue;
                properties.maxItemValue = room.itemValue;
                level.rooms.Add(properties);
            }
            toDump.windows.ForEach(x =>
            {
                level.windows.Add(new WindowInfo()
                {
                    prefab = "classic",
                    direction = x.direction.ToData(),
                    position = x.position.ToByte(),
                });
            });
            toDump.tbos.ForEach(x =>
            {
                if (x.prefab.name == "ClassicDoor_Swinging")
                {
                    level.doors.Add(new DoorInfo()
                    {
                        prefab = "swingclassic",
                        position = x.position.ToByte(),
                        direction = x.direction.ToData(),
                        roomId = 1,
                    });
                }
                else if (x.prefab.name == "Door_Swinging")
                {
                    level.doors.Add(new DoorInfo()
                    {
                        prefab = "swinging",
                        position = x.position.ToByte(),
                        direction = x.direction.ToData(),
                        roomId = 1,
                    });
                }
                else
                {
                    Debug.LogWarning("Unrecognized TBOS: " + x.prefab.name);
                }
            });
            toDump.doors.ForEach(x =>
            {
                if (x.doorPre.name != "ClassDoor_Standard")
                {
                    Debug.LogWarning("Unknown door prefab!: " + x.doorPre.name);
                    return;
                }
                level.doors.Add(new DoorInfo()
                {
                    prefab="standard",
                    position = x.position.ToByte(),
                    direction = x.dir.ToData(),
                    roomId = (ushort)(x.roomId + 1)
                });
            });
            toDump.exits.ForEach(x =>
            {
                level.exits.Add(new ExitInfo()
                {
                    direction = x.direction.ToData(),
                    position = x.position.ToByte(),
                    isSpawn = x.spawn,
                    type = "classicexit"
                });
            });
            if (sceneToDump.extraAsset.npcSpawnPoints != null)
            {
                for (int i = 0; i < sceneToDump.extraAsset.npcSpawnPoints.Count; i++)
                {
                    level.npcs.Add(new NPCInfo()
                    {
                        position = sceneToDump.extraAsset.npcSpawnPoints[i].ToByte(),
                        npc = characterMap[sceneToDump.extraAsset.npcsToSpawn[i].Character]
                    });
                }
            }

            // go through every room again to figure out where valid tiles are
            for (int i = 0; i < toDump.rooms.Count; i++)
            {
                // i fucking hate bbcr WHY IS THIS CALCULATED HERE
                IntVector2[] ownedTiles = GetAllTilesBelongingToRoom(toDump, i);
                if (toDump.rooms[i].offLimits)
                {
                    Debug.Log("Room: " + toDump.rooms[i].name + " was marked offLimits... marking all cells as secret");
                    ownedTiles.Do(x =>
                    {
                        level.secretCells[x.x, x.z] = true;
                    });
                    continue;
                }
                Debug.Log(i + "owns " + ownedTiles.Length + " tiles.");
                ownedTiles.Do(x =>
                {
                    level.entitySafeCells[x.x, x.z] = !Singleton<BaseGameManager>.Instance.Ec.TileFromPos(x).containsObject;
                    level.eventSafeCells[x.x, x.z] = !Singleton<BaseGameManager>.Instance.Ec.TileFromPos(x).containsObject;
                    level.coverage[x.x, x.z] = Singleton<BaseGameManager>.Instance.Ec.TileFromPos(x).containsObject ? (PlusCellCoverage.North | PlusCellCoverage.South | PlusCellCoverage.East | PlusCellCoverage.West | PlusCellCoverage.Down | PlusCellCoverage.Up) : PlusCellCoverage.None;
                });
            }

            toDump.posters.ForEach(x =>
            {
                level.posters.Add(new PosterInfo()
                {
                    position = x.position.ToByte(),
                    direction = x.direction.ToData(),
                    poster = x.poster.name
                });
            });

            toDump.lights.ForEach(x =>
            {
                if (x.strength >= 255)
                {
                    Debug.LogWarning("Light has strength > 255!");
                }
                string keyToSearchFor = "";
                if (x.prefab)
                {
                    keyToSearchFor = x.prefab.name;
                }
                if (!lightsMap.ContainsKey(keyToSearchFor))
                {
                    Debug.LogWarning("Unknown light prefab: " + keyToSearchFor);
                    keyToSearchFor = "FluorescentLight";
                }
                level.lights.Add(new LightInfo()
                {
                    color = x.color.ToData(),
                    position = x.position.ToByte(),
                    strength = (byte)x.strength,
                    prefab = lightsMap[keyToSearchFor]
                });
            });

            level.minLightColor = sceneToDump.extraAsset.minLightColor.ToData();
            level.lightMode = (PlusLightMode)sceneToDump.extraAsset.lightMode;

            BinaryWriter writer = new BinaryWriter(File.OpenWrite(Path.Combine(Application.streamingAssetsPath, "classic.bpl")));
            level.Write(writer);
            writer.Close();
            Debug.Log("Dump done! Output should be in StreamingAssets...");
            // dump baldi
            Baldi baldi = (Baldi)sceneToDump.extraAsset.npcsToSpawn.First(x => x.Character == Character.Baldi);
            AnimationCurve slapCurve = (AnimationCurve)AccessTools.Field(typeof(Baldi), "slapCurve").GetValue(baldi);
            AnimationCurve speedCurve = (AnimationCurve)AccessTools.Field(typeof(Baldi), "speedCurve").GetValue(baldi);
            StringBuilder strBuilder = new StringBuilder();
            strBuilder.AppendLine("slapCurve:");
            slapCurve.keys.Do(x =>
            {
                strBuilder.AppendLine("inTangent: " + x.inTangent.ToString());
                strBuilder.AppendLine("inWeight: " + x.inWeight.ToString());
                strBuilder.AppendLine("outTangent: " + x.outTangent.ToString());
                strBuilder.AppendLine("outWeight: " + x.outWeight.ToString());
                strBuilder.AppendLine("time: " + x.time.ToString());
                strBuilder.AppendLine("value: " + x.value.ToString());
                strBuilder.AppendLine("weightedMode: " + x.weightedMode.ToString());
            });
            strBuilder.AppendLine("speedCurve:");
            speedCurve.keys.Do(x =>
            {
                strBuilder.AppendLine("inTangent: " + x.inTangent.ToString());
                strBuilder.AppendLine("inWeight: " + x.inWeight.ToString());
                strBuilder.AppendLine("outTangent: " + x.outTangent.ToString());
                strBuilder.AppendLine("outWeight: " + x.outWeight.ToString());
                strBuilder.AppendLine("time: " + x.time.ToString());
                strBuilder.AppendLine("value: " + x.value.ToString());
                strBuilder.AppendLine("weightedMode: " + x.weightedMode.ToString());
            });

            File.WriteAllText(Path.Combine(Application.streamingAssetsPath, "baldispeeds.txt"), strBuilder.ToString());
        }

        void Awake()
        {
            Harmony harmony = new Harmony("mtm101.rulerp.bbcr.remasterddumper");
            harmony.PatchAll();
        }
    }

    [HarmonyPatch(typeof(ItemManager))]
    [HarmonyPatch("Update")]
    class ItemPatch
    {
        static void Prefix()
        {
            if (Input.GetKeyDown(KeyCode.Backspace))
            {
                DumperPlugin.Dump();
            }
        }
    }
}
