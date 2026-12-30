using UnityEngine;

namespace MissingBlock
{
    /// Settings that can be changed in the Luna Playground without rebuilding:
    /// game time, background music and volumes.
    public class LunaController : MonoBehaviour
    {
        [Header("Game")]
        [LunaPlaygroundField("Time limit (seconds)", 0, "Game Settings")]
        [LunaPlaygroundFieldStep(1f)]
        public float timeLimit = 20f;

        [Header("Audio")]
        [LunaPlaygroundAsset("Background music", 1, "Audio")]
        public AudioClip bgm;

        [LunaPlaygroundField("Music enabled", 2, "Audio")]
        public bool musicEnabled = true;

        [LunaPlaygroundField("Music volume (0-1)", 3, "Audio")]
        [LunaPlaygroundFieldStep(0.05f)]
        [Range(0f, 1f)] public float musicVolume = 0.5f;

        [LunaPlaygroundField("SFX volume (0-1)", 4, "Audio")]
        [LunaPlaygroundFieldStep(0.05f)]
        [Range(0f, 1f)] public float sfxVolume = 1f;
    }
}
