using UnityEngine;
using UnityEngine.UI;

namespace PsychExperiment
{
    public class GoNoGoStimulusPresenter : StimulusPresenter
    {
        [Header("Go/No-Go Stimulus")]
        [SerializeField] private Image stimulusCircle;
        [SerializeField] private Color goColor = Color.green;
        [SerializeField] private Color noGoColor = Color.red;

        protected override void ConfigureStimulus(TrialData trial)
        {
            if (stimulusCircle == null) return;

            bool isGo = trial is GoNoGoTrialData gngo && gngo.IsGoTrial;
            stimulusCircle.color = isGo ? goColor : noGoColor;
        }
    }
}
