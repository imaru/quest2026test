namespace PsychExperiment
{
    public class GoNoGoResponseHandler : ResponseHandler
    {
        private GoNoGoTrialData _currentGoNoGoTrial;

        public void AwaitGoNoGoResponse(GoNoGoTrialData trial)
        {
            _currentGoNoGoTrial = trial;
            AwaitResponse(trial);
        }

        protected override bool EvaluateCorrectness(string key)
        {
            // Go条件でボタンを押した = 正解 (Hit)
            // No-Go条件でボタンを押した = 不正解 (False Alarm)
            return _currentGoNoGoTrial != null && _currentGoNoGoTrial.IsGoTrial;
        }
    }
}
