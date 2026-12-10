using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Processors;

public class TankController : MonoBehaviour
{
	private Rigidbody m_rb;
	[SerializeField] private Transform[] m_wheels;
	[SerializeField] private float m_tankSpeed;
    private float m_accel;

    [SerializeField] private float m_minXAngleDeg = 10;
    [SerializeField] private float m_maxXAngleDeg = 60;
	[SerializeField] private Transform m_springArm;
    [SerializeField] private Transform m_camera;
	private Vector2 m_camAngles;

    private AM_02Tank m_ActionMap; //input

	private void Awake()
	{
		m_rb = GetComponent<Rigidbody>();
		m_ActionMap = new AM_02Tank();
	}

	private void OnEnable()
	{
		m_ActionMap.Enable();

		m_ActionMap.Default.Accelerate.performed += Handle_AcceleratePerformed;
		m_ActionMap.Default.Accelerate.canceled += Handle_AccelerateCanceled;
		m_ActionMap.Default.Steer.performed += Handle_SteerPerformed;
		m_ActionMap.Default.Steer.canceled += Handle_SteerCanceled;
		m_ActionMap.Default.Fire.performed += Handle_FirePerformed;
		m_ActionMap.Default.Fire.canceled += Handle_FireCanceled;
		m_ActionMap.Default.Aim.performed += Handle_AimPerformed;
		m_ActionMap.Default.Zoom.performed += Handle_ZoomPerformed;
	}
	private void OnDisable()
	{
		m_ActionMap.Disable();

		m_ActionMap.Default.Accelerate.performed -= Handle_AcceleratePerformed;
		m_ActionMap.Default.Accelerate.canceled -= Handle_AccelerateCanceled;
		m_ActionMap.Default.Steer.performed -= Handle_SteerPerformed;
		m_ActionMap.Default.Steer.canceled -= Handle_SteerCanceled;
		m_ActionMap.Default.Fire.performed -= Handle_FirePerformed;
		m_ActionMap.Default.Fire.canceled -= Handle_FireCanceled;
		m_ActionMap.Default.Aim.performed -= Handle_AimPerformed;
		m_ActionMap.Default.Zoom.performed -= Handle_ZoomPerformed;
	}

	private void Handle_AcceleratePerformed(InputAction.CallbackContext context)
	{
		print("doin it");
		print(context.ReadValue<float>());
		if (context.ReadValue<float>() > 0)
		{
			m_accel = context.ReadValue<float>();
		}
		else m_accel = context.ReadValue<float>() * 0.7f;
    }

	private void Handle_AccelerateCanceled(InputAction.CallbackContext context)
	{
		m_accel = 0.0f;
	}

	private void Handle_SteerPerformed(InputAction.CallbackContext context)
	{

	}

	private void Handle_SteerCanceled(InputAction.CallbackContext context)
	{

	}

	private void Handle_FirePerformed(InputAction.CallbackContext context)
	{

	}

	private void Handle_FireCanceled(InputAction.CallbackContext context)
	{

	}

	private void Handle_AimPerformed(InputAction.CallbackContext context)
	{
		Vector2 deltapos = context.ReadValue<Vector2>();

		deltapos.y *= -1;

		m_camAngles.x = Mathf.Clamp(m_camAngles.x + deltapos.y, m_minXAngleDeg, m_maxXAngleDeg);
		m_camAngles.y = Mathf.Repeat(m_camAngles.y + deltapos.x, 360f);

		m_springArm.rotation = Quaternion.Euler(m_camAngles);
	}

	private void Handle_ZoomPerformed(InputAction.CallbackContext context)
	{

	}

    private void FixedUpdate()
    {
        Vector3 tankForward = transform.forward;

		foreach(var wheel in m_wheels)
		{
			m_rb.AddForceAtPosition(m_accel * tankForward * m_tankSpeed, wheel.position, ForceMode.Acceleration);
		}
    }
}