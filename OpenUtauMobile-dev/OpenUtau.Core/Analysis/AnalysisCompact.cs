using System;
using System.Collections.Concurrent;

namespace OpenUtau.Core.Analysis {
    public class Hnsep {
        public const string PackageId = "hnsep";
        public static Hnsep Instance { get; } = new Hnsep();
        public int SampleRate => 44100;

        public static double[] PeriodicHann(int length) {
            if (length <= 0) {
                return Array.Empty<double>();
            }
            var window = new double[length];
            for (int i = 0; i < length; i++) {
                window[i] = 0.5 * (1.0 - Math.Cos(2.0 * Math.PI * i / length));
            }
            return window;
        }

        public float[] Harmonic(float[] samples) {
            if (samples == null || samples.Length == 0) {
                return Array.Empty<float>();
            }
            var harmonic = new float[samples.Length];
            harmonic[0] = samples[0];
            for (int i = 1; i < samples.Length - 1; i++) {
                harmonic[i] = 0.25f * samples[i - 1] + 0.5f * samples[i] + 0.25f * samples[i + 1];
            }
            if (samples.Length > 1) {
                harmonic[^1] = samples[^1];
            }
            return harmonic;
        }
    }

    public static class HnsepCache {
        private static readonly ConcurrentDictionary<string, float[]> cache = new();

        public static float[] Harmonic(string inputFile, float[] samples, Func<float[], float[]> compute) {
            if (string.IsNullOrEmpty(inputFile)) {
                return compute(samples);
            }
            return cache.GetOrAdd(inputFile, _ => compute(samples));
        }

        public static void Clear() => cache.Clear();
    }

    public static class GlottalRd {
        public const double MaxFitHz = 4000.0;

        public static double Fit(double[] amplitudes, double f0) {
            if (amplitudes == null || amplitudes.Length < 2 || f0 <= 0) {
                return 1.0;
            }
            double ratio = amplitudes[0] > 1e-9 ? amplitudes[1] / amplitudes[0] : 1.0;
            return Math.Clamp(1.0 / Math.Max(ratio, 0.2), 0.3, 2.7);
        }

        public static double[] Smooth(double[] rd, bool[] voiced, int window) {
            if (rd == null || rd.Length == 0) {
                return Array.Empty<double>();
            }
            var result = new double[rd.Length];
            int half = Math.Max(1, window / 2);
            for (int i = 0; i < rd.Length; i++) {
                if (!voiced[i]) {
                    result[i] = 1.0;
                    continue;
                }
                double sum = 0;
                int count = 0;
                int start = Math.Max(0, i - half);
                int end = Math.Min(rd.Length - 1, i + half);
                for (int j = start; j <= end; j++) {
                    if (voiced[j]) {
                        sum += rd[j];
                        count++;
                    }
                }
                result[i] = count > 0 ? sum / count : rd[i];
            }
            return result;
        }

        public static double TenseRd(double rd, double tension) {
            double factor = Math.Pow(2.0, -tension / 100.0);
            return Math.Clamp(rd * factor, 0.3, 2.7);
        }

        public static double[] Gains(double rd1, double rd2, double f0, int maxHarmonic) {
            int count = Math.Max(1, maxHarmonic);
            var gains = new double[count];
            double tilt = (rd1 - rd2) * 0.15;
            for (int k = 0; k < count; k++) {
                double g = Math.Exp(tilt * Math.Log(k + 1.0));
                gains[k] = Math.Clamp(g, 0.25, 4.0);
            }
            return gains;
        }

        public static double GainAt(double[] gains, double f0, double freqHz) {
            if (gains == null || gains.Length == 0 || f0 <= 0) {
                return 1.0;
            }
            double idx = freqHz / f0 - 1.0;
            if (idx <= 0) {
                return gains[0];
            }
            int i = (int)Math.Floor(idx);
            if (i >= gains.Length - 1) {
                return gains[^1];
            }
            double frac = idx - i;
            return gains[i] * (1.0 - frac) + gains[i + 1] * frac;
        }
    }
}
