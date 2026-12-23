using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using OpenUtau.Classic;
using OpenUtau.Core.Ustx;
using OpenUtau.Core.Util;
using Serilog;

namespace OpenUtau.Core.Classic.Vocaloid {
    class VocaloidSinger : USinger {
        public VocaloidSinger(Voicebank voicebank) {
            // Load voicebank metadata
            var charFile = Path.Combine(voicebank.BasePath, "character.yaml");
            if (File.Exists(charFile)) {
                var content = File.ReadAllText(charFile);
                Name = ExtractString(content, "name");
                Author = ExtractString(content, "author");
            } else {
                Name = voicebank.Name;
                Author = "Vocaloid 4";
            }

            var otoFile = Path.Combine(voicebank.BasePath, "oto.ini");
            if (File.Exists(otoFile)) {
                // Parse oto entries if needed
            }

            Id = voicebank.Id;
            SingerType = USingerType.Vocaloid;
            BasePath = voicebank.BasePath;
            Voice = "Vocaloid 4";
            Location = voicebank.Location;
            Web = voicebank.Web;
            Version = voicebank.Version;
            OtherInfo = "Vocaloid 4 voicebank";
            Portrait = voicebank.Portrait;
            PortraitOpacity = voicebank.PortraitOpacity;
            PortraitHeight = voicebank.PortraitHeight;

            errors = new List<string>();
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

        public override IList<string> Errors => errors;

        public override void FreeMemory() {
            Log.Information($"Freeing memory for Vocaloid singer {Id}");
        }
    }
}
