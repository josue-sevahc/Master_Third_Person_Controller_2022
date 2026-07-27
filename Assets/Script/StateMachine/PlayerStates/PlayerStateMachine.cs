using System;
using UnityEngine.Animations.Rigging;
using UnityEngine;

namespace MasterController.FSM.PlayerFSM
{
    using MasterController;
    using MasterController.WeaponSystem;
    public class PlayerStateMachine : StateMachineManager
    {
        //Context - Resoponsável por chamar os estados
        //Herdando a StateMachineManager que herda MonoBehaviour, a máquina de estado do jogador
        //pode estar presa a um objeto como um comportamento mono, mas também tem o switchState e todo o resto

        //---------------------------------------------------------------------------------------------------------------
        //VARIAVEIS DE CONTROLE DE COMBATE
        [Header("COMBATE")]

        [field: SerializeField] public PlayerStatus _player;
        [field: SerializeField] public int _maxHealth;
        [field: SerializeField] public int _health;
        [field: SerializeField] public bool _forward = false;
        [field: SerializeField] public bool _aimMode = false;
        [field: SerializeField] public bool _aimModeOneHand = false;
        [field: SerializeField] public bool _fireMode = false;
        [field: SerializeField] public bool _fireModeOneHand = false;
        [field: SerializeField] public bool _fireModeTwoHands = false;
        [field: SerializeField] public bool _isEquipped = false;
        [field: SerializeField] public bool _haveSelectedWeapon = false;
        [field: SerializeField] public bool _isChangingWeapon = false;

        //---------------------------------------------------------------------------------------------------------------
        //VARIAVEIS DE WEAPON SYSTEM
        [Header("WEAPON SYSTEM")]
        [field: SerializeField] public float AimSensibility = 0.5f;
        [field: SerializeField] public Transform WeaponPivot = null;
        [field: SerializeField] public RigBuilder RigLayer = null;
        [field: SerializeField] public Rig Body_AimMode = null;
        [field: SerializeField] public Rig Weapon_Pose_Back = null;
        [field: SerializeField] public Rig Weapon_Pose_Leave = null;
        [field: SerializeField] public Rig Weapon_Pose_Base = null;
        [field: SerializeField] public Rig Weapon_Aiming = null;
        [field: SerializeField] public Rig Rig_Hands = null;
        [field: SerializeField] public TwoBoneIKConstraint Right_Hand_Rig = null;
        [field: SerializeField] public TwoBoneIKConstraint Left_Hand_Rig = null;
        [field: SerializeField] public WeaponManager Weapon = null;
        [field: SerializeField] public SetAnimationWeight SetAnimation = null; //{ get; private set; }

        //---------------------------------------------------------------------------------------------------------------
        // VELOCIDADE DE GIRO
        [Header("ROTAÇÃO")]

        [field: SerializeField] public float _turnSpeed;

        //---------------------------------------------------------------------------------------------------------------
        [Header("Jumping")]
        [field: SerializeField] public bool _playerJumping = false;
        [field: SerializeField] public bool _jumpWasPressedLastTime = false;
        [field: SerializeField] public float _initialJumpForce = 2500.0f;
        [field: SerializeField] public float _continuousJumpMultiplier = 0.1f;
        [field: SerializeField] public float _jumpTime = 0.175f;
        [field: SerializeField] public float _jumpTimeCounter = 0.0f;
        [field: SerializeField] public float _coyoteTime = 0.15f;
        [field: SerializeField] public float _coyoteTimeCounter = 0.0f;
        [field: SerializeField] public float _jumpPressedBuffer = 0.2f;
        [field: SerializeField] public float _jumpPressedBufferCounter = 0.0f;
        [field: SerializeField] public float _calculateJumpInput = 0.0f;
        [field: SerializeField] public float _JumpCounter = 0.0f;
        [field: SerializeField] public float _EixoY = 0.0f;

        //---------------------------------------------------------------------------------------------------------------
        //VARIAVEIS DE CHECAGEM DO CHÃO

        [Header("TOCAR O CHÃO")]

        [field: SerializeField] public bool _touchGround;
        [field: SerializeField] public float _touchGroundDistance = 0.0f;
        [field: SerializeField] public float _baseCounter = 0.01f;
        [field: SerializeField] [Range(0.001f, 0.9f)] public float _checkTouchGround = 0.001f;

        [Header("CHECAR CHÃO")]
        [field: SerializeField] public bool _playerIsGrounded; //{ get; private set; }
        [field: SerializeField] public bool _playerBaseGrounded; //{ get; private set; }
        [field: SerializeField] public float _groundCheckDistanceTolerance = 0.01f;
        [field: SerializeField] public float _playerCentergroundDistance = 0.0f;
        [field: SerializeField] [Range(-0.95f, 1.05f)] public float _bufferCheckDistance = 0.05f;
        [field: HideInInspector] public float _groundCheckRadiusMultiplier = 0.9f;
        public RaycastHit _groundCheckHit = new RaycastHit();

        public bool _playerFall = false;

        //---------------------------------------------------------------------------------------------------------------
        //VARIAVEIS DE GRAVIDADE

        [Header("Gravity")]
        [field: SerializeField] public float _gravityFallCurrent = -100.0f;
        [field: SerializeField] public float _gravityFallMin = -100.0f;
        [field: SerializeField] public float _gravityFallMax = -500.0f;
        [field: SerializeField] [Range(-5.0f, -35.0f)] public float _gravityFallIncrementAmount = -10.0f;
        [field: SerializeField] public float _gravity = -1.0f;

