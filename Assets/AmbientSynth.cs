using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AmbientSynth : MonoBehaviour
{
    [Header("Síntesis Aditiva (Frecuencias)")]
    public float fundamentalFreq = 110f; // Un tono grave (La)
    public float partial1Freq = 220f;    // Octava
    public float partial2Freq = 330f;    // Quinta

    [Header("LFO (Oscilador de Baja Frecuencia)")]
    public float lfoRate = 0.5f;   // Qué tan rápido "respira" el sonido (Hz)
    public float lfoDepth = 0.5f;  // Qué tanto cambia el volumen

    [Range(0f, 1f)] public float masterVolume = 0.1f;

    private float phase = 0f;
    private float phaseP1 = 0f;
    private float phaseP2 = 0f;
    private float lfoPhase = 0f;
    private float sampleRate;

    void Awake()
    {
        sampleRate = AudioSettings.outputSampleRate;
    }

    void OnAudioFilterRead(float[] data, int channels)
    {
        float incrementFund = fundamentalFreq * 2f * Mathf.PI / sampleRate;
        float incrementP1 = partial1Freq * 2f * Mathf.PI / sampleRate;
        float incrementP2 = partial2Freq * 2f * Mathf.PI / sampleRate;
        float lfoIncrement = lfoRate * 2f * Mathf.PI / sampleRate;

        for (int i = 0; i < data.Length; i += channels)
        {
            // Generamos las tres ondas (SÍNTESIS ADITIVA)
            float wave1 = Mathf.Sin(phase);
            float wave2 = Mathf.Sin(phaseP1) * 0.5f; // Los armónicos suenan más pasito
            float wave3 = Mathf.Sin(phaseP2) * 0.25f;

            // Sumamos las ondas
            float mix = (wave1 + wave2 + wave3) / 3f;

            // Generamos el LFO para el volumen (respira entre 0 y 1)
            float lfoValue = (Mathf.Sin(lfoPhase) * 0.5f) + 0.5f; 
            float currentVolume = masterVolume * (1f - lfoDepth + (lfoValue * lfoDepth));

            // Aplicamos el volumen final
            float finalValue = mix * currentVolume;

            // Avanzamos todas las fases
            phase = (phase + incrementFund) % (2f * Mathf.PI);
            phaseP1 = (phaseP1 + incrementP1) % (2f * Mathf.PI);
            phaseP2 = (phaseP2 + incrementP2) % (2f * Mathf.PI);
            lfoPhase = (lfoPhase + lfoIncrement) % (2f * Mathf.PI);

            for (int c = 0; c < channels; c++)
            {
                data[i + c] = finalValue;
            }
        }
    }
}