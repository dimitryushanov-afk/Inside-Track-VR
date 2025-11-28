using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class EngineSound : MonoBehaviour
{
    [Header("Настройки тона")]
    public string throttleAxis = "Vertical";   // ось газа (Input Manager)
    public float minPitch = 0.8f;             // тон на холостых
    public float maxPitch = 2.0f;             // тон при полном газе

    private AudioSource engineSource;

    void Awake()
    {
        engineSource = GetComponent<AudioSource>();
        engineSource.loop = true;
        if (!engineSource.isPlaying)
            engineSource.Play();
    }

    void Update()
    {
        // значение газа от 0 до 1
        float throttle = Input.GetAxis(throttleAxis);   // для G29 ось укажи свою
        throttle = Mathf.Clamp01(throttle);

        // интерполяция тона
        float targetPitch = Mathf.Lerp(minPitch, maxPitch, throttle);
        engineSource.pitch = targetPitch;
    }
}
