using System.Collections.Generic;
using UnityEngine;

namespace PsychExperiment
{
    public class GoNoGoExperimentManager : ExperimentManager
    {
        [Header("Go/No-Go Config")]
        [Range(0f, 1f)]
        [SerializeField] private float goTrialRatio = 0.7f;

        protected override string GetCsvHeader() => GoNoGoTrialData.CsvHeader;

        protected override List<TrialData> GenerateTrialSequence(int blockIndex)
        {
            int totalTrials = trialsPerBlock;
            var trials = new List<TrialData>();

            for (int i = 0; i < totalTrials; i++)
            {
                bool isGo = i < Mathf.RoundToInt(totalTrials * goTrialRatio);
                trials.Add(new GoNoGoTrialData
                {
                    ParticipantId = participantId,
                    BlockIndex = blockIndex,
                    TrialIndex = i,
                    IsGoTrial = isGo,
                    ConditionLabel = isGo ? "Go" : "NoGo",
                });
            }

            // Fisher-Yates shuffle
            for (int i = trials.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (trials[i], trials[j]) = (trials[j], trials[i]);
            }
            return trials;
        }
    }
}
