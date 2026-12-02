using Godot;
using System;
using System.Collections.Generic;
using static Godot.DisplayServer;
using static Godot.Input;

[GlobalClass]
public partial class AudioManager : Node {

    /* Exports */
    [Export] public int MaxSimultaneousSFX = 64;
    [Export] public float MusicCrossfadeSeconds = 4.0f;

    [Export] public float SFXVolumeLinear {
        get { return _sfxVolumeLinear; }
        set {
            _sfxVolumeLinear = value;
            _SFXPlayer.VolumeLinear = _sfxVolumeLinear;
        }
    }
    private float _sfxVolumeLinear = 0.5f;

    [Export] public float MusicVolumeLinear {
        get { return _musicVolumeLinear; }
        set {
            _musicVolumeLinear = value;
            _MusicPlayer.VolumeLinear = _musicVolumeLinear;
        }
    }
    private float _musicVolumeLinear = 0.5f;
    
    /* Member instances */
    private AudioStreamPlayer _SFXPlayer = new AudioStreamPlayer();
    private AudioStreamPlayer _MusicPlayer = new AudioStreamPlayer();

    /* Resource handles */
    public AudioStreamPlaybackPolyphonic PlaybackChannelSFX;
    public AudioStreamPlaybackPolyphonic PlaybackChannelMusic;

    /* Other */
    private Queue<AudioStream> _MusicQueue = new Queue<AudioStream>();
    private Dictionary<string, AudioStream> _SFXCache = new Dictionary<string, AudioStream>();
    public override void _Ready() {

        // Set so we can have our audio playing for game over screens and settings menu.
       

        AddChild(_SFXPlayer);
        AddChild(_MusicPlayer);

        /* Use a polyphonic player to handle multiple sound effects 
        simultaneously */
        PlaybackChannelSFX = ConfigureSFXPlayer(_SFXPlayer, MaxSimultaneousSFX);

        /* Music will be configured to allow cross-fade into new tracks, so 
        two channels will  be required */
        PlaybackChannelMusic = ConfigureMusicPlayer(_MusicPlayer, MusicCrossfadeSeconds);
    }

    /// <summary>
    /// Play a sound effect through _SFXPlayer and update the SFX cache.
    /// </summary>
    /// <param name="sfxFilepath">The path to an AudioStream file, such as a 
    /// WAV or MP3</param>
    /// <returns>A `long` ID that can be used to interact with a polyphonic 
    /// channel while it's playing</returns>
    public long PlaySFX(string sfxFilepath) {
        AudioStream sfx = GD.Load<AudioStream>(sfxFilepath);

        return PlaySFX(sfx);
    }

    /// <summary>
    /// Play a sound effect through _SFXPlayer and update the SFX cache.
    /// </summary>
    /// <param name="sfx">An AudioStream resource, such as a WAV or MP3</param>
    /// <returns>A `long` ID that can be used to interact with a polyphonic 
    /// channel while it's playing</returns>
    public long PlaySFX(AudioStream sfx) {

        /* SFX will be played multiple times a second, so caching loaded files 
        will prevent excessive loads from the filesystem */
        if (!_SFXCache.Keys.Contains(sfx.ResourcePath)) {
            _SFXCache.Add(sfx.ResourcePath, sfx);
        }

        return PlaybackChannelSFX.PlayStream(_SFXCache[sfx.ResourcePath]);
    }

    public long PlaySong(string musicFilepath) {
        PlaybackChannelMusic = ConfigureMusicPlayer(_MusicPlayer, MusicCrossfadeSeconds);

        AudioStream music = GD.Load<AudioStream>(musicFilepath);

        return PlaybackChannelMusic.PlayStream(music);
    }

    public long PlaySong(AudioStream music) {

        // Configure audio loops on the stream
        if (music is AudioStreamMP3) {
            (music as AudioStreamMP3).Loop = true;
        }
        if (music is AudioStreamOggVorbis) {
            (music as AudioStreamOggVorbis).Loop = true;
        }
        if (music is AudioStreamWav) {
            (music as AudioStreamWav).LoopMode = AudioStreamWav.LoopModeEnum.Forward;
        }

        return PlaybackChannelMusic.PlayStream(music);
    }

    /// <summary>
    /// Initialize a stream for playing simultaneous audio samples. Must be 
    /// called inside _Ready() in order to produce a playback channel.
    /// </summary>
    /// <param name="sfxPlayer">An `AudioStreamPlayer` for SFX playback</param>
    /// <returns>An `AudioStreamPlaybackPolyphonic` that SFX can be dispatched 
    /// to.</returns>
    private AudioStreamPlaybackPolyphonic ConfigureSFXPlayer(AudioStreamPlayer sfxPlayer, int maxSimultaneousSFX) {

        AudioStreamPolyphonic streamSFX = new AudioStreamPolyphonic();
        sfxPlayer.Stream = streamSFX;
        streamSFX.Polyphony = maxSimultaneousSFX;

        /* The stream must be played at least once inside the scene tree before 
        it can produce a polyphonic playback channel */
        sfxPlayer.Play();
        return (AudioStreamPlaybackPolyphonic) _SFXPlayer.GetStreamPlayback();
    }

    /// <summary>
    /// Initialize a stream for playing soundtrack music. Polyphony is used to 
    /// implement crossfade.
    /// </summary>
    /// <param name="musicPlayer">An `AudioStreamPlayer` for music playback</param>
    /// <returns>An `AudioStreamPlaybackPolyphonic` that will queue songs</returns>
    private AudioStreamPlaybackPolyphonic ConfigureMusicPlayer(AudioStreamPlayer musicPlayer, float crossfadeSeconds) {

        AudioStreamPolyphonic streamBGM = new AudioStreamPolyphonic();
        musicPlayer.Stream = streamBGM;
        streamBGM.Polyphony = 1;

        /* The stream must be played at least once inside the scene tree before 
        it can produce a polyphonic playback channel */
        musicPlayer.Play();
        return (AudioStreamPlaybackPolyphonic) musicPlayer.GetStreamPlayback();
    }
}
