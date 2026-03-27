using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace RemasteredInPlus
{
    public class PlaceholderWinSpriteChange : MonoBehaviour
    {
        public Sprite spr;
        public Image toSwitch;
        void Awake()
        {
            ClassicGameManagerBase m = (ClassicGameManagerBase)Singleton<BaseGameManager>.Instance;
            if (m.secretAvailable)
            {
                toSwitch.sprite = spr;
            }
        }
    }
}
