namespace SoundEffectSystem
{
    public interface ISoundPlayerPool
    {
        SoundEffectMB GetSoundPlayer();
        void ReleaseSoundPlayer(SoundEffectMB soundPlayer);
    }
}