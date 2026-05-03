using System.Collections;
using UnityEngine;

// Esto asegura que Unity agregue automáticamente un AudioSource al objeto
[RequireComponent(typeof(AudioSource))]
public class BasicSynth : MonoBehaviour
{
    [Header("Parámetros del Sintetizador")]
    [Range(20f, 2000f)] public float frequency = 440f; // Frecuencia en Hz (440 es la nota La)
    [Range(0f, 1f)] public float volume = 0.1f;        // Volumen general

    private float phase = 0f;
    private float sampleRate;
    private bool isPlaying = true;

    void Awake()
    {
        // Obtenemos la frecuencia de muestreo del proyecto de Unity (usualmente 44100 o 48000)
        sampleRate = AudioSettings.outputSampleRate;
    }

    // Esta función es el "corazón" del audio procedural en Unity. 
    // Se ejecuta constantemente en el hilo de audio.
    void OnAudioFilterRead(float[] data, int channels)
    {
        if (!isPlaying) return;

        // Cuánto avanza la onda por cada "sample"
        float phaseIncrement = frequency * 2f * Mathf.PI / sampleRate;

        // Llenamos el buffer de audio de Unity
        for (int i = 0; i < data.Length; i += channels)
        {
            // Generamos la onda senoidal básica
            float value = Mathf.Sin(phase) * volume;
            
            phase += phaseIncrement;

            // Evitamos que el número de la fase se vuelva infinitamente grande
            if (phase > 2f * Mathf.PI)
            {
                phase -= 2f * Mathf.PI;
            }

            // Asignamos el sonido a todos los canales (izquierdo y derecho si es estéreo)
            for (int c = 0; c < channels; c++)
            {
                data[i + c] = value;
            }
        }
    }

    // Función para que otros scripts le digan al sintetizador "¡Suena!"
    public void PlayNote(float noteFrequency, float duration)
    {
        frequency = noteFrequency;
        isPlaying = true;
        
        // Iniciamos un temporizador para apagar la nota
        StopAllCoroutines();
        StartCoroutine(StopAfterTime(duration));
    }

    private IEnumerator StopAfterTime(float time)
    {
        yield return new WaitForSeconds(time);
        isPlaying = false;
    }
    // Función para apagar el sonido
    public void StopNote()
    {
        isPlaying = false;
    }
}