        //---------------------------------------------------------------------------------------------------------------
        [Header("Gravity Slope and Wall Run")]
        [field: SerializeField] public float _maxSlopeAngle = 70.0f;
        [field: SerializeField] public RaycastHit _slopeHit = new RaycastHit();
        [field: SerializeField] public float _angle;
        [field: SerializeField] public bool _onSlope = false;

        //---------------------------------------------------------------------------------------------------------------
        [Header("Sliding")]
        [field: SerializeField] public bool _slide = false;
        [field: SerializeField] public bool _slided = false;

        [field: SerializeField] public float _maxSlideTime = 1.5f;
        [field: SerializeField] public float _slideTimer = 0.0f;

        //---------------------------------------------------------------------------------------------------------------
        [Header("Flying")]
        [field: SerializeField] public bool _playerFlying = false;
        [field: SerializeField] public bool _FlyBoost = false;
        [field: SerializeField] public float _calculateFlyInput = 0.0f;
        [field: SerializeField] public float _flyTime = 1.5f;
        [field: SerializeField] public float _flyTimeCounter = 0.0f;
        [field: SerializeField] public bool _flyBreak = false;
        [field: SerializeField] public Vector3 _flyDirection;

        //---------------------------------------------------------------------------------------------------------------
        //VARIAVEIS DE CONTROLE DE MOVIMENTO
        [Header("MOVIMENTO")]

        [field: SerializeField] public float _currentVelocityAnimatorZ;
        [field: SerializeField] public float _currentVelocityAnimatorX;

        [field: HideInInspector] public float _velocityWalk = 1.0f;
        [field: HideInInspector] public float _velocityJog = 2.0f;
        [field: HideInInspector] public float _velocityDash = 4.0f;
        [field: HideInInspector] public float _velocityBoost = 7.0f;
        [field: HideInInspector] public float _movementMultiplier = 50.0f;
        [field: HideInInspector] public float _velocityMultiple = 1.8f;

        [field: SerializeField] public bool _activeInventory = false;
        [field: SerializeField] public bool _moveActive = false;

        [field: SerializeField] public float _rotationPlayer;

        [field: SerializeField] public PlayerRotationRelativeToCamera _relativeRotationCamera;
        [field: SerializeField] public bool _moveToCamera = false;
        [field: SerializeField] public float _distanceFront = 0.0f;
        [field: SerializeField] public float _distanceBack = 0.0f;

        [field: SerializeField] public Vector3 _playerMoveInput = Vector3.zero;
        [field: SerializeField] public Vector3 _playerAnimation;
        [field: SerializeField] public Vector3 _playerForce;
        [field: SerializeField] public Vector3 _slopeDirection;

        [field: SerializeField] public bool _Break = false;
        [field: SerializeField] public bool _fallen = false;
        [field: SerializeField] public float _currentGravity = 0.0f;

        //---------------------------------------------------------------------------------------------------------------
        [Header("Level Update")]
        [field: SerializeField] public float _slideDivider = 8.0f; // Quanto menor maior a potência do Slide
        [field: SerializeField] public float _slideRechargerTime = 1.0f; //

        //---------------------------------------------------------------------------------------------------------------
        //VARIAVEIS DE CONTROLE DE MOVIMENTO
        [Header("TIMERS")]

        [field: SerializeField] public FunctionTimer Timer = null;
        [field: SerializeField] public Action _action = null;
        [field: SerializeField] public float _timer = 0.0f;

        //---------------------------------------------------------------------------------------------------------------
        //VARIAVEIS DE CONTROLE DE COLISÃO
        [Header("COLISÃO")]

        [field: SerializeField] public CapsuleCollider CapsuleCollider = null;
        [field: SerializeField] public Transform rayCast = null;

        //---------------------------------------------------------------------------------------------------------------
        //VARIAVEIS DE INPUT SYSTEM
        [Header("ENTRADA DE DADOS")]

        [field: SerializeField] public InputReader Input = null;
        [field: SerializeField] public Vector3 PlayerLookInput = Vector3.zero;

        //---------------------------------------------------------------------------------------------------------------
        // ANIMAÇÃO
        [Header("ANIMAÇÃO")]

        [field: SerializeField] public GameObject PlayerModel;
        [field: SerializeField] public Animator Animator;

        //---------------------------------------------------------------------------------------------------------------
        //VARIAVEIS DE CONTROLE DE VISÃO
        [Header("VISÃO")]

        [field: SerializeField] public Transform MainCamera = null;
        [field: SerializeField] public Transform Player = null;
        [field: SerializeField] public Transform Orientation = null;
        [field: SerializeField] public Transform PlayerObj = null;
        [field: SerializeField] public Rigidbody PlayerRigidbody = null;

        private void Start()
        {
            Weapon = this.GetComponent<WeaponManager>();

            SetAnimation = this.GetComponentInChildren<SetAnimationWeight>();

            CapsuleCollider = Player.GetComponent<CapsuleCollider>();

            Animator = PlayerModel.GetComponent<Animator>();

            MainCamera = Camera.main.transform;

            _player = GetComponent<PlayerStatus>();

            SwitchState(new MoveState(this));
        }
    }   
}
