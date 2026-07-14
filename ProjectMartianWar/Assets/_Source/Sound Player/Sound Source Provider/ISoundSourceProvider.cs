namespace SoundPlayerSystem
{
    public interface ISoundSourceProvider
    {
        bool TryGetSoundSource(out SoundSourceMB soundSource);
    }
}