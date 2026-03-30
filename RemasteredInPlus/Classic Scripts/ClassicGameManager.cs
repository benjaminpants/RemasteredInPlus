using HarmonyLib;
using MTM101BaldAPI;
using MTM101BaldAPI.PlusExtensions;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using UnityEngine;

namespace RemasteredInPlus
{

    public class ClassicGameManagerBase : BaseGameManager
    {
        public bool spoopMode = false;
        public bool gameFinished = false;
        public GameObject lightBuzzPre;
        public HappyBaldi happyBaldiPre;
        public HappyBaldi currentHappyBaldi;
        public LoopingSoundObject chaos1;
        public LoopingSoundObject chaos2;
        protected YCTP currentYCTP;
        public YCTP yctpPrefab;
        public ChallengeWin winScreen;
        public bool secretAvailable = true;
        public bool disableBaldiAnger = true;

        protected virtual void OpenNotebook()
        {
            PlayerManager pm = Singleton<CoreGameManager>.Instance.GetPlayer(0);
            pm.plm.stamina = Mathf.Max(pm.plm.stamina, pm.plm.StaminaMax);
            currentYCTP = GameObject.Instantiate<YCTP>(yctpPrefab);
            currentYCTP.Initialize(this, FoundNotebooks > 1);
            Singleton<GlobalCam>.Instance.FadeIn(UiTransition.Dither, 0.01666667f);
            Singleton<CoreGameManager>.Instance.disablePause = true;
            Time.timeScale = 0f;
            AudioListener.pause = true;
        }

        public virtual void OnYCTPProblemAnswered(bool answeredCorrectly)
        {

        }


        public virtual void SpawnQuarter()
        {
            Transform quarterSpawn = currentHappyBaldi.transform.Find("QuarterSpawn");
            ec.CreateItem(ec.mainHall, MTM101BaldiDevAPI.itemMetadata.FindByEnum(Items.Quarter).value, new Vector2(quarterSpawn.position.x, quarterSpawn.position.z));
        }

        protected void CreateHappyBaldi()
        {
            currentHappyBaldi = GameObject.Instantiate<HappyBaldi>(happyBaldiPre, ec.transform);
            currentHappyBaldi.Ec = ec;
            currentHappyBaldi.transform.position = ec.spawnPoint + Singleton<CoreGameManager>.Instance.GetPlayer(0).transform.forward * 15f;
        }

        // ORIGINAL CODE BY MYSTMAN12, ADAPTED FOR BBP BY MTM101
        protected IEnumerator LightChanger(List<Cell> lights, bool on, float delay)
        {
            float time = delay;
            while (lights.Count > 0)
            {
                while (time > 0f)
                {
                    time -= Time.deltaTime;
                    yield return null;
                }
                time = delay;
                int index = UnityEngine.Random.Range(0, lights.Count);
                //originalColors[lights[index].position.x, lights[index].position.z] = lights[index].lightColor;
                lights[index].lightColor = Color.red;
                lights[index].SetLight(on);
                lights.RemoveAt(index);
            }
        }

        public void SpawnHallQuarter()
        {
            List<Cell> list = ec.mainHall.AllTilesNoGarbage(false, false);
            Cell cell = null;
            while (cell == null)
            {
                if (list.Count == 0) return;
                int index = UnityEngine.Random.Range(0, list.Count);
                if (list[index].position.z < 15)
                {
                    list.RemoveAt(index);
                }
                else
                {
                    cell = list[index];
                }
            }
            ec.CreateItem(cell.room, MTM101BaldiDevAPI.itemMetadata.FindByEnum(Items.Quarter).value, new Vector2(cell.FloorWorldPosition.x, cell.FloorWorldPosition.z));
        }

        public override void Initialize()
        {
            base.Initialize();
            RemasteredInPlusPlugin.ApplyPlayerMods(CoreGameManager.Instance.GetPlayer(0));
        }

        public virtual bool ShowYTPCounter()
        {
            return false;
        }

