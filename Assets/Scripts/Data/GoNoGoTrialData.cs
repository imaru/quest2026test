namespace PsychExperiment
{
    public class GoNoGoTrialData : TrialData
    {
        public bool IsGoTrial;

        public enum Outcome { Hit, Miss, FalseAlarm, CorrectRejection, Timeout }

        public Outcome GetOutcome()
        {
            if (IsGoTrial)
                return ResponseGiven ? Outcome.Hit : Outcome.Miss;
            else
                return ResponseGiven ? Outcome.FalseAlarm : Outcome.CorrectRejection;
        }

        public new string ToCsv()
        {
            return base.ToCsv() + "," + IsGoTrial + "," + GetOutcome();
        }

        public new static string CsvHeader =>
            TrialData.CsvHeader + ",is_go,outcome";
    }
}
