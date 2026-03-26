using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

namespace RemasteredInPlus
{
    public class ModeSelector : MonoBehaviour
    {
        public ClassicStyleDefinition currentStyle;

        public TextMeshProUGUI styleText;

        public void Initialize(ClassicStyleDefinition style)
        {
            currentStyle = style;
            styleText.text = Singleton<LocalizationManager>.Instance.GetLocalizedText(style.name);
        }

        public void LoadCurrent()
        {
            ((ClassicTitleHandler)ClassicTitleHandler.Instance).LoadLevel(currentStyle.sceneObject);
        }
    }
}
