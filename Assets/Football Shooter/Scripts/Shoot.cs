using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using Random = UnityEngine.Random;
using UnityEngine.UI;

public class Shoot : MonoBehaviour
{


	#region U N W A N T E D





	//These are all the variables to control the ball
	public float _ballControlLimit;

	public Transform _ballTarget;
	protected Vector3 beginPos;
	protected bool _isShoot = false;

	public float minDistance = 100;

	public Rigidbody _ball;
	public float factorUp = 0.008f;
	// 10f
	public float factorDown = 0.003f;
	// 1f
	public float factorLeftRight = 0.12f;
	// 2f
	public float factorLeftRightMultiply = 0.003f;
	// 2f
	public float _zVelocity = 24f;

	public AnimationCurve _curve;
	protected Camera _mainCam;

	protected float factorUpConstant = 0.03f * 960f;
	// 0.015f * 960f;
	public float factorDownConstant ;//0.006f * 960f;
	// 0.005f * 960f;
	protected float factorLeftRightConstant = 0.0235f * 640f;
	// 0.03f * 640f; // 0.03f * 640f;
	public float _speedMin = 18;
	// Velocidad mínima
	public float _speedMax = 28;
	// Velocidad máxima


	public Transform _ballShadow;




	//These are all the variables to control the ball

	public float _distanceMinZ;
	public float _distanceMaxZ;

	public float _distanceMinX;
	public float _distanceMaxX;

	public bool _isShooting = false;
	public bool _canControlBall = false;

	public Transform _cachedTrans;

	public bool _enableTouch = false;
	public float screenWidth;
	public float screenHeight;

	Vector3 _prePos, _curPos;
	public float angle;
	protected ScreenOrientation orientation;

	protected Transform _ballParent;

	protected RaycastHit _hit;
	public bool _isInTutorial = false;
	public Vector3 ballVelocity;

	private float _ballPostitionZ = -22f;
	private float _ballPostitionX = 0f;

	public float BallPositionZ {
		get { return _ballPostitionZ; }
		set { _ballPostitionZ = value; }
	}

	public float BallPositionX {
		get { return _ballPostitionX; }
		set { _ballPostitionX = value; }
	}

	public TrailRenderer _effect;

	[Header("Posición de Respawn Fija")]
	public float respawnX = 0f;
	public float respawnY = 0.5f;
	public float respawnZ = -4.7f;
	public float respawnRotationX = 0f;

	[Header("Goalkeeper AI")]
	public GoalkeeperAI goalkeeper;


	protected virtual void Awake ()
	{
		
		//initlizing the variables
			_cachedTrans = transform;
			_isShooting = true;
			_ballParent = _ball.transform;
			_distanceMinX = 0f;
			_distanceMaxX = 0f;
			_distanceMinZ = -14f;
			_distanceMaxZ = -14f;

			// Auto-encontrar el arco si no está asignado
			if (_ballTarget == null) {
				GameObject goal = GameObject.FindGameObjectWithTag("Goal");
				if (goal == null) {
					goal = GameObject.Find("Goal");
				}
				if (goal == null) {
					goal = GameObject.Find("Arco");
				}
				if (goal != null) {
					_ballTarget = goal.transform;
				} else {
					Debug.LogWarning("No se encontró el arco. Por favor asigna manualmente el Ball Target en el Inspector.");
				}
			}

			// Auto-encontrar el arquero si no está asignado
			if (goalkeeper == null) {
				goalkeeper = FindObjectOfType<GoalkeeperAI>();
				if (goalkeeper == null) {
					Debug.LogWarning("No se encontró el GoalkeeperAI. Por favor asigna manualmente en el Inspector.");
				}
			}

	}

	public virtual void goalEvent (bool isGoal)
	{
		_canControlBall = false;
		_isShooting = false;
	}

	public void calculateFactors ()
	{
		screenHeight = Screen.height;
		screenWidth = Screen.width;

		// Calcular factores basados en la resolución actual
		minDistance = (100 * screenHeight) / 960f;

		// Ajustar factores para diferentes densidades de pantalla
		float densityFactor = 1f;
		#if UNITY_ANDROID || UNITY_IOS
		densityFactor = Screen.dpi / 160f; // Android reference DPI
		if (densityFactor < 1f) densityFactor = 1f; // Mínimo factor
		#endif

		factorUp = factorUpConstant / screenHeight;
		factorDown = factorDownConstant / screenHeight;
		factorLeftRight = (factorLeftRightConstant / screenWidth) * densityFactor;

		Debug.Log($"[Touch] Screen: {screenWidth}x{screenHeight}, DPI: {Screen.dpi}, DensityFactor: {densityFactor}");

	}

