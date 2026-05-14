using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace PsychExperiment
{
    public class DataRecorder : MonoBehaviour
    {
        public static DataRecorder Instance { get; private set; }

        private StreamWriter _writer;
        private string _sessionId;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void BeginSession(string participantId, string csvHeader = null)
        {
            string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            _sessionId = $"{participantId}_{timestamp}";

            string dir = Path.Combine(Application.persistentDataPath, "ExperimentData");
            Directory.CreateDirectory(dir);

            string path = Path.Combine(dir, $"{_sessionId}.csv");
            _writer = new StreamWriter(path, false, Encoding.UTF8);
            _writer.WriteLine(csvHeader ?? TrialData.CsvHeader);
            _writer.AutoFlush = true;

            Debug.Log($"[DataRecorder] Session started: {path}");
        }

        public void WriteTrialData(TrialData trial)
        {
            _writer?.WriteLine(trial.ToCsv());
        }

        public void EndSession()
        {
            _writer?.Flush();
            _writer?.Close();
            _writer = null;
            Debug.Log($"[DataRecorder] Session {_sessionId} saved.");
        }

        private void OnApplicationQuit()
        {
            EndSession();
        }
    }
}
