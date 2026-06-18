using UnityEngine.Serialization;

namespace _Root.Scripts.Sound
{
    using UnityEngine;
    using System;

    public enum SoundType
    {
        Steal,
        Store,
        CarEngine,
    }

    [Serializable]
    public struct SoundEntry
    {
        public SoundType soundType;
        public AudioClip clip;
    }

    public class SoundManager : MonoBehaviour
    {
        public static SoundManager Instance { get; private set; }

        public AudioSource bgSource;
        public AudioSource sfxSource;

        public AudioClip backgroundMusic;
        public SoundEntry[] soundEntries; 

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            if (backgroundMusic != null && bgSource != null)
            {
                bgSource.clip = backgroundMusic;
                bgSource.loop = true;
                bgSource.Play();
            }
        }

        public void PlaySound(SoundType type)
        {
            foreach (var entry in soundEntries)
            {
                if (entry.soundType == type)
                {
                    if (entry.clip != null)
                    {
                        sfxSource.PlayOneShot(entry.clip);
                    }
                }
            }
        }
    }
}