	protected void LateUpdate ()
	{
		// Detectar cambios de orientación o resolución (común en móviles)
		if (screenHeight != Screen.height || screenWidth != Screen.width || orientation != Screen.orientation) {
			orientation = Screen.orientation;
			calculateFactors ();
		}
	}
	public void enableTouch ()
	{
		_enableTouch = true;
	}

	public void disableTouch ()
	{
		StartCoroutine (_disableTouch ());
	}

	private IEnumerator _disableTouch ()
	{
		yield return new WaitForEndOfFrame ();
		_enableTouch = false;
	}
	void FixedUpdate ()
	{
		ballVelocity = _ball.linearVelocity;

		// Comentado: código incompleto que podría causar problemas de posición
		// Vector3 pos = _ball.transform.position;
		// pos.y = 0.015f;
		// Si necesitas mantener el balón a una altura específica, descomenta y agrega:
		// _ball.transform.position = pos;
	}
	#endregion

	//====================================================================

	// Use this for initialization
	protected virtual void Start ()
	{
		// Configuración para móviles
		#if UNITY_ANDROID || UNITY_IOS
		Screen.SetResolution(1080, 1920, false);
		// Mantener la pantalla encendida
		Screen.sleepTimeout = SleepTimeout.NeverSleep;
		// Activar multitoque (aunque solo usemos el primer dedo)
		Input.multiTouchEnabled = true;
		#endif

		enableTouch ();

		
#if UNITY_WP8 || UNITY_ANDROID || UNITY_IOS
		Time.maximumDeltaTime = 0.2f;
		Time.fixedDeltaTime = 0.008f;
#else
		Time.maximumDeltaTime = 0.1f;
		Time.fixedDeltaTime = 0.005f;
#endif

		orientation = Screen.orientation;
		calculateFactors ();


		reset ();


	}

	void OnDestroy (){}



	protected virtual void Update ()
	{


		if (_enableTouch) {
			// Soporte para dispositivos móviles (Touch)
			if (Input.touchCount > 0) {
				Touch touch = Input.GetTouch(0);
				Vector3 touchPosition = touch.position;

				switch (touch.phase) {
					case TouchPhase.Began:
						mouseBegin(touchPosition);
						break;
					case TouchPhase.Moved:
					case TouchPhase.Stationary:
						mouseMove(touchPosition);
						break;
					case TouchPhase.Ended:
					case TouchPhase.Canceled:
						mouseEnd();
						break;
				}
			}
			// Soporte para PC/Editor/WebGL (Mouse) - para testing y WebGL builds
			else if (Application.isEditor || 
					 Application.platform == RuntimePlatform.WindowsPlayer || 
					 Application.platform == RuntimePlatform.OSXPlayer ||
					 Application.platform == RuntimePlatform.WebGLPlayer) {
				if (Input.GetMouseButtonDown(0)) {
					mouseBegin(Input.mousePosition);
				} else if (Input.GetMouseButton(0)) {
					mouseMove(Input.mousePosition);
				} else if (Input.GetMouseButtonUp(0)) {
					mouseEnd();
				}
			}
			if (_isShoot) {
				Vector3 speed = _ball.linearVelocity;
				speed.z = _zVelocity;
				_ball.linearVelocity = speed;
			}
		}
		// Solo verificar posición anómala cuando NO se está jugando
		if (_ball != null && !_isShoot && !_isShooting) {
			Vector3 currentPos = _ball.transform.position;
			Vector3 expectedPos = new Vector3(BallPositionX, respawnY, BallPositionZ);
			
			float distanceFromExpected = Vector3.Distance(currentPos, expectedPos);
			
			// Si el balón se alejó más de 50 unidades cuando debería estar quieto
			if (distanceFromExpected > 50f) {
				Debug.LogError($"¡DETECTADO! Cambio anómalo de posición del balón cuando debería estar en reposo!");
				Debug.LogError($"Posición actual: {currentPos}");
				Debug.LogError($"Posición esperada: {expectedPos}");
				Debug.LogError($"Distancia: {distanceFromExpected}");
				Debug.LogError($"Parent del balón: {(_ball.transform.parent != null ? _ball.transform.parent.name : "null")}");
				Debug.LogError($"Estado: _isShoot={_isShoot}, _isShooting={_isShooting}");
				Debug.Break(); // Pausa el editor de Unity.
			}
		}
	}

	public void mouseBegin (Vector3 pos)
	{
		_prePos = _curPos = pos;
		beginPos = _curPos;

	}

	public void mouseEnd ()
	{
		if (_isShoot == true) {		
			_canControlBall = false;
			_isShoot = false;
			disableTouch ();
			StartCoroutine (resetCoroutine ());
		}
	}

	IEnumerator resetCoroutine ()
	{
		yield return new WaitForSeconds (1.5f);
		reset ();
		enableTouch ();
	}


