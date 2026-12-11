using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ArcadeLX.Manager
{

    public class CalibrationManager : MonoBehaviour
    {

        [SerializeField] ClipData clipData;
        [SerializeField] Animator animator;
        [SerializeField] TMP_Text hintText;
        [SerializeField] private AudioSource audioSource;

        [Header("References")]
        [SerializeField] private CallibrationStatus calibrationStatus;
        [SerializeField] private GameExitManager gameExitManager;

        [Header("Debugging (Read Only)")]
        [SerializeField] private bool hasCalibrated = false;
        [SerializeField] private bool skipCalibration;

        [Header("Exit Setting")]
        [SerializeField] private int exitWaitTime = 20;
        [SerializeField] private TMP_Text countdownText;

        public static event Action OnCalibrationComplete;


        [ContextMenu("Start StartCalibration")]
        public void StartCalibration(int waitTime)
        {
            exitWaitTime = waitTime;
            gameObject.SetActive(true);
            Time.timeScale = 0;
            StopAllCoroutines();
            StartCoroutine(StartSequence());
            StartCoroutine(StartExitCountdown());
        }

        public void StopCalibration()
        {
            StopAllCoroutines();
            gameObject.SetActive(false);
        }


        IEnumerator StartSequence()
        {
            hintText.text = clipData.AnimationMessage;

            yield return new WaitForSecondsRealtime(1);

            if (skipCalibration)
            {
                TutorialComplete();
                yield break;
            }

            PlayAnimation();
            yield return new WaitUntil(() => hasCalibrated || Keyboard.current.spaceKey.wasReleasedThisFrame);
            TutorialComplete();

        }


        private IEnumerator StartExitCountdown()
        {
            int count = exitWaitTime;
            countdownText.text = count.ToString();

            yield return new WaitForSecondsRealtime(1);

            while (count > 0)
            {
                yield return new WaitForSecondsRealtime(1);

                count--;
                countdownText.text = count.ToString();

            }

            gameExitManager.TriggerExitSequence();

        }

        void PlayAnimation()
        {
            animator.Play(clipData.AnimationId);
            audioSource.PlayOneShot(clipData.AudioClip);
        }

        void TutorialComplete()
        {
            StopAllCoroutines();
            gameObject.SetActive(false);
            Time.timeScale = 1;
            OnCalibrationComplete?.Invoke();
        }

        /// <summary>
        /// Use this in udp method for raising event
        /// </summary>
        /// <param name="isCalibrated"></param>
        public void SetCalibrated(bool isCalibrated)
        {
            if (isCalibrated)
                calibrationStatus.gameObject.SetActive(false);

            hasCalibrated = isCalibrated;
        }

    }

}