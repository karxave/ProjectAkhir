using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float _walkSpeed;
    [SerializeField] private InputManager _input;

    private Rigidbody _rigidBody;

    private float _rotationSmoothTime = 0.1f;
    private float _rotationSmoothVelocity = 0.1f;
    
    [SerializeField] private Transform _cameraTransform;
    [SerializeField] private Animator _animator;

  
    private void Move(Vector2 axisDirection)
    {
        
        if (axisDirection.magnitude >= 0.1f)
        {
            float rotationAngle = Mathf.Atan2(axisDirection.x, axisDirection.y) * Mathf.Rad2Deg + _cameraTransform.eulerAngles.y;

            float smoothAngle = Mathf.SmoothDampAngle(transform.eulerAngles.y, rotationAngle, ref _rotationSmoothVelocity, _rotationSmoothTime);

            transform.rotation = Quaternion.Euler(0f, smoothAngle, 0f);

            Vector3 movementDirection = transform.rotation * Vector3.forward;

            _rigidBody.velocity = (movementDirection * Time.deltaTime * _walkSpeed);
        }

        _animator.SetFloat("Velocity", _rigidBody.velocity.magnitude);

    }

    private void Awake()
    {
        _rigidBody = GetComponent<Rigidbody>();
    }


    private void Start()
    {
        _input.OnMoveInput += Move;

    }

    private void OnDestroy()
    {
        _input.OnMoveInput -= Move;
    }

 
}
