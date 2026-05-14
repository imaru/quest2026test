using System.Collections;
using TMPro;
using UnityEngine;

namespace PsychExperiment
{
    public class StimulusPresenter : MonoBehaviour
    {
        public static StimulusPresenter Instance { get; private set; }

        [Header("UI References")]
        [SerializeField] private GameObject fixationCross;
        [SerializeField] private TextMeshProUGUI instructionText;
        [SerializeField] private GameObject stimulusRoot;

        [Header("Timing")]
        [SerializeField] private float maxStimulusDuration = 3.0f;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            HideAll();
        }

        public IEnumerator ShowFixation(float duration)
        {
            HideAll();
            fixationCross.SetActive(true);
            yield return new WaitForSeconds(duration);
            fixationCross.SetActive(false);
        }

        public IEnumerator PresentStimulus(TrialData trial)
        {
            HideAll();
            ConfigureStimulus(trial);
            stimulusRoot.SetActive(true);
            trial.RecordStimulusOnset();

            ResponseHandler.Instance.AwaitResponse(trial);

            float elapsed = 0f;
            while (!trial.ResponseGiven && elapsed < maxStimulusDuration)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }

            ResponseHandler.Instance.StopAwaitingResponse();
            HideAll();
        }

        public void ShowBreakScreen(int completedBlock, int totalBlocks)
        {
            HideAll();
            instructionText.gameObject.SetActive(true);
            instructionText.text =
                $"Block {completedBlock} / {totalBlocks} complete.\n\nPress A to continue.";
        }

        protected virtual void ConfigureStimulus(TrialData trial)
        {
            // Override in subclass to configure condition-specific stimuli
        }

        private void HideAll()
        {
            if (fixationCross) fixationCross.SetActive(false);
            if (stimulusRoot) stimulusRoot.SetActive(false);
            if (instructionText) instructionText.gameObject.SetActive(false);
        }
    }
}
