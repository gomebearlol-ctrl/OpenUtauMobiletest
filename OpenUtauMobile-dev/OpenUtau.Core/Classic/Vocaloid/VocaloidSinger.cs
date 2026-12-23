using System;
using System.Collections.Generic;
using System.IO;
using OpenUtau.Classic;
using Serilog;

namespace OpenUtau.Core.Classic.Vocaloid {
    class VocaloidSinger : ClassicSinger {
        private readonly List<string> vocaloidErrors = new List<string>();

        public VocaloidSinger(Voicebank voicebank) : base(voicebank) {
            var charFile = Path.Combine(voicebank.BasePath, "character.yaml");
            if (File.Exists(charFile)) {
                var content = File.ReadAllText(charFile);
                var name = ExtractString(content, "name");
                var author = ExtractString(content, "author");
                if (!string.IsNullOrEmpty(name)) {
                    voicebank.Name = name;
                }
                if (!string.IsNullOrEmpty(author)) {
                    voicebank.Author = author;
                }
            } else if (string.IsNullOrEmpty(voicebank.Author)) {
                voicebank.Author = "Vocaloid 4";
            }
            if (string.IsNullOrEmpty(voicebank.Voice)) {
                voicebank.Voice = "Vocaloid 4";
            }
            if (string.IsNullOrEmpty(voicebank.OtherInfo)) {
                voicebank.OtherInfo = "Vocaloid 4 voicebank";
            }
        }

        private static string ExtractString(string content, string key) {
            var lines = content.Split('\n');
            foreach (var line in lines) {
                var trimmed = line.Trim();
                if (trimmed.StartsWith(key + ":")) {
                    var value = trimmed.Substring(key.Length + 1).Trim();
                    if (value.StartsWith("\"") && value.EndsWith("\"")) {
                        value = value.Substring(1, value.Length - 2);
                    }
                    return value;
                }
            }
            return null;
        }

        public override IList<string> Errors => vocaloidErrors.Count > 0 ? vocaloidErrors : base.Errors;

        public override void FreeMemory() {
            base.FreeMemory();
            Log.Information($"Freeing memory for Vocaloid singer {Id}");
        }
    }
}
