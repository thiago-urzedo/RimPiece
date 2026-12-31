using System.Collections.Generic;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace RimPiece.Core.Effects
{
    public class AudioGrain_LoudClip : AudioGrain
    {
        [NoTranslate] public string clipPath = "";
        public float gain = 1f;

        public override IEnumerable<ResolvedGrain> GetResolvedGrains()
        {
            var clip = ContentFinder<AudioClip>.Get(clipPath);
            if (clip != null) yield return new ResolvedGrain_Clip(Louder(clip));
        }

        private AudioClip Louder(AudioClip clip)
        {
            var samples = new float[clip.samples * clip.channels];
            if (!clip.GetData(samples, 0)) return clip;

            for (var i = 0; i < samples.Length; i++) samples[i] = Mathf.Clamp(samples[i] * gain, -1f, 1f);
            var louder = AudioClip.Create($"{clip.name}Loud", clip.samples, clip.channels, clip.frequency, false);
            louder.SetData(samples, 0);
            return louder;
        }
    }
}