        public override void BeginSpoopMode()
        {
            spoopMode = true;
            base.BeginSpoopMode();
            IntVector2 rangeTopLeft = new IntVector2(UnityEngine.Random.Range(6, 20), UnityEngine.Random.Range(3, 31));
            for (int x = rangeTopLeft.x; x < rangeTopLeft.x + 8; x++)
            {
                for (int y = rangeTopLeft.z; y < rangeTopLeft.z + 8; y++)
                {
                    Cell cell = ec.CellFromPosition(x, y);
                    if (cell.hasLight && !cell.permanentLight)
                    {
                        cell.SetLight(false);
                        cell.hasLight = false; //keep this light off
                        GameObject.Instantiate<GameObject>(lightBuzzPre).transform.position = cell.FloorWorldPosition;
                        break;
                    }
                }
            }
            StartCoroutine(SpoopSoundDelay());
        }

        private IEnumerator SpoopSoundDelay()
        {
            yield return null;
            ec.MakeNoise(Singleton<CoreGameManager>.Instance.GetPlayer(0).transform.position, 0);
        }

        public override void CollectNotebooks(int count)
        {
            if (disableBaldiAnger)
            {
                notebookAngerVal = 0;
            }
            base.CollectNotebooks(count);
            //Singleton<CoreGameManager>.Instance.GetHud(0).UpdateNotebookText(0, foundNotebooks + "/" + Mathf.Max(ec.notebookTotal, foundNotebooks), count > 0);
        }

        public override void BeginPlay()
        {
            base.BeginPlay();
            Singleton<CoreGameManager>.Instance.sceneObject.usesMap = false;
            SpawnHallQuarter();
            // instead of performing the speed change here, i simply use an altered CoreGameManager and player prefab
            Singleton<MusicManager>.Instance.PlayMidi("school", true);
            FixExits();
        }

        // BB+ manually hides the tile the elevator is at
        // BBCR does not have this code, so we have to manually fix it here
        void FixExits()
        {
            foreach (Elevator elevator in ec.ElevatorManager.Elevators)
            {
                if (!(elevator is ReimplementedClassicExit)) continue;
                // dont call getOpposite because door direction is already opposite
                ec.CellFromPosition(elevator.Door.position + elevator.Door.direction.ToIntVector2()).HideTile(false);
            }
        }

        private List<Elevator> previouslyOOOElevators = new List<Elevator>();
        private List<Elevator> oooElevators = new List<Elevator>();
        protected override void VirtualUpdate()
        {
            base.VirtualUpdate();
            oooElevators.Clear();
            foreach (var item in ec.Elevators)
            {
                if (item.CurrentState == ElevatorState.OutOfOrder)
                {
                    oooElevators.Add(item);
                }    
            }
            bool shouldRefresh = false;
            foreach (var item in oooElevators)
            {
                if (!previouslyOOOElevators.Contains(item))
                {
                    ElevatorClosed(item, oooElevators.Count);
                    shouldRefresh = true;
                }
            }
            if (shouldRefresh)
            {
                previouslyOOOElevators.Clear();
                previouslyOOOElevators.AddRange(oooElevators);
            }
        }

        protected virtual void ElevatorClosed(Elevator elevator, int elevatorsClosed)
        {

        }
    }

    public class ClassicGameManager : ClassicGameManagerBase
    {
        public SoundObject[] audQuarter;
        public SoundObject allNotebooks;
        public bool doesAllNotebooks = true;

        static FieldInfo _happyBaldiAudMan = AccessTools.Field(typeof(HappyBaldi), "audMan");
        public override void SpawnQuarter()
        {
            base.SpawnQuarter();
            AudioManager happyBaldAud = ((AudioManager)_happyBaldiAudMan.GetValue(currentHappyBaldi));
            happyBaldAud.FlushQueue(true);
            for (int i = 0; i < audQuarter.Length; i++)
            {
                happyBaldAud.QueueAudio(audQuarter[i]);
            }
        }

