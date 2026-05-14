using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PsychExperiment
{
    public class ResponseHandler : MonoBehaviour
    {
        public static ResponseHandler Instance { get; private set; }

        [Header("Input Actions")]
        [SerializeField] private InputActionReference primaryButton;   // A button / right trigger
        [SerializeField] private InputActionReference secondaryButton; // B button / left trigger

        public event Action<string> OnResponse;
        public bool ConfirmPressed { get; private set; }

        private bool _waitingForResponse;
        private TrialData _currentTrial;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void OnEnable()
        {
            if (primaryButton != null)
                primaryButton.action.performed += OnPrimaryPressed;
            if (secondaryButton != null)
                secondaryButton.action.performed += OnSecondaryPressed;
        }

        private void OnDisable()
        {
            if (primaryButton != null)
                primaryButton.action.performed -= OnPrimaryPressed;
            if (secondaryButton != null)
                secondaryButton.action.performed -= OnSecondaryPressed;
        }

        public void AwaitResponse(TrialData trial)
        {
            _currentTrial = trial;
            _waitingForResponse = true;
        }

        public void StopAwaitingResponse()
        {
            _waitingForResponse = false;
            _currentTrial = null;
        }

        public void ResetConfirm() => ConfirmPressed = false;

        private void OnPrimaryPressed(InputAction.CallbackContext ctx)
        {
            HandleInput("primary");
            ConfirmPressed = true;
        }

        private void OnSecondaryPressed(InputAction.CallbackContext ctx)
        {
            HandleInput("secondary");
        }

        private void HandleInput(string key)
        {
            if (_waitingForResponse && _currentTrial != null)
            {
                _currentTrial.RecordResponse(key, EvaluateCorrectness(key));
                _waitingForResponse = false;
                OnResponse?.Invoke(key);
            }
        }

        protected virtual bool EvaluateCorrectness(string key)
        {
            // Override in subclass to implement condition-specific correctness logic
            return true;
        }
    }
}
