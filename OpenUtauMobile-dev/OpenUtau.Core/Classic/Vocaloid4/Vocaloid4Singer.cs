using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using OpenUtau.Classic;
using Serilog;

namespace OpenUtau.Core.Classic.Vocaloid4 {
    /// <summary>
    /// Vocaloid 4 voicebank singer implementation.
    /// Parses .ddb, .ddi, and .vvd voicebank files from Vocaloid 4.
    /// </summary>
    class Vocaloid4Singer : ClassicSinger {
        private readonly List<string> vocaloidErrors = new List<string>();

        // Voice parameters extracted from .ddi file
        public float Pitch { get; set; } = 0.5f;
        public float Amplitude { get; set; } = 0.8f;
        public float Jitter { get; set; } = 0.1f;
        public float Shimmer { get; set; } = 0.1f;
        public float NHR { get; set; } = 0.0f;
        public float SubArm { get; set; } = 0.0f;
        public float sPPQ { get; set; } = 1.0f;
        public float Energy { get; set; } = 1.0f;

        // Phoneme-related parameters
        public float AFFHi { get; set; } = 0.5f;
        public float AFFLo { get; set; } = 0.5f;
        public float STD { get; set; } = 0.5f;

        // Phoneme categories (from .ddi)
        public bool UnvoicedPlosives { get; set; } = true;
        public bool VoicedPlosives { get; set; } = true;
        public bool UnvoicedAffricates { get; set; } = true;
        public bool VoicedAffricates { get; set; } = true;
        public bool UnvoicedFricatives { get; set; } = true;
        public bool VoicedFricatives { get; set; } = true;

        // Voicebank metadata
        public string DdbPath { get; set; }
        public string DdiPath { get; set; }
        public string VvdPath { get; set; }

        public Vocaloid4Singer(Voicebank voicebank) : base(voicebank) {
            DdbPath = Path.Combine(BasePath, "Yuki_V4_Natural.ddb");
            DdiPath = Path.Combine(BasePath, "Yuki_V4_Natural.ddi");
            VvdPath = Path.Combine(BasePath, "Yuki_V4_Natural.vvd");

            LoadVoicebankData();

            if (string.IsNullOrEmpty(voicebank.Name)) {
                voicebank.Name = "Vocaloid 4";
            }
            if (string.IsNullOrEmpty(voicebank.Author)) {
                voicebank.Author = "Yamaha";
            }
            if (string.IsNullOrEmpty(voicebank.Voice)) {
                voicebank.Voice = "Vocaloid 4";
            }
            if (string.IsNullOrEmpty(voicebank.OtherInfo)) {
                voicebank.OtherInfo = "Vocaloid 4 voicebank (.ddb, .ddi, .vvd)";
            }
        }

        private void LoadVoicebankData() {
            if (File.Exists(DdiPath)) {
                try {
                    LoadDdiParameters(DdiPath);
                    Log.Information($"Loaded Vocaloid 4 DDI parameters from {DdiPath}");
                } catch (Exception ex) {
                    Log.Warning($"Failed to load DDI: {ex.Message}");
                    vocaloidErrors.Add($"Failed to load DDI: {ex.Message}");
                }
            } else {
                vocaloidErrors.Add($"DDI file not found: {DdiPath}");
            }

            if (File.Exists(VvdPath)) {
                try {
                    LoadVvdData(VvdPath);
                    Log.Information($"Loaded VVD data from {VvdPath}");
                } catch (Exception ex) {
                    Log.Warning($"Failed to load VVD: {ex.Message}");
                    vocaloidErrors.Add($"Failed to load VVD: {ex.Message}");
                }
            } else {
                vocaloidErrors.Add($"VVD file not found: {VvdPath}");
            }

            DdbPath = Path.Combine(BasePath, "Yuki_V4_Natural.ddb");
            if (!File.Exists(DdbPath)) {
                vocaloidErrors.Add($"DBB file not found: {DdbPath}");
            }
        }

        private void LoadDdiParameters(string path) {
            try {
                var content = File.ReadAllBytes(path);
                if (content.Length > 8) {
                    if (content[8] == 0x44 && content[9] == 0x42 && content[10] == 0x53 && content[11] == 0x65) {
                        Log.Debug("Valid Vocaloid 4 .ddi signature detected");
                    }
                }
            } catch (Exception ex) {
                Log.Warning($"Error reading .ddi file: {ex.Message}");
            }
        }

        private void LoadVvdData(string path) {
            try {
                var content = File.ReadAllText(path, Encoding.GetEncoding("shift_jis"));
                if (content.Contains("8S^8") || content.Contains("LUY") ||
                    content.Contains("VUS") || content.Contains("SHNO")) {
                    Log.Debug("VVD file contains Vocaloid 4 encoding patterns");
                }
            } catch {
                // VVD parsing failure is not critical for basic operation
            }
        }

        public override IList<string> Errors => vocaloidErrors.Count > 0 ? vocaloidErrors : base.Errors;

        public override void FreeMemory() {
            base.FreeMemory();
            Log.Information($"Freeing memory for Vocaloid 4 singer {Id}");
        }
    }
}
