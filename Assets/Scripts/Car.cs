
using Unity.VisualScripting;
using UnityEngine;

public class Car : MonoBehaviour
{
    public Rigidbody rigid;
    public bool IsGrounded;
    public ParticleSystem TrailParticalsRight;
    public ParticleSystem TrailParticalsLeft;

    public BoxCollider GroundCheck;

    public WheelCollider wheel1, wheel2, wheel3, wheel4, midwheel1, midwheel2;

    public float maxspeed = 20f;
    public float drivespeed = 500f;
    public float steerspeed = 30f;
    public float currentSpeed = 0;
    public bool maxSpeedReached = false;

   
    public float brakepower = 3000f;

    
    public Vector3 centerOfMass = new Vector3(0f, -1.5f, 0f);

    float horizontalInput;
    float verticalInput;
    bool braking;

    void Start()
    {
        rigid.centerOfMass = centerOfMass;
        IsGrounded = true;
    }

    void Update()
    {
        currentSpeed = rigid.linearVelocity.magnitude;
        if (currentSpeed < maxspeed) { maxSpeedReached = false; }
        else { maxSpeedReached = true; }

            horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical"); 
        braking = Input.GetKey(KeyCode.Space);
    }

    void FixedUpdate()
    {
        float motor = maxSpeedReached ? 0f : verticalInput * drivespeed;

        float currentBrake = braking ? brakepower : 0f;

        ApplyDrive(motor, currentBrake);
        ApplySteering();

        ApplyAntiRoll(wheel1, wheel2);
        ApplyAntiRoll(wheel3, wheel4);
    }

    void ApplyAntiRoll(WheelCollider leftWheel, WheelCollider rightWheel)
    {
        WheelHit hit;

        float travelLeft = 2f;
        float travelRight = 2f;

        
        bool groundedLeft = leftWheel.GetGroundHit(out hit);

        if (groundedLeft)
        {
            travelLeft = (-leftWheel.transform.InverseTransformPoint(hit.point).y - leftWheel.radius) / leftWheel.suspensionDistance;

        }

        bool groundedRight = rightWheel.GetGroundHit(out hit);

        if (groundedRight)
        {
            travelRight = (-rightWheel.transform.InverseTransformPoint(hit.point).y - rightWheel.radius) / rightWheel.suspensionDistance;

        }
        float antiRollForce = (travelLeft - travelRight) * 8000f;

        if (groundedLeft)  
        {
            rigid.AddForceAtPosition(leftWheel.transform.up * -antiRollForce, leftWheel.transform.position);
        }

        

        if (groundedRight)
        {
            rigid.AddForceAtPosition(rightWheel.transform.up * antiRollForce, rightWheel.transform.position);
        }
           
    }

    void ApplyDrive(float motor, float brake)
    {
        wheel1.motorTorque = motor;
        wheel2.motorTorque = motor;
        wheel3.motorTorque = motor;
        wheel4.motorTorque = motor;
        midwheel1.motorTorque = motor;
        midwheel2.motorTorque = motor;

        wheel1.brakeTorque = brake;
        wheel2.brakeTorque = brake;
        wheel3.brakeTorque = brake;
        wheel4.brakeTorque = brake;
        midwheel1.brakeTorque = brake;
        midwheel2.brakeTorque = brake;
    }

    void ApplySteering()
    {
        float speed = rigid.linearVelocity.magnitude;

        float steeringReduction = Mathf.Lerp(1f, 0.25f, Mathf.Clamp01(speed / 30f));

        float steer = horizontalInput * steerspeed * steeringReduction;

        wheel1.steerAngle = steer;
        wheel2.steerAngle = steer;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            IsGrounded = true;
            TrailParticalsRight.Play();
            TrailParticalsLeft.Play();
            
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            IsGrounded = false;
            TrailParticalsRight.Stop();
            TrailParticalsLeft.Stop();
        }
    }

    



}
