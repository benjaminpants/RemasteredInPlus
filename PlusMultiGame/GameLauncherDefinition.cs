using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.Events;

namespace PlusMultiGame
{
    public class GameLauncherDefinition
    {
        public string gameId;
        public Sprite sprite;
        public SoundObject buttonClick;
        public string website;
        public Action onPlayPressed;
        public string autoFileName = "";
        public Type titleHandler;
    }

    public abstract class GameTitleHander : MonoBehaviour
    {
        public static GameTitleHander Instance;

        protected GameObject optionsMenu;

        public virtual void OpenOptionsMenu()
        {
            StandardMenuButton backButton = optionsMenu.transform.Find("Base").Find("BackButton").GetComponent<StandardMenuButton>();
            backButton.OnPress = new UnityEvent();
            backButton.OnPress.AddListener(RerouteOptionsButton());
            optionsMenu.SetActive(true);
        }

        public abstract UnityAction RerouteOptionsButton();

        public abstract void CreateTitleScreen();

        void Awake()
        {
            Instance = this;
            optionsMenu = Resources.FindObjectsOfTypeAll<GameObject>().First(x => (x.name == "Options" && x.scene.name == "MainMenu" && (x.transform.parent == null)));
        }
    }

    public class PlusTitleHandler : GameTitleHander
    {
        public override void CreateTitleScreen()
        {
            // i didnt want to do this but im lazy so
            // there is a hard coded exception for any mode with the id of "plus"


            // if name entry is unable to be found with GameObject.Find that means we need to enable the main menu
            /*if (GameObject.Find("NameEntry") == null)
            {
                Resources.FindObjectsOfTypeAll<GameObject>().First(x => (x.name == "Menu" && x.scene.name == "MainMenu" && (x.transform.parent == null))).SetActive(true);
            }*/
        }

        public override UnityAction RerouteOptionsButton()
        {
            throw new NotImplementedException();
        }
    }
}
