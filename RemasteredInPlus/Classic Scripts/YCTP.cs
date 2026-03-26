using MTM101BaldAPI.Components;
using MTM101BaldAPI.Components.Animation;
using MTM101BaldAPI.Registers;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RemasteredInPlus
{
    public class YCTP : MonoBehaviour
    {
        public ClassicGameManagerBase cbm;
        public AudioManager baldiAudMan;
        public CustomVolumeAnimator volumeAnimator;
        public CustomImageAnimator baldiAnimator;
        public SoundObject[] audIntro;
        public Sprite[] signage = new Sprite[2];
        public Image[] indicators = new Image[3];
        public SoundObject[] audNumbers;
        public SoundObject[] audOperators;
        public SoundObject[] audPraises;
        public SoundObject[] audProblems;
        public SoundObject audGlitch;
        public SoundObject audEquals;
        public GameObject baldiCover;

        public string[] victoryKeys = new string[]
        {
            "YCTP_Victory1"
        };
        public string[] recoveryKeys = new string[]
        {
            "YCTP_Recover1",
            "YCTP_Recover2"
        };
        public string[] failKeys = new string[]
        {
            "YCTP_Fail1",
            "YCTP_Fail2"
        };
        public string completeFailKey = "YCTP_CompleteFail";

        protected int currentProblem;
        protected int totalCorrect;
        protected int correctAnswer;
        protected bool wrongAnswerSubmitted = false;

        public TextMeshProUGUI problemText;
        public TextMeshProUGUI submissionText;

        public bool baldiGone = false;

        protected float extraDelay = 0f;

        public virtual string learnSong => RemasteredInPlusPlugin.yctpThemeMidi;

        protected virtual void DefineAnimations()
        {
            List<string> talkAnims = new List<string>();
            Dictionary<string, SpriteAnimation> animations = new Dictionary<string, SpriteAnimation>();
            for (int i = 0; i < RemasteredInPlusPlugin.happyBaldiFrames.Length; i++)
            {
                animations.Add("happy" + i, new SpriteAnimation(1, new Sprite[] { RemasteredInPlusPlugin.happyBaldiFrames[i] }));
                talkAnims.Add("happy" + i);
            }
            animations.Add("angry", new SpriteAnimation(5, RemasteredInPlusPlugin.angryBaldiFrames));
            baldiAnimator.LoadAnimations(animations);
            volumeAnimator.animator = baldiAnimator; // this is stupid but ok
            volumeAnimator.animations = talkAnims.ToArray();
        }

        void SetIndicator(int problem, bool correct)
        {
            indicators[problem].gameObject.SetActive(true);
            indicators[problem].sprite = correct ? signage[1] : signage[0];
        }

        float originalTimeScale = 1f;

        public bool shouldCorruptMath = false;
        public void Initialize(ClassicGameManagerBase cgm, bool corrupted)
        {
            Singleton<InputManager>.Instance.ActivateActionSet("Interface");
            cbm = cgm;
            originalTimeScale = Time.timeScale;
            baldiGone = cbm.spoopMode;
            shouldCorruptMath = corrupted;
            DefineAnimations();
            if (baldiGone)
            {
                baldiCover.SetActive(true);
            }
        }

        void NewProblem(bool corrupted)
        {
            ClearSubmission();
            currentProblem++;
            if (!baldiGone)
            {
                baldiAudMan.QueueAudio(audProblems[currentProblem - 1]);
            }
            string problemTitle = Singleton<LocalizationManager>.Instance.GetLocalizedText("YCTP_Solve" + currentProblem);
            if (!corrupted)
            {
                int number1 = UnityEngine.Random.Range(0, 10);
                int number2 = UnityEngine.Random.Range(0, 10);
                Operator op = (Operator)UnityEngine.Random.Range(0,2);
                switch (op)
                {
                    case Operator.Addition:
                        correctAnswer = number1 + number2;
                        break;
                    case Operator.Subtraction:
                        correctAnswer = number1 - number2;
                        break;
                    case Operator.Multiplication:
                        correctAnswer = number1 * number2;
                        break;
                    case Operator.Division:
                        correctAnswer = Mathf.RoundToInt(number1 / number2);
                        break;
                }
                if (!baldiGone)
                {
                    baldiAudMan.QueueAudio(audNumbers[number1]);
                    baldiAudMan.QueueAudio(audOperators[(int)op]);
                    baldiAudMan.QueueAudio(audNumbers[number2]);
                }
                problemText.text = problemTitle + number1 + op.String() + number2 + "=?";
            }
            else
            {
                int number1 = UnityEngine.Random.Range(1000000000, int.MaxValue);
                int number2 = UnityEngine.Random.Range(1000000000, int.MaxValue);
                string extraCorruption = Time.frameCount.ToString() + cbm.FoundNotebooks + cbm.NotebookTotal + UnityEngine.Random.Range(0, int.MaxValue);
                Operator op1 = (Operator)UnityEngine.Random.Range(0, 4);
                Operator op2 = (Operator)UnityEngine.Random.Range(0, 4);
                problemText.text = problemTitle + number1 + op1.String() + number2 + op2.String() + extraCorruption + "=?";
                correctAnswer = int.MaxValue;
                if (!baldiGone)
                {
                    baldiAudMan.QueueAudio(audGlitch);
                    baldiAudMan.QueueAudio(audOperators[(int)op1]);
                    baldiAudMan.QueueAudio(audGlitch);
                    baldiAudMan.QueueAudio(audOperators[(int)op2]);
                    baldiAudMan.QueueAudio(audGlitch);
                }

            }
            if (!baldiGone)
            {
                baldiAudMan.QueueAudio(audEquals);
            }
        }


        protected string currentSubmission = "";
        bool isNegative = false;
        public void NumberEntered(int number)
        {
            if (number >= 0)
            {
                if (currentSubmission.Length < 9)
                {
                    currentSubmission += number;
                }
            }
            else
            {
                isNegative = !isNegative;
            }
            UpdateSubmission();
        }

        public void ClearSubmission()
        {
            currentSubmission = "";
            isNegative = false;
            UpdateSubmission();
        }

        void UpdateSubmission()
        {
            submissionText.text = (isNegative ? "-" : "") + currentSubmission;
        }

        private void MidiLoop(string midiName)
        {
            if (currentProblem >= 2)
            {
                Singleton<MusicManager>.Instance.MidiPlayer.MPTK_ChannelEnableSet(3, true);
            }
            if (currentProblem >= 3)
            {
                Singleton<MusicManager>.Instance.MidiPlayer.MPTK_ChannelEnableSet(4, true);
            }
        }

        void OnEnable()
        {
            MusicManager.OnMidiLoop += MidiLoop;
        }
        void OnDisable()
        {
            MusicManager.OnMidiLoop -= MidiLoop;
        }

        void BeginSpoopModeAndAngerBaldi(bool alwaysGetMainAnger = false)
        {
            if (cbm != null && !cbm.spoopMode && !cbm.gameFinished)
            {
                cbm.BeginSpoopMode();
                baldiGone = true;
            }
            Baldi baldi = cbm.Ec.GetBaldi();
            if (baldi)
            {
                if (currentProblem < 3)
                {
                    baldi.GetExtraAnger(1f);
                    if (alwaysGetMainAnger)
                    {
                        baldi.GetAngry(1f);
                    }
                }
                else
                {
                    baldi.GetAngry(1f);
                    if (totalCorrect == 0)
                    {
                        cbm.Ec.MakeNoise(Singleton<CoreGameManager>.Instance.GetPlayer(0).transform.position, 79);
                    }
                }
            }
        }

        public void SubmitAnswer()
        {
            if (waiting) return;
            if (currentSubmission == "")
            {
                currentSubmission = "1234567890";
            }
            int submittedAnswer = int.Parse(currentSubmission) * (isNegative ? -1 : 1);
            SetIndicator(currentProblem - 1, (submittedAnswer == correctAnswer));
            baldiAudMan.FlushQueue(true);
            if (submittedAnswer == correctAnswer)
            {
                cbm.OnYCTPProblemAnswered(true);
                if (!baldiGone)
                {
                    baldiAudMan.QueueRandomAudio(audPraises);
                }
                totalCorrect++;
            }
            else
            {
                cbm.OnYCTPProblemAnswered(false);
                if ((!wrongAnswerSubmitted) && !baldiGone)
                {
                    volumeAnimator.enabled = false; //bye bye
                    baldiAnimator.Play("angry", 1f);
                    extraDelay = 5f;
                    Singleton<MusicManager>.Instance.StopMidi();
                }
                wrongAnswerSubmitted = true;
                foreach (YCTPCode code in RemasteredInPlusPlugin.codes)
                {
                    if (currentSubmission == code.code)
                    {
                        code.action(this);
                        BeginSpoopModeAndAngerBaldi(true);
                        Close(1f);
                        return;
                    }
                }
                BeginSpoopModeAndAngerBaldi();
            }
            if (currentProblem >= 3)
            {
                if (wrongAnswerSubmitted)
                {
                    if (totalCorrect > 0)
                    {
                        problemText.text = Singleton<LocalizationManager>.Instance.GetLocalizedText(failKeys[UnityEngine.Random.Range(0,failKeys.Length)]);
                    }
                    else
                    {
                        problemText.text = Singleton<LocalizationManager>.Instance.GetLocalizedText(completeFailKey);
                    }
                }
                else
                {
                    if (!cbm.spoopMode)
                    {
                        problemText.text = Singleton<LocalizationManager>.Instance.GetLocalizedText(victoryKeys[UnityEngine.Random.Range(0, victoryKeys.Length)]);
                    }
                    else
                    {
                        problemText.text = Singleton<LocalizationManager>.Instance.GetLocalizedText(victoryKeys[UnityEngine.Random.Range(0, recoveryKeys.Length)]);
                    }
                }
                ClearSubmission();
                Close(1f);
                return;
            }
            NewProblem((currentProblem == 2) && shouldCorruptMath);
        }

        public void Close(float time)
        {
            StartCoroutine(Closer(time));
        }

        private IEnumerator Closer(float time)
        {
            waiting = true;
            while (baldiAudMan.AnyAudioIsPlaying)
            {
                yield return null;
            }
            while (extraDelay > 0f)
            {
                yield return null;
            }
            while (time > 0f)
            {
                time -= Time.unscaledDeltaTime;
                yield return null;
            }
            Time.timeScale = originalTimeScale;
            Singleton<MusicManager>.Instance.StopMidi();
            if (cbm != null && !cbm.spoopMode && !cbm.gameFinished)
            {
                Singleton<MusicManager>.Instance.PlayMidi("school", true);
                if (cbm.FoundNotebooks <= 1)
                {
                    cbm.SpawnQuarter();
                }
            }
            // a little hacky but it works
            if (cbm != null && (cbm.FoundNotebooks == 7))
            {
                Singleton<MusicManager>.Instance.PlayMidi("Level_1_End", true);
            }
            Singleton<InputManager>.Instance.ActivateActionSet("InGame");
            Singleton<CoreGameManager>.Instance.disablePause = false;
            Singleton<GlobalCam>.Instance.Transition(UiTransition.Dither, 0.01666667f);
            UnityEngine.Object.Destroy(base.gameObject);
            AudioListener.pause = false;
            yield break;
        }

        void Update()
        {
            if (extraDelay > 0f)
            {
                extraDelay -= Time.unscaledDeltaTime;
            }
            if (waiting) return;
            if (Input.anyKeyDown && Input.inputString.Length > 0 && char.IsNumber(Input.inputString, 0))
            {
                NumberEntered(int.Parse(Input.inputString[0].ToString()));
            }
            if (Input.GetKeyDown(KeyCode.Minus) || Input.GetKeyDown(KeyCode.KeypadMinus))
            {
                NumberEntered(-1);
            }
            else if (Input.GetKeyDown(KeyCode.Backspace))
            {
                if (currentSubmission.Length > 0)
                {
                    currentSubmission = currentSubmission.Substring(0, currentSubmission.Length - 1);
                }
                else if (isNegative)
                {
                    isNegative = false;
                }
                UpdateSubmission();
            }
            else if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                CursorController.Instance.Blink(15);
                SubmitAnswer();
            }
        }

        protected bool waiting = true;

        void Start()
        {
            Singleton<MusicManager>.Instance.StopMidi();
            if (!baldiGone)
            {
                Singleton<MusicManager>.Instance.PlayMidi(learnSong, true);
            }
            Singleton<MusicManager>.Instance.MidiPlayer.MPTK_ChannelEnableSet(3, false);
            Singleton<MusicManager>.Instance.MidiPlayer.MPTK_ChannelEnableSet(4, false);
            StartCoroutine(StartDelay());
        }

        private IEnumerator StartDelay()
        {
            yield return null;
            while (Singleton<GlobalCam>.Instance.TransitionActive)
            {
                yield return null;
            }
            if (!baldiGone && cbm.FoundNotebooks <= 1)
            {
                for (int i = 0; i < audIntro.Length; i++)
                {
                    baldiAudMan.QueueAudio(audIntro[i]);
                }
            }
            waiting = false;
            NewProblem(false);
        }
    }
}
