using UnityEngine;

namespace Assets.Scripts.Car
{

    public class WheelControl : MonoBehaviour
    {
        public Transform wheelGraphics;

        [HideInInspector] public WheelCollider wheelCollider;
        public bool Sterable;
        public bool Motorized;
        Vector3 position;
        Quaternion rotation;
        private void Awake()
        {
            wheelCollider = GetComponent<WheelCollider>();
        }
        private void Update()
        {
            wheelCollider.GetWorldPose(out position, out rotation);
            wheelGraphics.position = position;
            wheelGraphics.rotation = rotation;
        }

    }
    

}

