using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

[RequireComponent(typeof(Rigidbody))]
public class Player : MonoBehaviour
{   // field berikut akan dipakai di script Enemy : StartRetreating dan StopRetreating
    public Action OnPowerUpStart;
    public Action OnPowerUpStop;


    [SerializeField] private Camera _camera;
    [SerializeField] private float _powerUpDuration;
    [SerializeField] private int _healthIntValue;
    [SerializeField] private TMP_Text _healthText;
    [SerializeField] private Transform _respawnPoint;
    [SerializeField] private AudioSource _audioSourceEnemy;
    [SerializeField] private AudioClip _audioSourceEnemyClip;
    [SerializeField] private AudioSource _audioSourcePlayer;

    [Header("Movement Settings")]
    [SerializeField] private float _maxMoveSpeed = 5f;
    [SerializeField] private float _acceleration = 10f;
    [SerializeField] private float _deceleration = 15f;
    [SerializeField] private float _rotationSpeed = 10f;
    [SerializeField] private float _moveThreshold = 0.1f;

    [Header("Camera Settings")]
    [SerializeField] private Vector3 _cameraOffset = new Vector3(0, 5, -7);

    private Rigidbody _rigidBody;
    private Vector3 _lastMoveDirection = Vector3.forward;
    private float _currentSpeed = 0f;
    private float _currentRotationY;

    // Persistent smooth velocities
    private Vector3 _cameraVelocity;
    private float _cameraRotationVelocity;



    private bool _isPowerUpActive = false;

    private Coroutine _powerUpCoroutine;

    private Vector3 _currentVelocity;

    private bool _isHittedByEnemy = false;

    
    //[Header("Timing")]
    //[SerializeField] private float _pauseDuration = 3f; // how long to pause before loading

    // [Header("UI")]
    // [SerializeField] private GameObject _pauseScreen; // assign your pause panel in inspector

    private void Awake()
    {

        _rigidBody = GetComponent<Rigidbody>();
        _rigidBody.freezeRotation = true; // Prevent rigidbody from tipping over
        _currentRotationY = transform.eulerAngles.y;

        UpdateUI_HealthText();

        _rigidBody = GetComponent<Rigidbody>();
        if (_camera == null)
        {
            _camera = Camera.main;
        }

        HideAndLockCursor();
    }

    public void PickPowerUp()
    {   // ini nanti dipake oleh PickableManager
        Debug.Log("Pick Power Up");

        // cek dulu sudah ada Coroutine yg running  atau belum
        // jika ternyata sudah ada, stop dulu Coroutine yg ada
        // supaya tidak dobel Coroutine
        if (_powerUpCoroutine != null)
        {
            StopCoroutine(_powerUpCoroutine);
        }

        _powerUpCoroutine = StartCoroutine(StartPowerUp());
    }

    //    private void Update()
    //    {
    // --- INPUT ---
    //      float horizontal = Input.GetAxisRaw("Horizontal");
    //      float vertical = Input.GetAxisRaw("Vertical");

    // --- CAMERA-RELATIVE DIRECTIONS ---
    //      Vector3 forward = _camera.transform.forward;
    //      Vector3 right = _camera.transform.right;
    //      forward.y = 0;
    //      right.y = 0;
    //      forward.Normalize();
    //      right.Normalize();

    // --- TARGET MOVEMENT DIRECTION ---
    //      Vector3 targetDirection = (horizontal * right + vertical * forward).normalized;
    //      Vector3 targetVelocity = targetDirection * _speed;

    // --- PRESERVE Y VELOCITY ---
    //      targetVelocity.y = _rigidBody.velocity.y;

    // --- SMOOTH ACCEL/DECEL ---
    //      float lerpSpeed = (targetDirection.magnitude > 0.1f) ? _acceleration : _deceleration;
    //      _currentVelocity = Vector3.Lerp(_rigidBody.velocity, targetVelocity, lerpSpeed * Time.fixedDeltaTime);

    // --- APPLY VELOCITY ---
    //      _rigidBody.velocity = _currentVelocity;
    //    }





