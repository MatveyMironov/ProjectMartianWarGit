using UnityEngine;

namespace SoundPlayerSystem
{
    //[CreateAssetMenu(fileName = "New Implementation Sound Source Provider", menuName = "Sound Player System/Sound Source Provider/Implementation")]
    public abstract class ASoundSourceProviderSO : ScriptableObject, ISoundSourceProvider
    {
        public abstract bool TryGetSoundSource(out SoundSourceMB soundSource);
    }
}