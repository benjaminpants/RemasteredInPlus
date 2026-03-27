using HarmonyLib;
using MTM101BaldAPI.Registers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEngine;

namespace RemasteredInPlus
{
    public class ClassicDemoGameManager :  ClassicGameManager
    {
        public WeightedItemObject[] potItems = new WeightedItemObject[0];

        protected override void AwakeFunction()
        {
            base.AwakeFunction();
            secretAvailable = false;
            disableBaldiAnger = false;
        }

        public override void Initialize()
        {
            base.Initialize();
            SpawnItems();
        }

        public virtual void SpawnItems()
        {
            System.Random rng = new System.Random();
            // do item spawns here!
            foreach (RoomController rc in ec.rooms)
            {
                List<WeightedSelection<ItemObject>> randomItems = WeightedItemObject.Convert(new List<WeightedItemObject>(potItems));
                rc.currentItemValue = rc.maxItemValue;
                randomItems.RemoveAll(x => x.selection.value > rc.currentItemValue);
                while (randomItems.Count > 0)
                {
                    ItemObject chosenItem = WeightedItemObject.ControlledRandomSelectionList(randomItems, rng);
                    ec.RespawnItemInRoom(chosenItem, rc);
                    rc.currentItemValue -= chosenItem.value;
                    randomItems.RemoveAll(x => x.selection.value > rc.currentItemValue);
                }
            }
        }

        public int bonusProblemsDone = 0;

        static FieldInfo _notebook = AccessTools.Field(typeof(Activity), "notebook");

        public override void ActivityCompleted(bool correct, Activity activity)
        {
            base.ActivityCompleted(correct, activity);
            if (activity.InBonusMode)
            {
                bonusProblemsDone++;
                if (bonusProblemsDone >= 6)
                {
                    Notebook notebook = ((Notebook)_notebook.GetValue(activity));
                    ec.CreateItem(activity.room, ItemMetaStorage.Instance.FindByEnum(Items.PortalPoster).value, new Vector2(notebook.transform.position.x, notebook.transform.position.z));
                }
            }
            if (problems == 1)
            {
                foreach (Activity act in ec.activities)
                {
                    if (!act.IsCompleted)
                    {
                        act.Corrupt(true);
                    }
                }
                if (correct)
                {
                    SpawnQuarter();
                }
            }
            else if (problems == 2)
            {
                foreach (Activity act in ec.activities)
                {
                    if (act.Corrupted && (!act.IsCompleted))
                    {
                        act.Corrupt(false);
                    }
                }
            }
            if (!correct && !spoopMode)
            {
                BeginSpoopMode();
                StartEventTimersTrack();
                Singleton<MusicManager>.Instance.StopMidi();
            }
        }

        protected override void AllNotebooks()
        {
            base.AllNotebooks();
            Singleton<MusicManager>.Instance.PlayMidi("Level_1_End", true);
            foreach (Activity activity in ec.activities)
            {
                if (activity != lastActivity)
                {
                    activity.Corrupt(false);
                    activity.SetBonusMode(true);
                }
            }
        }

        public override void BeginSpoopMode()
        {
            base.BeginSpoopMode();
        }

        protected List<Coroutine> randomEventTimers = new List<Coroutine>();
        protected void StartEventTimersTrack()
        {
            RemasteredInPlusPlugin.StartTrackingCoroutines();
            ec.StartEventTimers();
            randomEventTimers.AddRange(RemasteredInPlusPlugin.StopTrackingCoroutines());
        }

        public override void CallSpecialManagerFunction(int val, GameObject source)
        {
            if (val == 0)
            {
                secretAvailable = true;
                LoadNextLevel();
            }
        }
    }

    public class ClassicPlusGameManager : ClassicDemoGameManager
    {
        public RandomEvent timeOutEventPre;
        public RandomEvent timeOutEvent;
        public ItemObject busPass;
        protected override void ElevatorClosed(Elevator elevator, int elevatorsClosed)
        {
        }

        public override void Initialize()
        {
            base.Initialize();
            doesAllNotebooks = false;
            timeOutEvent = GameObject.Instantiate<RandomEvent>(timeOutEventPre);
            timeOutEvent.Initialize(ec, new System.Random());
            PlayerManager pm = Singleton<CoreGameManager>.Instance.GetPlayer(0);
            pm.itm.defaultInventorySize = 5;
            pm.itm.UpdateTargetInventorySize();
        }

        public override void SpawnItems()
        {
            RoomController[] validRooms = ec.rooms.Where(x => x.maxItemValue >= 70 && (x.AvailableItemRespawnPoints > 0)).ToArray();
            RoomController chosenRoom = validRooms[UnityEngine.Random.Range(0, validRooms.Length)];
            chosenRoom.maxItemValue = 0;
            chosenRoom.minItemValue = 0;
            ec.RespawnItemInRoom(busPass, chosenRoom);
            foreach (var item in ec.rooms)
            {
                item.maxItemValue *= 2;
                item.minItemValue *= 2;
            }
            base.SpawnItems();
        }

        protected override void AllNotebooks()
        {
            base.AllNotebooks();
            foreach (var item in randomEventTimers)
            {
                ec.StopCoroutine(item);
            }
            Singleton<CoreGameManager>.Instance.GetHud(0).BaldiTv.AnnounceEvent(timeOutEvent.EventIntro);
            timeOutEvent.Begin();
        }

        public override void LoadNextLevel()
        {
            secretAvailable = Singleton<CoreGameManager>.Instance.GetPlayer(0).itm.Has(Items.BusPass);
            base.LoadNextLevel();
        }
    }
}
