using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.Scripts.Car
{
    public class CarControl : MonoBehaviour
    {
        [Header("Car Settings")]
        [SerializeField]  float motorTorque = 2000f;
        [SerializeField]  float brakeTorque = 3000f;
        [SerializeField]  float maxSpeed = 20f;
        [SerializeField]  float steeringRange = 30f;
        [SerializeField]  float steeringRangeArMaxSpeed = 10f;
        [SerializeField]  float centreOfGravityOffset = -1f;
        [SerializeField]  float currentSteeringRange = 0f;
        [SerializeField]  float decelerationSpeed = 10f;
        private bool isDecelerating = true;
        [Header("Wheel Colliders")]
        [SerializeField]  WheelControl[] wheels;
        Rigidbody rb;
        InputSystem_Actions inputActions;
        Vector2 inputVector;
        private void Awake()
        {
            inputActions = new InputSystem_Actions();

            inputActions.Player.Move.performed += Move;
            inputActions.Player.Move.canceled += Move;
        }
        private void Update()
        {

        }
        private void Move(InputAction.CallbackContext obj)
        {
            inputVector = obj.ReadValue<Vector2>();
        }
       
        private void OnEnable()
        {
            inputActions.Enable();
        }
        private void OnDisable()
        {
            inputActions.Disable();
        }
        private void Start()
        {
            rb = GetComponent<Rigidbody>();

            rb.centerOfMass += new Vector3(0, centreOfGravityOffset, 0);
        }
        private void FixedUpdate()
        {
            float verticalInput = inputVector.y;
            float horizontalInput = inputVector.x;
            float fowardSpeed = Vector3.Dot(transform.forward, rb.linearVelocity);
            float speedFactor = Mathf.InverseLerp(0,maxSpeed, Mathf.Abs(fowardSpeed));
            float currentMotorTorque = Mathf.Lerp(motorTorque, 0 ,speedFactor);
            bool isAccelereting = Mathf.Sign(verticalInput) == Mathf.Sign(fowardSpeed);
            foreach (var wheel in wheels)
            {
                if (wheel.Sterable)
                {
                    wheel.wheelCollider.steerAngle = horizontalInput *currentSteeringRange;
                }
                if(isAccelereting)
                {
                    if (wheel.Motorized)
                    {
                        wheel.wheelCollider.motorTorque = verticalInput * currentMotorTorque;
                    }
                    wheel.wheelCollider.brakeTorque = 0;

                }else
                {
                    wheel.wheelCollider.motorTorque = 0;
                    wheel.wheelCollider.brakeTorque = Mathf.Abs(verticalInput) * brakeTorque;
                }
            }
        }

    }
}