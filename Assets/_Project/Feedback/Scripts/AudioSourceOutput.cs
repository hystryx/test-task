using UnityEngine;

namespace TreasureHunt.Feedback
{
    internal interface IAudioOutput
    {
        void Play(AudioSource source);
    }

    internal sealed class AudioSourceOutput : IAudioOutput
    {
        public void Play(AudioSource source) => source.Play();
    }
}
