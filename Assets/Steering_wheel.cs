using UnityEngine;

public class SteeringWheelController : MonoBehaviour
{
    [SerializeField] private Transform steeringWheel;         // Модель руля
    [SerializeField] private float steeringWheelRotation = 540f; // Угол полного оборота руля (в градусах)

    [SerializeField] private WheelCollider colliderFL;        // Левое переднее колесо
    [SerializeField] private WheelCollider colliderFR;        // Правое переднее колесо

    [SerializeField] private float maxSteerAngle = 30f;       // Максимальный угол поворота колёс
    [SerializeField] private float smoothSpeed = 8f;          // Плавность вращения

    private Quaternion initialLocalRotation;

    private void Start()
    {
        // Сохраняем стартовую ориентацию руля
        initialLocalRotation = steeringWheel.localRotation;
    }

    private void Update()
    {
        UpdateSteeringWheel();
    }

    private void UpdateSteeringWheel()
    {
        if (!steeringWheel || !colliderFL || !colliderFR)
            return;

        // Средний угол поворота передних колёс
        float wheelAngle = (colliderFL.steerAngle + colliderFR.steerAngle) * 0.5f;

        // Конвертируем угол колёс в угол руля
        float targetRotation = (wheelAngle / maxSteerAngle) * (steeringWheelRotation * 0.5f);

        // РЕАЛИСТИЧНО: вращение руля по локальной оси Z
        Quaternion relativeRotation = Quaternion.Euler(0f, 0f, targetRotation);

        // Применяем на основе initial offset
        Quaternion targetRot = initialLocalRotation * relativeRotation;

        // Плавное вращение
        steeringWheel.localRotation = Quaternion.Slerp(
            steeringWheel.localRotation,
            targetRot,
            Time.deltaTime * smoothSpeed
        );
    }
}
