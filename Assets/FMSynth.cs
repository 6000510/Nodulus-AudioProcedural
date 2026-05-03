using UnityEngine;
using System.Collections;

[RequireComponent(typeof(AudioSource))]
public class FMSynth : MonoBehaviour
{
    [Header("Parámetros FM")]
    public float carrierFrequency = 440f;    // Frecuencia portadora (el tono principal)
    public float modulatorFrequency = 110f;  // Frecuencia moduladora (qué tan rápido vibra el tono)
    public float modulationIndex = 50f;      // Índice de modulación (qué tan fuerte es el efecto metálico)
    
    [Range(0f, 1f)] public float volume = 0.3f;

    private float carrierPhase = 0f;
    private float modulatorPhase = 0f;
    private float sampleRate;
    private bool isPlaying = false;

    void Awake()
    {
        sampleRate = AudioSettings.outputSampleRate;
    }

    void OnAudioFilterRead(float[] data, int channels)
    {
        if (!isPlaying) return;

        float modIncrement = modulatorFrequency * 2f * Mathf.PI / sampleRate;

        for (int i = 0; i < data.Length; i += channels)
        {
            // 1. Generamos la onda moduladora
            float modulatorValue = Mathf.Sin(modulatorPhase) * modulationIndex;
            modulatorPhase = (modulatorPhase + modIncrement) % (2f * Mathf.PI);

            // 2. Sumamos el valor modulador a la frecuencia portadora actual
            float currentCarrierFreq = carrierFrequency + modulatorValue;
            float carIncrement = currentCarrierFreq * 2f * Mathf.PI / sampleRate;

            // 3. Generamos la onda portadora final
            float value = Mathf.Sin(carrierPhase) * volume;
            carrierPhase = (carrierPhase + carIncrement) % (2f * Mathf.PI);

            for (int c = 0; c < channels; c++)
            {
                data[i + c] = value;
            }
        }
    }

    // Función para disparar el sonido FM con parámetros personalizados
    public void PlayFMSound(float cFreq, float mFreq, float mIndex, float duration)
    {
        carrierFrequency = cFreq;
        modulatorFrequency = mFreq;
        modulationIndex = mIndex;
        isPlaying = true;
        
        StopAllCoroutines();
        StartCoroutine(StopAfterTime(duration));
    }

    private IEnumerator StopAfterTime(float time)
    {
        yield return new WaitForSeconds(time);
        isPlaying = false;
    }
}