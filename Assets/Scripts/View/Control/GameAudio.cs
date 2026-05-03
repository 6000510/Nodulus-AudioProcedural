using UnityEngine;

namespace View.Control
{
    /// <summary>
    /// The main controller for the game's audio. Handles SFX along with looping music.
    /// </summary>
    public class GameAudio : MonoBehaviour
    {
        private const string MusicStatusKey = "music.status";
        private const string SfxStatusKey = "sfx.status";
        
        private const float MusicVolume = 0.2f;
        
        public AudioClip[] MusicClips;
        public AudioClip[] SfxClips;

        public BasicSynth miSintetizador;

        public FMSynth miSintetizadorFM;

        public WavetableSynth miSintetizadorWave;



        private AudioSource _musicSource;
        private int _musicVolumeTweenId;
        private bool _musicEnabled = true;
        public bool MusicEnabled
        {
            get { return _musicEnabled; }
            set {
                if (_musicEnabled != value) {
                    LeanTween.cancel(_musicVolumeTweenId);
                }
                
                _musicEnabled = value;
               // _musicSource.volume = value ? MusicVolume : 0f;
                PlayerPrefs.SetInt(MusicStatusKey, value ? 0 : 1);
            }
        }

        private bool _sfxEnabled = true;
        public bool SfxEnabled
        {
            get { return _sfxEnabled; }
            set {
                _sfxEnabled = value;
                PlayerPrefs.SetInt(SfxStatusKey, value ? 0 : 1);
            }
        }

        private void Start()
        {
            StartMusic();

            if (!PlayerPrefs.HasKey(MusicStatusKey)) {
                PlayerPrefs.SetInt(MusicStatusKey, 0);
            }
            if (!PlayerPrefs.HasKey(SfxStatusKey)) {
                PlayerPrefs.SetInt(SfxStatusKey, 0);
            }

            MusicEnabled = PlayerPrefs.GetInt(MusicStatusKey) == 0;
            SfxEnabled = PlayerPrefs.GetInt(SfxStatusKey) == 0;
        }

        /// <summary>
        /// Plays the given sound clip with the specified parameters.
        /// </summary>
        public void Play(GameClip clip, float delay = 0f, float volume = 1f, float startTime = 0f)
     {
         if (!enabled || !SfxEnabled || miSintetizador == null) {
             return;
         }

         // Dependiendo del evento que mande el juego, tocamos una nota distinta
         switch (clip)
         {
             case GameClip.MenuSelect:
                 // Sonido agudo y muy corto para los botones de la interfaz
                 miSintetizador.PlayNote(880f, 0.1f); 
                 break;

             case GameClip.NodeEnter:
                 // Sonido medio al seleccionar un nodo
                 miSintetizador.PlayNote(440f, 0.15f);
                 break;

             case GameClip.MovePushHigh:
             case GameClip.MovePullHigh:
             case GameClip.ArcMoveHigh:
                 // Sonido grave al moverse
                 miSintetizador.PlayNote(220f, 0.2f);
                 break;
            case GameClip.WinBoard:
                 // Si miSintetizadorFM existe, tocamos un sonido FM tipo campana o celebración
                 if (miSintetizadorFM != null) {
                     // Parámetros: Freq Portadora, Freq Moduladora, Índice de Modulación, Duración
                     miSintetizadorFM.PlayFMSound(523.25f, 261.63f, 200f, 1.5f); 
                 }
                 break;
            case GameClip.InvalidRotate:
                 // Un sonido grave y rasposo indicando error
                 if (miSintetizadorWave != null) {
                     miSintetizadorWave.PlayWavetableNote(150f, 0.2f);
                 }
                 break;

    
    
         }
     }
        public void Play(MusicClip clip, float fadeTime = 0f, float delay = 0f, float volume = 1f, float startTime = 0f)
        {
            if (!enabled || !MusicEnabled) {
                return;
            }
            
            //var audioClip = MusicClips[(uint) clip];
            
            //_musicSource = LeanAudio.play(audioClip, 0f, delay, true, startTime);

            //_musicVolumeTweenId = LeanTween.value(0f, volume, fadeTime)
                //.setDelay(delay)
                //.setEase(LeanTweenType.easeInOutSine)
                //.setOnUpdate(v => {
                    //_musicSource.volume = v;
                //})
                //.id;
        }

        private void StartMusic()
        {
            // TODO: make configurable
            //const float fadeTime = 3f;
            //const float startTime = 32f;
            //Play(MusicClip.Ambient02, fadeTime: fadeTime, volume: MusicVolume, startTime: startTime);
        }
    }

    /// <summary>
    /// A one-to-one map of all sound clips
    /// </summary>
    public enum GameClip
    {
        GameStart,
        WinBoard,
        NodeEnter,
        NodeLeave,
        MovePushHigh,
        MovePullHigh,
        MovePullMid,
        MovePushMid,
        MovePullLow,
        MovePushLow,
        ArcMoveHigh,
        NodeRotate90,
        InvalidRotate,
        MenuSelect,
        GameEnd,
        LevelEnable,
        ArcMoveMid,
        ArcMoveLow
    }

    /// <summary>
    /// A one-to-one map of all music clips
    /// </summary>
    public enum MusicClip
    {
        Ambient01,
        Ambient02
    }
}
