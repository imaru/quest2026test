using UnityEngine;

namespace PsychExperiment
{
    [System.Serializable]
    public class TrialData
    {
        public string ParticipantId;
        public int BlockIndex;
        public int TrialIndex;
        public string ConditionLabel;
        public object StimulusParams;

        // Timing (seconds, using Time.realtimeSinceStartup for precision)
        public float TrialStartTime;
        public float StimulusOnsetTime;
        public float ResponseTime;
        public float TrialEndTime;

        public float ReactionTimeMs =>
            ResponseTime > 0f
                ? (ResponseTime - StimulusOnsetTime) * 1000f
                : -1f;

        public bool ResponseGiven => ResponseTime > 0f;
        public bool IsCorrect;
        public string ResponseKey;

        public void RecordStimulusOnset()
        {
            StimulusOnsetTime = Time.realtimeSinceStartup;
        }

        public void RecordResponse(string key, bool correct)
        {
            if (ResponseTime > 0f) return; // only first response
            ResponseTime = Time.realtimeSinceStartup;
            ResponseKey = key;
            IsCorrect = correct;
        }

        public void RecordComplete(float endTime)
        {
            TrialEndTime = endTime;
        }

        public string ToCsv()
        {
            return string.Join(",",
                ParticipantId,
                BlockIndex,
                TrialIndex,
                ConditionLabel ?? "",
                StimulusOnsetTime.ToString("F6"),
                ResponseTime.ToString("F6"),
                ReactionTimeMs.ToString("F2"),
                IsCorrect ? "1" : "0",
                ResponseKey ?? "");
        }

        public static string CsvHeader =>
            "participant_id,block,trial,condition,stimulus_onset,response_time,rt_ms,correct,response_key";
    }
}