    private void FixedUpdate()
    {
        // --- INPUT ---
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        // --- INPUT DIRECTION (player-relative) ---
        Vector3 inputDirection = new Vector3(horizontal, 0, vertical).normalized;

        // --- SPEED RAMPING ---        // --- SPEED RAMPING ---
        if (inputDirection.magnitude > _moveThreshold)
        {
            _currentSpeed = Mathf.MoveTowards(_currentSpeed, _maxMoveSpeed, _acceleration * Time.fixedDeltaTime);
            _lastMoveDirection = inputDirection;
        }
        else
        {
            _currentSpeed = Mathf.MoveTowards(_currentSpeed, 0f, _deceleration * Time.fixedDeltaTime);
        }

        // --- APPLY MOVEMENT ---
        Vector3 targetVelocity = transform.TransformDirection(_lastMoveDirection) * _currentSpeed;
        Vector3 currentVelocity = new Vector3(_rigidBody.velocity.x, 0, _rigidBody.velocity.z);
        Vector3 velocityChange = targetVelocity - currentVelocity;
        _rigidBody.AddForce(velocityChange, ForceMode.VelocityChange);

        // --- PLAYER ROTATION WITH ATAN2 ---
        if (_lastMoveDirection.sqrMagnitude > _moveThreshold * _moveThreshold && _currentSpeed > 0.05f)
        {
            float targetAngle = Mathf.Atan2(_lastMoveDirection.x, _lastMoveDirection.z) * Mathf.Rad2Deg;
            _currentRotationY = Mathf.LerpAngle(_currentRotationY, targetAngle, _rotationSpeed * Time.fixedDeltaTime);
            transform.rotation = Quaternion.Euler(0f, _currentRotationY, 0f);
        }

        // --- CAMERA LOCKED BEHIND PLAYER (POSITION + ROTATION SYNC) ---
        if (_camera != null)
        {
            // Adaptive smooth time based on rotation speed
            float smoothTime = Mathf.Clamp(1f / _rotationSpeed, 0.05f, 0.3f);

            // --- Smooth Rotation with Auto-Recenter ---
            float currentCamY = _camera.transform.eulerAngles.y;
            float angleDiff = Mathf.DeltaAngle(currentCamY, _currentRotationY);

            // Default to normal smoothing
            float recenterSmoothTime = smoothTime;

            // If camera lags too far (> 60°), force a fast recenter
            if (Mathf.Abs(angleDiff) > 60f)
            {
                recenterSmoothTime = 0.05f; // snap quickly behind
            }

            float camY = Mathf.SmoothDampAngle(
                currentCamY,
                _currentRotationY,
                ref _cameraRotationVelocity,
                recenterSmoothTime
            );

            Quaternion smoothedCamRotation = Quaternion.Euler(0f, camY, 0f);
            _camera.transform.rotation = smoothedCamRotation;

            // --- Smooth Position ---
            Vector3 rotatedOffset = smoothedCamRotation * _cameraOffset;
            Vector3 targetPosition = transform.position + rotatedOffset;

            _camera.transform.position = Vector3.SmoothDamp(
                _camera.transform.position,
                targetPosition,
                ref _cameraVelocity,
                smoothTime
            );
        }





    }



    private void HideAndLockCursor()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    private IEnumerator StartPowerUp()
    {
        //set TRUE dulu bool _isPowerUpActive
        _isPowerUpActive = true;

        //Debug.Log("Start PowerUp");
        if (OnPowerUpStart != null)
        {
            OnPowerUpStart();
        }

        // tunggu selama : _powerUpDuration detik
        yield return new WaitForSeconds(_powerUpDuration);
        // set FAlSE _isPowerUpActive
        _isPowerUpActive = false;

        //Debug.Log("End of PowerUp");
        if (OnPowerUpStop != null)
        {
            OnPowerUpStop();
        }

    }



    private void OnCollisionEnter(Collision collisionObject)
    {
        // if (_isPowerUpActive)
        // {   
        // cek Tag collision apakah tag Enemy
        //     if (collisionObject.gameObject.CompareTag("Enemy"))
        //     {
        // panggil method EnemyIsDead yg ada di script Enemy
        //         collisionObject.gameObject.GetComponent<Enemy>().EnemyIsDead();
        //     }
        // }

        if (_isPowerUpActive && collisionObject.gameObject.CompareTag("Enemy"))
        {

            if (_audioSourceEnemyClip != null)
            {
                Debug.Log(_audioSourceEnemyClip);
                AudioSource.PlayClipAtPoint(_audioSourceEnemyClip, transform.position);
            }

            collisionObject.gameObject.GetComponent<Enemy>().EnemyIsDead();

            Debug.Log("Enemy dies");
        }
    }

    private void UpdateUI_HealthText()
    {
        Debug.Log("Nilai Health pas mo diupdate :" + _healthIntValue);
        _healthText.text = "Health : " + _healthIntValue;

        if (_healthIntValue <= 0) { Debug.Log("Game Over -> You lose"); }

    }


    public void PlayerIsDead()
    {

        if (_isHittedByEnemy) return;

        _isHittedByEnemy = true;
        StartCoroutine(ResetDamageFlag());

        Debug.Log("Nilai Health before dikurangi 1 :" + _healthIntValue);
        _healthIntValue -= 1;
        Debug.Log("Nilai Health after dikurangi 1 :" + _healthIntValue);

        if (_healthIntValue <= 0) { Debug.Log("Game Over -> You lose"); }

        _audioSourcePlayer.Play();

        if (_healthIntValue > 0)
        {
            transform.position = _respawnPoint.position;
        }
        else
        {

            _healthIntValue = 0;


            //      StartCoroutine(PauseThenLoadNext());
        }

        UpdateUI_HealthText();
    }


    private IEnumerator ResetDamageFlag()
    {
        yield return null; // wait one frame
        _isHittedByEnemy = false;
    }

    //private IEnumerator PauseThenLoadNext()
    //{


    // Show pause screen
    //  if (_pauseScreen != null)
    //      _pauseScreen.SetActive(true);

    // Pause gameplay but let audio continue
    //Time.timeScale = 0f;
    //AudioListener.pause = false; // ensure audio is not paused globally

    // Wait in *real time* (ignores timescale)
    //yield return new WaitForSecondsRealtime(_pauseDuration);

    // Restore time scale before loading next scene
    //Time.timeScale = 1f;

    // Hide pause screen
    //  if (_pauseScreen != null)
    //      _pauseScreen.SetActive(false);

    // Load next scene
    //  SceneManager.LoadScene("LoseScene");
    //}



}