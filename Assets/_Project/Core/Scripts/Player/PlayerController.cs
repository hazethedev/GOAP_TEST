using System;
using hazethedev.Input;
using UnityEngine;

namespace hazethedev
{
    [RequireComponent(typeof(Rigidbody))]
    public class PlayerController : MonoBehaviour, IMovementInputReceiver
    {
        public float MovementSpeed;
        public float RotationSpeed;
        
        private Transform m_Transform;
        private Rigidbody m_Rigidbody;
        private Vector3 m_CurrentInput;

        public Vector3 CurrentInput => m_CurrentInput;

        private void Awake()
        {
            m_Transform = transform;
            m_Rigidbody = GetComponent<Rigidbody>();
        }

        public void SetInput(Vector3 input, InputEvent @event) => m_CurrentInput = input;

        private void FixedUpdate()
        {
            var heading = Mathf.Atan2(m_CurrentInput.x, m_CurrentInput.z) * Mathf.Rad2Deg;
            m_Rigidbody.linearVelocity = m_CurrentInput * MovementSpeed;

            // if (Mathf.Approximately(heading, 0)) return;
            // var rot = Quaternion.Euler(heading * Vector3.up);
            // m_Transform.rotation = Quaternion.Slerp(m_Transform.rotation, rot, RotationSpeed * Time.deltaTime);
        }
    }
}