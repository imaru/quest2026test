using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PsychExperiment
{
    public class ExperimentManager : MonoBehaviour
    {
        public static ExperimentManager Instance { get; private set; }

        [Header("Experiment Config")]
        [SerializeField] protected string participantId = "P001";
        [SerializeField] protected int blockCount = 4;
        [SerializeField] protected int trialsPerBlock = 20;
        [SerializeField] private float interTrialInterval = 1.0f;
        [SerializeField] private float fixationDuration = 0.5f;

        public event Action<TrialData> OnTrialComplete;
        public event Action OnExperimentComplete;

        private List<TrialData> _trialLog = new();
        private int _currentBlock;
        private int _currentTrial;
        private bool _isRunning;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void StartExperiment()
        {
            _currentBlock = 0;
            _currentTrial = 0;
            _isRunning = true;
            DataRecorder.Instance.BeginSession(participantId, GetCsvHeader());
            StartCoroutine(RunExperiment());
        }

        private IEnumerator RunExperiment()
        {
            for (_currentBlock = 0; _currentBlock < blockCount; _currentBlock++)
            {
                yield return RunBlock(_currentBlock);
                if (_currentBlock < blockCount - 1)
                    yield return ShowBlockBreak();
            }

            _isRunning = false;
            DataRecorder.Instance.EndSession();
            OnExperimentComplete?.Invoke();
        }

        private IEnumerator RunBlock(int blockIndex)
        {
            var trials = GenerateTrialSequence(blockIndex);
            foreach (var trial in trials)
            {
                yield return RunTrial(trial);
                yield return new WaitForSeconds(interTrialInterval);
            }
        }

        private IEnumerator RunTrial(TrialData trial)
        {
            trial.TrialStartTime = Time.realtimeSinceStartup;

            yield return StimulusPresenter.Instance.ShowFixation(fixationDuration);
            yield return StimulusPresenter.Instance.PresentStimulus(trial);

            trial.RecordComplete(Time.realtimeSinceStartup);
            _trialLog.Add(trial);
            DataRecorder.Instance.WriteTrialData(trial);
            OnTrialComplete?.Invoke(trial);
        }

        protected virtual string GetCsvHeader() => TrialData.CsvHeader;

        protected virtual List<TrialData> GenerateTrialSequence(int blockIndex)
        {
            var trials = new List<TrialData>();
            for (int i = 0; i < trialsPerBlock; i++)
            {
                trials.Add(new TrialData
                {
                    ParticipantId = participantId,
                    BlockIndex = blockIndex,
                    TrialIndex = i,
                });
            }
            // Shuffle
            for (int i = trials.Count - 1; i > 0; i--)
            {
                int j = UnityEngine.Random.Range(0, i + 1);
                (trials[i], trials[j]) = (trials[j], trials[i]);
            }
            return trials;
        }

        private IEnumerator ShowBlockBreak()
        {
            StimulusPresenter.Instance.ShowBreakScreen(_currentBlock + 1, blockCount);
            yield return new WaitUntil(() => ResponseHandler.Instance.ConfirmPressed);
            ResponseHandler.Instance.ResetConfirm();
        }

        private IEnumerator ShowBlockBreak(int completed, int total)
        {
            yield return ShowBlockBreak();
        }
    }
}
