using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class RaceCarController : MonoBehaviour
{
    [Header("Wheel Colliders")]
    public WheelCollider frontLeftCollider;
    public WheelCollider frontRightCollider;
    public WheelCollider rearLeftCollider;
    public WheelCollider rearRightCollider;

    [Header("Wheel Meshes")]
    public Transform frontLeftMesh;
    public Transform frontRightMesh;
    public Transform rearLeftMesh;
    public Transform rearRightMesh;

    [Header("Car Settings")]
    public float maxMotorTorque = 1500f;
    public float maxSteerAngle = 32f;
    public float brakeForce = 3000f;
    public float downforceMultiplier = 70f;

    [Header("Center of Mass")]
    public Vector3 centerOfMassOffset = new Vector3(0, -0.35f, -0.25f);

    [Header("Anti-Roll Settings")]
    public float antiRollForce = 9000f;

    [Header("Wheel & Suspension Settings")]
    public float frontSpring = 60000f;
    public float frontDamper = 5000f;
    public float rearSpring = 55000f;
    public float rearDamper = 4500f;
    public float wheelStiffnessSideways = 1.6f;
    public float wheelStiffnessForward = 1.6f;

    private Rigidbody rb;
    private float motorInput;
    private float steerInput;
    private float brakeInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.mass = 1395f;
        rb.linearDamping = 0.02f;
        rb.angularDamping = 0.15f;
        rb.centerOfMass += centerOfMassOffset;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        SetupSuspension();
        SetupTires();
    }

    private void Update()
    {
        GetInputs();
        UpdateWheelVisuals(frontLeftCollider, frontLeftMesh);
        UpdateWheelVisuals(frontRightCollider, frontRightMesh);
        UpdateWheelVisuals(rearLeftCollider, rearLeftMesh);
        UpdateWheelVisuals(rearRightCollider, rearRightMesh);
    }

    private void FixedUpdate()
    {
        HandleMotor();
        HandleSteering();
        ApplyDownforce();
        ApplyAntiRoll(frontLeftCollider, frontRightCollider);
        ApplyAntiRoll(rearLeftCollider, rearRightCollider);
    }

    private void GetInputs()
    {
        motorInput = Input.GetAxis("Vertical");
        steerInput = Input.GetAxis("Horizontal");
        brakeInput = Input.GetKey(KeyCode.Space) ? 1f : 0f;
    }

    private void HandleMotor()
    {
        float targetTorque = motorInput * maxMotorTorque;
        float appliedBrake = brakeInput * brakeForce;

        // 🔧 Задний привод с плавным нарастанием момента
        rearLeftCollider.motorTorque = Mathf.Lerp(rearLeftCollider.motorTorque, targetTorque, 0.1f);
        rearRightCollider.motorTorque = Mathf.Lerp(rearRightCollider.motorTorque, targetTorque, 0.1f);

        // ⚙️ Тормоза — распределение: меньше на передние
        rearLeftCollider.brakeTorque = appliedBrake;
        rearRightCollider.brakeTorque = appliedBrake;
        frontLeftCollider.brakeTorque = appliedBrake * 0.5f;
        frontRightCollider.brakeTorque = appliedBrake * 0.5f;
    }

    private void HandleSteering()
    {
        float steerAngle = steerInput * maxSteerAngle;
        frontLeftCollider.steerAngle = steerAngle;
        frontRightCollider.steerAngle = steerAngle;
    }

    private void ApplyDownforce()
    {
        float speed = rb.linearVelocity.magnitude;
        rb.AddForce(-transform.up * speed * downforceMultiplier);
    }

    private void ApplyAntiRoll(WheelCollider wheelL, WheelCollider wheelR)
    {
        WheelHit hit;
        float travelL = 1.0f;
        float travelR = 1.0f;

        bool groundedL = wheelL.GetGroundHit(out hit);
        if (groundedL)
            travelL = (-wheelL.transform.InverseTransformPoint(hit.point).y - wheelL.radius) / wheelL.suspensionDistance;

        bool groundedR = wheelR.GetGroundHit(out hit);
        if (groundedR)
            travelR = (-wheelR.transform.InverseTransformPoint(hit.point).y - wheelR.radius) / wheelR.suspensionDistance;

        float antiRoll = (travelL - travelR) * antiRollForce;

        if (groundedL)
            rb.AddForceAtPosition(wheelL.transform.up * -antiRoll, wheelL.transform.position);
        if (groundedR)
            rb.AddForceAtPosition(wheelR.transform.up * antiRoll, wheelR.transform.position);
    }

    private void UpdateWheelVisuals(WheelCollider col, Transform mesh)
    {
        if (col == null || mesh == null) return;

        col.GetWorldPose(out Vector3 pos, out Quaternion rot);

        if (mesh.name.ToLower().Contains("right"))
            rot *= Quaternion.Euler(0, 180, 0);

        mesh.position = pos;
        mesh.rotation = rot;
    }

    private void SetupSuspension()
    {
        SetupAxle(frontLeftCollider, true);
        SetupAxle(frontRightCollider, true);
        SetupAxle(rearLeftCollider, false);
        SetupAxle(rearRightCollider, false);
    }

    private void SetupAxle(WheelCollider wc, bool front)
    {
        JointSpring spring = wc.suspensionSpring;

        if (front)
        {
            wc.suspensionDistance = 0.10f;
            spring.spring = frontSpring;
            spring.damper = frontDamper;
            spring.targetPosition = 0.25f;
        }
        else
        {
            wc.suspensionDistance = 0.12f;
            spring.spring = rearSpring;
            spring.damper = rearDamper;
            spring.targetPosition = 0.30f;
        }

        wc.suspensionSpring = spring;
    }

    private void SetupTires()
    {
        SetupTireFriction(frontLeftCollider);
        SetupTireFriction(frontRightCollider);
        SetupTireFriction(rearLeftCollider);
        SetupTireFriction(rearRightCollider);
    }

    private void SetupTireFriction(WheelCollider wc)
    {
        WheelFrictionCurve sideways = wc.sidewaysFriction;
        sideways.stiffness = wheelStiffnessSideways;
        sideways.extremumSlip = 0.18f;
        sideways.asymptoteSlip = 0.24f;
        wc.sidewaysFriction = sideways;

        WheelFrictionCurve forward = wc.forwardFriction;
        forward.stiffness = wheelStiffnessForward;
        forward.extremumSlip = 0.17f;
        forward.asymptoteSlip = 0.23f;
        wc.forwardFriction = forward;
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        if (rb != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(rb.worldCenterOfMass, 0.1f);
        }
    }
#endif
}
