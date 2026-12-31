using System;
using System.Collections.Generic;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace RimPiece.Core.Effects
{
    public class AudioGrain_ShortClips : AudioGrain
    {
        private const float Loudness = 0.35f;
        private const float StartLoudness = 0.3f;
        private const float SliceSeconds = 0.04f;

        [NoTranslate] public string clipFolderPath = "";
        public float seconds = 2f;
        public float fadeSeconds = 1.2f;
        public float cutBelowHertz;
        public float speed = 1f;

        public override IEnumerable<ResolvedGrain> GetResolvedGrains()
        {
            foreach (var clip in ContentFinder<AudioClip>.GetAllInFolder(clipFolderPath))
            {
                yield return new ResolvedGrain_Clip(Shorten(clip));
            }
        }

        private AudioClip Shorten(AudioClip clip)
        {
            var source = new float[Mathf.Min(clip.samples, Mathf.RoundToInt((seconds * speed + 0.5f) * clip.frequency)) * clip.channels];
            if (!clip.GetData(source, 0)) return clip;

            CutLowNotes(source, clip.channels, clip.frequency);
            CutLowNotes(source, clip.channels, clip.frequency);
            var start = StrikeStart(source, clip.channels);
            var available = Mathf.FloorToInt((source.Length / clip.channels - start) / speed);
            var length = Mathf.Min(available, Mathf.RoundToInt(seconds * clip.frequency));
            var samples = SpeedUp(source, start, length, clip.channels, clip.frequency);

            var gain = Loudness / Mathf.Max(LoudestPart(samples, clip.frequency * clip.channels / 10), 0.01f);
            var fade = fadeSeconds * clip.frequency;
            for (var i = 0; i < samples.Length; i++)
            {
                var left = Mathf.Clamp01((length - i / clip.channels) / fade);
                samples[i] = Mathf.Clamp(samples[i] * gain * left * left, -1f, 1f);
            }

            var shortClip = AudioClip.Create($"RimPieceShort{clip.name}", length, clip.channels, clip.frequency, false);
            shortClip.SetData(samples, 0);
            return shortClip;
        }

        private float[] SpeedUp(float[] source, int start, int length, int channels, int frequency)
        {
            var samples = new float[length * channels];
            if (speed <= 1f)
            {
                Array.Copy(source, start * channels, samples, 0, samples.Length);
                return samples;
            }

            // Overlapping slices taken further apart than they are placed, so the sound gets shorter but keeps its pitch
            var half = Mathf.RoundToInt(SliceSeconds * frequency / 2f);
            var weights = new float[length];
            for (var place = 0; place < length; place += half)
            {
                var from = start + Mathf.RoundToInt(place * speed);
                for (var i = 0; i < half * 2 && place + i < length && (from + i + 1) * channels <= source.Length; i++)
                {
                    var weight = Mathf.Sin((i + 0.5f) / (half * 2) * Mathf.PI);
                    weights[place + i] += weight * weight;
                    for (var c = 0; c < channels; c++) samples[(place + i) * channels + c] += source[(from + i) * channels + c] * weight;
                }
            }

            for (var i = 0; i < samples.Length; i++) samples[i] /= Mathf.Sqrt(Mathf.Max(weights[i / channels], 0.000001f));
            return samples;
        }

        private void CutLowNotes(float[] samples, int channels, int frequency)
        {
            if (cutBelowHertz <= 0f) return;

            var keep = 1f / (1f + 2f * Mathf.PI * cutBelowHertz / frequency);
            for (var channel = 0; channel < channels; channel++)
            {
                float before = 0f, result = 0f;
                for (var i = channel; i < samples.Length; i += channels)
                {
                    result = keep * (result + samples[i] - before);
                    before = samples[i];
                    samples[i] = result;
                }
            }
        }

        private static int StrikeStart(float[] samples, int channels)
        {
            var loudest = 0f;
            foreach (var sample in samples) loudest = Mathf.Max(loudest, Mathf.Abs(sample));

            var first = Array.FindIndex(samples, sample => Mathf.Abs(sample) >= loudest * StartLoudness);
            return Mathf.Max(first, 0) / channels;
        }

        private static float LoudestPart(float[] samples, int window)
        {
            var loudest = 0f;
            for (var start = 0; start + window <= samples.Length; start += window)
            {
                var sum = 0f;
                for (var i = start; i < start + window; i++) sum += samples[i] * samples[i];
                loudest = Mathf.Max(loudest, Mathf.Sqrt(sum / window));
            }

            return loudest;
        }
    }
}
