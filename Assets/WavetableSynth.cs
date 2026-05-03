using UnityEngine;
using System.Collections;

[RequireComponent(typeof(AudioSource))]
public class WavetableSynth : MonoBehaviour
{
    [Header("Parámetros Wavetable")]
    public float frequency = 110f;
    [Range(0f, 1f)] public float volume = 0.2f;

    // Esta es nuestra "Tabla de Ondas"
    private float[] wavetable;
    private int tableSize = 1024; // Tamaño de la tabla (resolución)
    private float currentIndex = 0f;
    private float sampleRate;
    private bool isPlaying = false;

    void Awake()
    {
        sampleRate = AudioSettings.outputSampleRate;
        GenerarTablaDeOndas();
    }

    // Aquí "dibujamos" nuestra onda y la guardamos en memoria
    void GenerarTablaDeOndas()
    {
        wavetable = new float[tableSize];
        for (int i = 0; i < tableSize; i++)
        {
            // Generamos una onda Diente de Sierra (Sawtooth) para un sonido más rudo/rasposo
            wavetable[i] = 2f * ((float)i / tableSize) - 1f;
        }
    }

    void OnAudioFilterRead(float[] data, int channels)
    {
        if (!isPlaying) return;

        // Calculamos cuántas "casillas" de la tabla debemos avanzar por cada frame de audio
        float indexIncrement = (frequency * tableSize) / sampleRate;

        for (int i = 0; i < data.Length; i += channels)
        {
            // Leemos el valor guardado en nuestra tabla
            int index = (int)currentIndex;
            float value = wavetable[index] * volume;

            // Avanzamos en la tabla
            currentIndex += indexIncrement;

            // Si llegamos al final de la tabla, damos la vuelta al inicio (loop)
            if (currentIndex >= tableSize)
            {
                currentIndex -= tableSize;
            }

            // Asignamos el sonido a los canales
            for (int c = 0; c < channels; c++)
            {
                data[i + c] = value;
            }
        }
    }

    // Función para disparar el sonido
    public void PlayWavetableNote(float noteFreq, float duration)
    {
        frequency = noteFreq;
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