        public override void OnYCTPProblemAnswered(bool answeredCorrectly)
        {
            base.OnYCTPProblemAnswered(answeredCorrectly);
            if (answeredCorrectly)
            {
                secretAvailable = false;
            }
        }

        public override void BeginPlay()
        {
            base.BeginPlay();
            if (ClassicLoadScreen.Instance)
            {
                Singleton<GlobalCam>.Instance.Transition(UiTransition.Dither, 0.01666667f);
                GameObject.Destroy(ClassicLoadScreen.Instance.gameObject);
            }
        }
        public override void CollectNotebook(Notebook notebook)
        {
            base.CollectNotebook(notebook);
            if (notebook.activity.GetType().Name == "NoActivity")
            {
                OpenNotebook();
            }
        }

        public bool doorsUnlocked = false;
        public override void CollectNotebooks(int count)
        {
            base.CollectNotebooks(count);
            if ((foundNotebooks >= 2) && !doorsUnlocked)
            {
                foreach (ClassicSwingDoor allClassicDoor in ClassicSwingDoor.allClassicDoors)
                {
                    allClassicDoor.Unlock();
                }
                doorsUnlocked = true;
            }
        }

        protected override void ElevatorClosed(Elevator elevator, int elevatorsClosed)
        {
            if (elevatorsClosed == 1)
            {
                Shader.SetGlobalColor("_SkyboxColor", Color.red);
                Singleton<MusicManager>.Instance.SetSpeed(0.1f);
                List<Cell> lights = new List<Cell>();
                foreach (Cell light in ec.lights)
                {
                    if (light.lightStrength <= 1)
                    {
                        light.lightColor = Color.red;
                        light.SetLight(true);
                    }
                    else
                    {
                        lights.Add(light);
                    }
                }
                StartCoroutine(LightChanger(lights, true, 0.2f));
            }
            else if (elevatorsClosed == 2)
            {
                Singleton<MusicManager>.Instance.QueueFile(chaos1, true);
                Singleton<MusicManager>.Instance.MidiPlayer.MPTK_Transpose = UnityEngine.Random.Range(-24, -12);
            }
            else if (elevatorsClosed == 3)
            {
                Singleton<MusicManager>.Instance.QueueFile(chaos2, true);
                if (!Singleton<PlayerFileManager>.Instance.reduceFlashing)
                {
                    ec.standardDarkLevel = new Color(0.2f, 0f, 0f);
                    ec.FlickerLights(true);
                }
                // hm... check if setting speed to 0 does the same thing.
                for (int i = 0; i < Singleton<MusicManager>.Instance.MidiPlayer.Channels.Length; i++)
                {
                    Singleton<MusicManager>.Instance.MidiPlayer.MPTK_ChannelEnableSet(i, false);
                }
            }
        }

        public override void Initialize()
        {
            ec.spawnPoint += (ec.spawnRotation * Vector3.forward) * 10f;
            base.Initialize();
            CreateHappyBaldi();
        }

        protected override void AllNotebooks()
        {
            if (doesAllNotebooks)
            {
                Singleton<CoreGameManager>.Instance.GetHud(0).BaldiTv.Speak(allNotebooks);
            }
            base.AllNotebooks();
        }

        public override void BeginSpoopMode()
        {
            base.BeginSpoopMode();
            Destroy(currentHappyBaldi.gameObject);
            ec.SpawnNPCs();
            if (!allNotebooksFound)
            {
                ec.ElevatorManager.SetAllElevators(ElevatorState.NoPower);
            }
            Singleton<MusicManager>.Instance.StopMidi();
        }

        public override void LoadNextLevel()
        {
            ec.gameObject.SetActive(false);
            AudioListener.pause = true;
            Time.timeScale = 0f;
            Singleton<CoreGameManager>.Instance.disablePause = true;
            winScreen.gameObject.SetActive(true);
            Singleton<GlobalCam>.Instance.FadeIn(UiTransition.Dither, 0.01666667f);
        }
    }
}
