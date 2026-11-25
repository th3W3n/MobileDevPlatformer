using Unity.Cinemachine;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    //Amplitude Gain at the start of the shake
    [SerializeField] private float defaultIntensity = 10f;
    [SerializeField] private float defaultDuration = 0.3f;

    private CinemachineBasicMultiChannelPerlin perlin;
    private float timer, duration, startIntensity;

    private void Awake()
    {
        perlin = GetComponent<CinemachineBasicMultiChannelPerlin>();
        perlin.AmplitudeGain = 0f; //no shake until something calls Shake()
    }

    public void Shake() => Shake(defaultIntensity, defaultDuration);

    public void Shake(float intensity, float time)
    {
        startIntensity = intensity;
        duration = time;
        timer = time;
        perlin.AmplitudeGain = intensity;
    }

    private void Update()
    {
        if (timer <= 0f) return;

        timer -= Time.deltaTime;
        //fade out smoothly instead of stopping abruptly
        perlin.AmplitudeGain = Mathf.Lerp(0f, startIntensity, timer / duration);

        if (timer <= 0f)
            perlin.AmplitudeGain = 0f;
    }
}