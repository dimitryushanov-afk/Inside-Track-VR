using UnityEngine;

public class PedalsController : MonoBehaviour
{
    [Header("Оси ввода")]
    public string throttleAxis = "Throttle";  // газ
    public string brakeAxis = "Brake";     // тормоз
    public string clutchAxis = "Clutch";    // сцепление (если нужно)

    [Header("Педали (объекты в сцене)")]
    public Transform throttlePedal;
    public Transform brakePedal;
    public Transform clutchPedal;

    [Header("Углы нажатия (в градусах)")]
    public float throttleMaxAngle = 25f;
    public float brakeMaxAngle = 25f;
    public float clutchMaxAngle = 25f;

    [Header("Сглаживание")]
    public float pedalSmooth = 10f; // чем больше, тем быстрее доезжает

    // внутренние значения "степени нажатия"
    private float throttleAmount;
    private float brakeAmount;
    private float clutchAmount;

    void Update()
    {
        // 1. Считываем оси (0..1) и сглаживаем
        float targetThrottle = Mathf.Clamp01(Input.GetAxis(throttleAxis));
        float targetBrake = Mathf.Clamp01(Input.GetAxis(brakeAxis));
        float targetClutch = Mathf.Clamp01(Input.GetAxis(clutchAxis));

        throttleAmount = Mathf.Lerp(throttleAmount, targetThrottle, Time.deltaTime * pedalSmooth);
        brakeAmount = Mathf.Lerp(brakeAmount, targetBrake, Time.deltaTime * pedalSmooth);
        clutchAmount = Mathf.Lerp(clutchAmount, targetClutch, Time.deltaTime * pedalSmooth);

        // 2. Преобразуем в поворот педали (по локальной оси X, подбери свою)
        if (throttlePedal != null)
            SetPedalRotation(throttlePedal, throttleAmount, throttleMaxAngle);

        if (brakePedal != null)
            SetPedalRotation(brakePedal, brakeAmount, brakeMaxAngle);

        if (clutchPedal != null)
            SetPedalRotation(clutchPedal, clutchAmount, clutchMaxAngle);
    }

    private void SetPedalRotation(Transform pedal, float amount, float maxAngle)
    {
        // педаль поворачивается от 0 (отпущена) до maxAngle (нажата)
        Vector3 localEuler = pedal.localEulerAngles;
        localEuler.x = Mathf.Lerp(0f, maxAngle, amount);
        pedal.localEulerAngles = localEuler;
    }
}