	public void mouseMove (Vector3 pos)
	{
		//	print (pos.ToString());
		if (_curPos != pos) {		// touch phase moved
			_prePos = _curPos;
			_curPos = pos;

			
			Vector3 distance = _curPos - beginPos;
			
				if (_isShoot == false) {				// SUSPENDED
					if (distance.y > 0 && distance.magnitude >= minDistance) {		
						{
							_isShoot = true;
							
							// 1) Dirección al arco con verificación
							Vector3 targetDir = (_ballTarget.position - _ball.transform.position);
							targetDir.y = 0f;
							Vector3 shootDir = targetDir.normalized;
							Vector3 rightDir = Vector3.Cross(Vector3.up, shootDir).normalized;
							
							// 2) Lateral basado en el gesto (simétrico respecto a izquierda/derecha)
							float angleSwipe = Mathf.Atan2(distance.x, distance.y);
							float lateralInput = Mathf.Sin(angleSwipe); // -1 (izquierda) .. 1 (derecha)
							
							float lateralSensitivity = 0.18f;
							float x = lateralInput * lateralSensitivity * _zVelocity;
							x = Mathf.Clamp(x, -_zVelocity * 0.33f, _zVelocity * 0.33f);
							
							// 3) Monta la velocidad final
							Vector3 finalVel = shootDir * _zVelocity       // hacia adelante
								+ rightDir * x             // lateral
								+ Vector3.up * (distance.y * factorUp); // altura basada en gesto del usuario
							
							_ball.linearVelocity = finalVel;
							float torqueMultiplier = 0.085f; // simétrico
							_ball.angularVelocity = new Vector3(0f, x * torqueMultiplier, 0f);

							// Notificar al arquero sobre el disparo
							if (goalkeeper != null) {
								goalkeeper.ReactToShot(finalVel);
							}
						}
					}
				} else {				
				if (true) {
					if (_cachedTrans.position.z < -_ballControlLimit) {
						// If the farther than the 6m frame, the ball will rotate, go in the distance of 6m not to make the game balance.

						// Control dinámico tras el disparo
						distance = _curPos - _prePos;
						Vector3 speed = _ball.linearVelocity;

						speed.y += distance.y * ((distance.y > 0) ? factorUp : factorDown);

							// Control lateral simétrico tras el disparo
							speed.x += distance.x * factorLeftRight;

						_ball.linearVelocity = speed;

							// Torque de curva simétrico
							Vector3 av = _ball.angularVelocity;
							av.y += distance.x * factorLeftRight;
							_ball.angularVelocity = av;
						//**************************************************************************************
			
					} else {
						_canControlBall = false;

					}
				}
			}
		}
	}



	public virtual void reset ()
	{
		// Resetear estado de triggers para nuevo disparo
		TriggerActivation.ResetTriggerState();
		
		// Usar posición fija de respawn en lugar de aleatoria
		reset (respawnX, respawnZ);
	}

	public virtual void reset (float x, float z)
	{

		Invoke ("enableEffect", 0.1f);

		BallPositionX = x;
		BallPositionZ = z;


		_canControlBall = true;
		_isShoot = false;
		_isShooting = true;

		// reset ball
		_ball.linearVelocity = Vector3.zero;
		_ball.angularVelocity = Vector3.zero;
		_ball.transform.localEulerAngles = Vector3.zero;


		// Mantener el balón como hijo del MainScenario usando posición local
		if (_ball.transform.parent != null) {
			// Establecer posición y rotación local relativa al parent (MainScenario)
			_ball.transform.localPosition = new Vector3 (BallPositionX, respawnY, BallPositionZ);
			_ball.transform.localEulerAngles = new Vector3 (respawnRotationX, 0, 0);
		} else {
			// Si no tiene parent, buscar MainScenario y asignarlo
			Transform mainScenario = GameObject.Find("MainScenario")?.transform;
			if (mainScenario != null) {
				_ball.transform.parent = mainScenario;
				_ball.transform.localPosition = new Vector3 (BallPositionX, respawnY, BallPositionZ);
				_ball.transform.localEulerAngles = new Vector3 (respawnRotationX, 0, 0);
			} else {
				// Fallback: usar posición mundial
				_ball.transform.position = new Vector3 (BallPositionX, respawnY, BallPositionZ);
				_ball.transform.eulerAngles = new Vector3 (respawnRotationX, 0, 0);
			}
		}
		
		Debug.Log($"[Reset] Posición del balón establecida: {_ball.transform.position}");

		float val = (Mathf.Abs (_ball.transform.position.z) - _distanceMinZ) / (_distanceMaxZ - _distanceMinZ);
		_zVelocity = Mathf.Lerp (_speedMin, _speedMax, val);

		// Resetear el arquero para el próximo disparo
		if (goalkeeper != null) {
			goalkeeper.resetGoalkeeper();
		}

	}
}
