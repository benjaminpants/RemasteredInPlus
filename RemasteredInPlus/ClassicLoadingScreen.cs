// Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// ClassicLoadScreen
using UnityEngine;
using UnityEngine.UI;

namespace RemasteredInPlus
{
    public class ClassicLoadScreen : MonoBehaviour
    {
        public static ClassicLoadScreen Instance;

        public Transform faceAnchor;

        private Vector3 pos;

        private float val;

        private float height;

        private float speed;

        private float time;

        public Image theChosenOne;

        public Sprite badli;

        private void OnEnable()
        {
            if (Random.Range(0, 256) == 0)
            {
                theChosenOne.sprite = badli;
            }
            UpdatePosition();
            Instance = this;
        }

        private void Update()
        {
            if (!Singleton<GlobalCam>.Instance.TransitionActive)
            {
                UpdatePosition();
            }
        }

        private void UpdatePosition()
        {
            val += 48f * Time.unscaledDeltaTime * speed;
            time += Time.unscaledDeltaTime * speed;
            speed = Mathf.Min(1f, speed + Time.unscaledDeltaTime);
            if (val >= 192f)
            {
                val -= 192f;
            }
            height = Mathf.Sin(time) * 128f;
            pos.x = Mathf.RoundToInt(val);
            pos.y = Mathf.RoundToInt(height);
            faceAnchor.localPosition = pos;
        }
    }


}