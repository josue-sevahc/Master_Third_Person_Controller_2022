#define testeAnimation

using UnityEngine;

namespace MasterController.FSM.PlayerFSM
{
    using MasterController.WeaponSystem;
    using System;

    public abstract class PlayerBaseState : BaseState
    {
        //VARIAVEIS DE CONTROLE DE MOVIMENTO DO INPUT
        protected bool _movePressed = false;
        protected bool _mouse1IsPressed = false;
        protected bool _mouse2IsPressed = false;
        protected bool _mouse3IsPressed = false;
        protected float _scrollYValue = 0.0f;
        protected bool _action1IsPressed = false;
        protected bool _runIsPressed = false;
        protected bool _walkIsPressed = false;
        protected bool _jumpIsPressed = false;

        //Porque criar a maquina de Estados do Jogador e a Base de Estados do jogador?
        //Para poder referenciar e acessar todos os componentes do Player de qualquer Estado que herdar� suas propriedades
        //que por sua vez armazenam tais componentes do objeto anexo ao PlayerStateMachine (player)
        //---------------------------------------------------------------------------------------------------------------
        protected PlayerStateMachine stateMachine;

        //Met�do contrutor para PlayerStateMachine (Para que o mesmo seja instanciado nos estados que herdam a classe PlayerBaseState)
        public PlayerBaseState(PlayerStateMachine stateMachine)
        {
            this.stateMachine = stateMachine;
        }

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------//
        //MET�DOS DE ENTRADA DE DADOS

        protected void AdvancedPlayerInput()
        {
            //PlayerInventory();
            if (stateMachine.Input.MoveInput.x != 0.0f || stateMachine.Input.MoveInput.y != 0.0f)
                _movePressed = true;
            else
                _movePressed = false;
            //---------------------------------------------------------------------------------------------------------------
            if (stateMachine.Input.JumpIsPressed)
                _jumpIsPressed = true;
            else
                _jumpIsPressed = false;
            //---------------------------------------------------------------------------------------------------------------
            if (stateMachine.Input.RunIsPressed)
                _runIsPressed = true;
            else
                _runIsPressed = false;
            //---------------------------------------------------------------------------------------------------------------
            if (stateMachine.Input.Action1IsPressed)
                _action1IsPressed = true;
            else
                _action1IsPressed = false;
            //---------------------------------------------------------------------------------------------------------------
            if (stateMachine.Input.Mouse3IsPressed)
                _mouse3IsPressed = true;
            else
                _mouse3IsPressed = false;
            //---------------------------------------------------------------------------------------------------------------
            if (stateMachine.Input.Mouse1IsPressed)
                _mouse1IsPressed = true;
            else
                _mouse1IsPressed = false;
            //---------------------------------------------------------------------------------------------------------------
            if (stateMachine.Input.Mouse2IsPressed)
                _mouse2IsPressed = true;
            else
                _mouse2IsPressed = false;
            //---------------------------------------------------------------------------------------------------------------
            if (stateMachine.Input.ScrollY != 0.0f)
                _scrollYValue = stateMachine.Input.ScrollY;
        }

        public void GetWeaponState()
        {
            if (stateMachine.Weapon.isEquipped)
                stateMachine._isEquipped = true;
            else
                stateMachine._isEquipped = false;
        }

        protected void SetCursorState()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            if (Cursor.lockState == CursorLockMode.Locked && !Cursor.visible && _action1IsPressed)
            {
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.Confined;
            }
            else if (Cursor.lockState != CursorLockMode.Locked && Cursor.visible && _action1IsPressed)
            {
                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.Locked;
            }
        }

        protected void SetAimState()
        {
            if (_mouse1IsPressed && stateMachine._isEquipped && !stateMachine._playerFlying)
                stateMachine._fireMode = true;
            else if (_mouse2IsPressed && !_mouse1IsPressed && stateMachine._isEquipped && !stateMachine._playerFlying && !_runIsPressed)
            {
                stateMachine._aimMode = true;
                stateMachine._fireMode = false;
            }
            else if (_mouse2IsPressed && stateMachine._isEquipped && stateMachine._isEquipped && !stateMachine._playerFlying && !_runIsPressed)
                stateMachine._aimMode = true;
            else
            {
                stateMachine._fireMode = false;
                stateMachine._aimMode = false;
            }
        }

        protected void PlayerFiring()
        {
            if (stateMachine._fireMode)
                stateMachine.Weapon.StartFiring();

            if (stateMachine.Weapon.weapon.isFiring)
                stateMachine.Weapon.UpdateFiring();

            if (!stateMachine._fireMode)
                stateMachine.Weapon.StopFiring();
        }

        protected bool DelayFiring(float delayTime)
        {
            bool isFiring;
            //Debug.Log(stateMachine.Layer_WeaponAiming.weight);
            if (stateMachine.Weapon_Aiming.weight < 1.0f)
                isFiring = false;
            else
            {
                if (delayTime > 0.0f)
                    isFiring = false;
                else
                    isFiring = true;
            }
            return isFiring;
        }

        public void ChangeRigWeight()
        {
            //stateMachine.SetAnimation.SetRigWeight();
        }

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------//
        //MET�DOS DE MOVIMENTO NO SOLO

        /// <summary>
        /// MET�DO QUE DETERMINA SEQU�NCIAS DE COMANDOS PARA MOVIMENTOS DO PLAYER
        /// </summary>
        /// <returns>float(currentVelocity);</returns>
        protected void PlayerMovementInput()
        {
            if (stateMachine.Input.MovePressed && !stateMachine._playerFlying)
            { // Walk
                _movePressed = true;
                if (stateMachine.Input.RunIsPressed)
                { // Boost
                    _runIsPressed = true;
                    //---------------------------------------------------------------------------------------------------------------
                    if (stateMachine.Input.Mouse2IsPressed)
                    { // Dash
                        _mouse2IsPressed = true;
                    }
                    else// if (!stateMachine.Input.DashIsPressed)
                    {
                        _mouse2IsPressed = false;
                    }
                }
                else// if (!stateMachine.Input.RunIsPressed)
                {
                    _runIsPressed = false;
                    _mouse2IsPressed = false;
                    //---------------------------------------------------------------------------------------------------------------
                    if (stateMachine.Input.WalkIsPressed)
                    { // Dash
                        _walkIsPressed = true;
                    }
                    else// if (!stateMachine.Input.WalkIsPressed)
                    {
                        _walkIsPressed = false;
                    }
                }
            }
            else if (stateMachine._playerFlying && _movePressed)
            { // Se Flying e Movendo => Gerencia Velocidade de Anima��o de Voo
                if (stateMachine.Input.Mouse2IsPressed && stateMachine._FlyBoost)
                    _mouse2IsPressed = true;
                else
                    _mouse2IsPressed = false;
            }
            else if (stateMachine._playerFlying && !_movePressed)
                _movePressed = true;
            else
                _movePressed = false;
        }

        /// <summary>
        /// MET�DO QUE PEGA OS VALORES DE ENTRADA DO MOUSE DO JOGADOR PARA ROTACIONAR O PLAYER E A C�MERA
        /// </summary>
        /// <returns></returns>
        protected Vector3 GetLookInput()
        {
            //---------------------------------------------------------------------------------------------------------------
            // PASSO 2 - ROTACIONAR O MODELO DO PLAYER EM RELA��O A C�MERA DE FORMA LIVRE (PLAYERMODEL)
            //
            // 1-OBTER ENTRADA HORIZONTAL E VERTICAL DO USU�RIO (MOUSE OU JOYSTICK)

            float horizontalInput;
            float verticalInput;

            if (!stateMachine._aimMode || !stateMachine._fireMode)
            {
                horizontalInput = stateMachine.Input.LookInput.x;
                verticalInput = stateMachine.Input.LookInput.y;
            }
            else
            {
                horizontalInput = stateMachine.Input.LookInput.x * stateMachine.AimSensibility;
                verticalInput = stateMachine.Input.LookInput.y * stateMachine.AimSensibility;
            }

            if (horizontalInput != 0.0f || verticalInput != 0.0f)
                return new Vector3(horizontalInput, verticalInput, 0.0f);
            else
                return new Vector3(0.0f, 0.0f, 0.0f);
        }

        /// <summary>
        /// MET�DO QUE PEGA OS VALORES DE ENTRADA DO JOGADOR PARA MOVIMENTAR O PLAYER
        /// </summary>
        /// <returns>Vector3(stateMachine.Input.LookInput.normalized.x, y: 0.0f, z: stateMachine.Input.LookInput.normalized.y);</returns>
        protected Vector3 GetMoveInput()
        {
            float moveDirectionY;
            PlayerMovementVelocity();
            if (stateMachine.Input.MoveInput.x != 0.0f || stateMachine.Input.MoveInput.y != 0.0f)
            {
                moveDirectionY = PlayerSlope().y;
                _movePressed = true;
                return new Vector3(stateMachine.Input.LookInput.normalized.x, y: moveDirectionY, z: stateMachine.Input.LookInput.normalized.y);
            }
            else
            {
                moveDirectionY = PlayerFallGravity();
                _movePressed = false;
                return new Vector3(stateMachine.Input.LookInput.normalized.x, y: moveDirectionY, z: stateMachine.Input.LookInput.normalized.y);
            }
        }

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------//
        //MET�DOS DE CONTROLE DE C�MERA

        /// <summary>
        /// MET�DO QUE DETERMINA A FRENTE DO PLAYER PARA A ORIENTA��O DA DIRE��O QUE DEVER� SE MOVER
        /// </summary>
        /// <returns>Vector3(stateMachine.MainCamera.transform.position.x, stateMachine.Player.position.y, stateMachine.MainCamera.transform.position.z);</returns>
        public Vector3 LookForward()
        {
            // PASSO 1 - ROTACIONAR ORIENTA��O
            //
            // CALCULAR A DIRE��O DO PLAYER PARA DESCOBRIR ONDE FICA A FRENTE (FORWARD)
            // OBS.: (IGNORAMOS O EIXO Y DA C�MERA J� QUE ELE SE REFERE A ROTA��O HORIZONTAL DA C�MERA, E QUEREMOS ELA "SEMPRE" VOLTADA HORIZONTALMENTE PARA O PLAYER)

            Vector3 viewDir;


            //---------------------------------------------------------------------------------------------------------------
            // 1-OBTER ENTRADA HORIZONTAL E VERTICAL DO USU�RIO (TECLADO OU JOYSTICK)
            float horizontalInput = stateMachine.Input.MoveInput.x;
            float verticalInput = stateMachine.Input.MoveInput.y;

            //---------------------------------------------------------------------------------------------------------------
            // 2-CALCULO PARA DEFINIR DIRE��O (FRENTE) DA VISUALIZA��O=> POSI��O DO PLAYER MENOS(-) NOVO VECTOR3(CAMERA.POSI��OX, PLAYER.POSI��OY, CAMERA.POSI��OZ)
            viewDir = stateMachine.Player.position - new Vector3(stateMachine.MainCamera.transform.position.x, stateMachine.Player.position.y, stateMachine.MainCamera.transform.position.z);

            //---------------------------------------------------------------------------------------------------------------
            // 3-ORIENTA��O PARA A FRENTE RECEBE A DIRE��O DA VISUALIZA��O NORMALIZADA
            //stateMachine.Orientation.right = new Vector3(viewDir.y, 0, viewDir.x);
            stateMachine.Orientation.forward = viewDir.normalized;

            //Debug.Log("Forward " + stateMachine.Orientation.forward);
            //Debug.Log("Right " + stateMachine.Orientation.right);

            //---------------------------------------------------------------------------------------------------------------
            // CALCULAR DIRE��O DE ENTRADA PARA A ROTA��O E MOVIMENTO DO PLAYER
            // 4-USAR A ORIENTA��O PARA FRENTE VEZES(*) A ENTRADA VERTICAL MAIS(+) A ORIENTA��O PARA A DIREIRA VEZES(*) A ENTRADA HORIZONTAL
            Vector3 inputDirection;
            float lookDirectionX;
            float currentRotation = stateMachine.Animator.GetFloat("ForwardRotation");
            stateMachine._rotationPlayer = Vector3.Angle(Vector3.right, stateMachine.MainCamera.right);
            //_rotationCamera = stateMachine.MainCamera.transform.position.y;

            // float angle = Vector3.Angle(Vector3.up, stateMachine._slopeHit.normal);

            inputDirection = stateMachine.Orientation.forward;
            lookDirectionX = stateMachine.Input.LookInput.normalized.x;

            if (stateMachine._aimMode || !stateMachine._aimMode && _mouse1IsPressed)
            {
                // AIM MODE VERIFICA APENAS A DIRE��O FRONTAL PARA QUE O PLAYER N�O ROTACIONE
                if (lookDirectionX < inputDirection.y)
                {   //Debug.Log("Olhou pra Esquerda");

                    currentRotation = Mathf.MoveTowards(currentRotation, 0.0f, Time.deltaTime * 1.5f);
                    stateMachine.Animator.SetFloat("ForwardRotation", currentRotation);
                }
                else if (lookDirectionX == inputDirection.y)
                {
                    currentRotation = Mathf.MoveTowards(currentRotation, 0.5f, Time.deltaTime);
                    stateMachine.Animator.SetFloat("ForwardRotation", currentRotation);
                }
                else //Debug.Log("Olhou pra Direita");
                {
                    currentRotation = Mathf.MoveTowards(currentRotation, 1.0f, Time.deltaTime * 1.5f);
                    stateMachine.Animator.SetFloat("ForwardRotation", currentRotation);
                }
            }
            else
            {
                inputDirection = stateMachine.Orientation.forward * verticalInput + stateMachine.Orientation.right * horizontalInput;
                /* Atirar apenas quando a arma estiver voltada para a frente. (Em Processo)
                if (stateMachine._fireMode && lookDirectionX == inputDirection.y)
                {
                    currentRotation = Mathf.MoveTowards(currentRotation, 0.5f, Time.deltaTime * 3.0f);
                    stateMachine.Animator.SetFloat("ForwardRotation", currentRotation);
                    stateMachine._forward = true;
                }
                else
                {
                    stateMachine._forward = false;
                }*/
            }
            stateMachine.PlayerLookInput = stateMachine.Orientation.forward;
            stateMachine._playerMoveInput = inputDirection;
            return inputDirection;
        }

        protected void OnTriggerEnter(Collider collider)
        {

        }

        /// <summary>
        /// MET�DO QUE ROTACIONAR O PLAYER DE FORMA INDEPENDENTE DA C�MERA
        /// </summary>
        public void PlayerLook()
        {
            // PASSO 2 - ROTACIONAR O MODELO DO PLAYER EM RELA��O A C�MERA DE FORMA LIVRE (PLAYERMODEL)
            Vector3 inputDir = LookForward();

            // 3-TESTAR SE EXISTE ENTRADA DO JOGADOR PARA EXECUTAR A ROTA��O DO PLAYER
            // OBS.: NECESS�RIO PARA QUE A CAM�RA N�O ROTACIONE O PLAYER QUANDO ESTIVER PARADO

            if (inputDir != Vector3.zero)
            {
                // 4-PLICAR MUDAN�A DE DIRE��O PARA A FRENTE DO PERSONAGEM PARA A DIRE��O DE ENTRADA DA CAMERA DE FORMA SUAVE USANDO A VELOCIDADE DE GIRO(TURNSPEED)
                stateMachine.PlayerObj.forward = Vector3.Slerp(stateMachine.PlayerObj.forward, inputDir.normalized, Time.deltaTime * stateMachine._turnSpeed);
            }

        }

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------//
        //MET�DOS DE INCLINA��O DO SOLO

        protected bool OnSlope()
        {
            float angle = Vector3.Angle(Vector3.up, stateMachine._slopeHit.normal);

            if (Physics.Raycast(stateMachine.PlayerRigidbody.transform.position, Vector3.down, out stateMachine._slopeHit, stateMachine.CapsuleCollider.height / 2 + 0.8f))
            {
                stateMachine._angle = angle;
                //return angle < stateMachine._maxSlopeAngle && angle != 0;
                return angle != 0;
            }
            return false;
        }

        protected Vector3 GetSlopeMoveDirection()
        {
            return Vector3.ProjectOnPlane(LookForward(), stateMachine._slopeHit.normal).normalized;
        }

        protected Vector3 PlayerSlope()
        {
            Vector3 calculatePlayerMovement = stateMachine._playerMoveInput;
            return calculatePlayerMovement;
        }

        /// <summary>
        /// MET�DO QUE DETERMINA A VELOCIDADE DAS ANIMA��ES DO PLAYER E RETORNA O VALOR PARA SER UTILIZADA NO CALCULO DE MOVIMENTO DO PLAYERMOVE()
        /// </summary>
        /// <returns>float(currentVelocity);</returns>
        protected float PlayerMovementVelocity()
        {
            float currentVelocityAnimatorZ = stateMachine.Animator.GetFloat("EixoZ");

            float stopVelocity = 0.0f;
            float walkVelocity = stateMachine._velocityWalk;
            float jogVelocity = stateMachine._velocityJog;
            float dashVelocity = stateMachine._velocityDash;
            float boostVelocity = stateMachine._velocityBoost;
            //---------------------------------------------------------------------------------------------------------------

            float velocityAnimator;
            float multiplier = 2.0f;
            //---------------------------------------------------------------------------------------------------------------
            if (_movePressed && !stateMachine._playerFlying)
            { // Walk
                if (stateMachine.Input.RunIsPressed)
                { // Boost
                    _runIsPressed = true;
                    //---------------------------------------------------------------------------------------------------------------
                    if (stateMachine.Input.Mouse2IsPressed)
                    { // Dash
                        _mouse2IsPressed = true;
                        stateMachine._turnSpeed = 8f;
                        velocityAnimator = Mathf.MoveTowards(currentVelocityAnimatorZ, boostVelocity, Time.deltaTime * 1.5f);
                    }
                    else// if (!stateMachine.Input.DashIsPressed)
                    {
                        _mouse2IsPressed = false;
                        stateMachine._turnSpeed = 5f;
                        velocityAnimator = Mathf.MoveTowards(currentVelocityAnimatorZ, dashVelocity, Time.deltaTime * 1.5f);
                    }
                }
                else// if (!stateMachine.Input.RunIsPressed)
                {
                    _runIsPressed = false;
                    _mouse2IsPressed = false;
                    //---------------------------------------------------------------------------------------------------------------
                    if (stateMachine.Input.WalkIsPressed)
                    { // Dash
                        _walkIsPressed = true;
                        velocityAnimator = Mathf.MoveTowards(currentVelocityAnimatorZ, walkVelocity, Time.deltaTime * 1.5f);
                    }
                    else// if (!stateMachine.Input.WalkIsPressed)
                    {
                        _walkIsPressed = false;

                        velocityAnimator = Mathf.MoveTowards(currentVelocityAnimatorZ, jogVelocity, Time.deltaTime * 1.5f);
                    }
                }
            }
            else if (stateMachine._playerFlying && _movePressed)
            { // Se Flying e Movendo => Gerencia Velocidade de Anima��o de Voo
                stateMachine._turnSpeed = 10f;
                velocityAnimator = Mathf.MoveTowards(currentVelocityAnimatorZ, 0.5f, Time.deltaTime * 1.0f);
                if (stateMachine.Input.Mouse2IsPressed && stateMachine._FlyBoost)
                {   // Dash Fly
                    velocityAnimator = Mathf.MoveTowards(currentVelocityAnimatorZ, 2.0f, Time.deltaTime * 1.5f);
                }
                else
                {
                    velocityAnimator = Mathf.MoveTowards(currentVelocityAnimatorZ, 0.5f, Time.deltaTime * 3.0f);
                }
            }
            else if (stateMachine._playerFlying && !_movePressed)
            { // Se Flying e N�o Movendo => Gerencia Velocidade de Anima��o de Voo
                stateMachine._turnSpeed = 5f;
                if (currentVelocityAnimatorZ > 1.5f)
                {
                    velocityAnimator = 0.5f;
                }
                else
                {
                    velocityAnimator = Mathf.MoveTowards(currentVelocityAnimatorZ, stopVelocity, Time.deltaTime * 2.0f);
                }
            }
            else
            { // Stopped
                stateMachine._turnSpeed = 5f;
                velocityAnimator = Mathf.MoveTowards(currentVelocityAnimatorZ, stopVelocity, Time.deltaTime * 3.0f);
            }
            //---------------------------------------------------------------------------------------------------------------
            stateMachine.Animator.SetFloat("EixoZ", velocityAnimator);//Z recebe Y
            stateMachine._currentVelocityAnimatorZ = velocityAnimator;
            stateMachine._velocityMultiple = currentVelocityAnimatorZ * multiplier;
            currentVelocityAnimatorZ *= (stateMachine.PlayerRigidbody.mass * stateMachine._movementMultiplier);
            return currentVelocityAnimatorZ;
        }

        /// <summary>
        /// MET�DO QUE MOVE O PLAYER NOS EIXOS X Y(Gravidade) Z (MET�DO QUE CALCULA OS VALORES DE MOVIMENTA��O PARA O PLAYER)
        /// </summary>
        protected Vector3 PlayerMove()
        {
            float velocityAnimator = stateMachine.Animator.GetFloat("EixoZ");
            float newVelocity = PlayerMovementVelocity();
            float gravityMovement = PlayerFallGravity();
            float jumpingForce = stateMachine._calculateJumpInput;
            Vector3 moveDirection = LookForward();
            stateMachine._slopeDirection = LookForward();
            //---------------------------------------------------------------------------------------------------------------
            velocityAnimator = Mathf.SmoothStep(velocityAnimator, newVelocity, Time.deltaTime * 25f);

            if (!stateMachine._playerFall)//(PlayerGroundCheck())
            {
                TouchGround();
                if (!OnSlope())
                {
                    stateMachine._onSlope = false;
                    moveDirection = (new Vector3(Mathf.SmoothStep(moveDirection.normalized.x * velocityAnimator, newVelocity, Time.deltaTime),
                                                 gravityMovement,//(Gravidade)
                                                 Mathf.SmoothStep(moveDirection.normalized.z * velocityAnimator, newVelocity, Time.deltaTime)));
                }
                else
                {
                    stateMachine._onSlope = true;
                    moveDirection = (new Vector3(Mathf.SmoothStep(GetSlopeMoveDirection().x * velocityAnimator, GetSlopeMoveDirection().x * newVelocity, Time.deltaTime),
                                                 GetSlopeMoveDirection().y * velocityAnimator,//(Gravidade)
                                                 Mathf.SmoothStep(GetSlopeMoveDirection().z * velocityAnimator, GetSlopeMoveDirection().z * newVelocity, Time.deltaTime)));
                }
            }
            else if (stateMachine._FlyBoost)
            {
                moveDirection = (new Vector3(Mathf.SmoothStep(GetSlopeMoveDirection().x * velocityAnimator, GetSlopeMoveDirection().x * newVelocity, Time.deltaTime),
                                                 GetSlopeMoveDirection().y * velocityAnimator,//(Gravidade)
                                                 Mathf.SmoothStep(GetSlopeMoveDirection().z * velocityAnimator, GetSlopeMoveDirection().z * newVelocity, Time.deltaTime)));
            }
            else
            {
                moveDirection = (new Vector3(Mathf.SmoothStep(moveDirection.normalized.x * velocityAnimator, newVelocity, Time.deltaTime),
                                             gravityMovement * stateMachine.PlayerRigidbody.mass,//(Gravidade)
                                             Mathf.SmoothStep(moveDirection.normalized.z * velocityAnimator, newVelocity, Time.deltaTime)));
            }
#if UNITY_EDITOR
            Debug.DrawRay(stateMachine.PlayerRigidbody.position, moveDirection, Color.blue);
#endif
            //---------------------------------------------------------------------------------------------------------------
            float baseCounter = 0.05f;
            if (stateMachine._playerIsGrounded && !stateMachine._touchGround)
            {
                baseCounter -= Time.fixedDeltaTime;
                stateMachine.PlayerRigidbody.AddForce(0.0f, -50f, 0.0f, ForceMode.Impulse);
                if (baseCounter < 0.0f)
                {
                    stateMachine._playerBaseGrounded = true;
                    baseCounter = 0.05f;
                }
            }
            else if (stateMachine._playerIsGrounded && stateMachine._touchGround)
            {
                stateMachine._playerBaseGrounded = false;
                baseCounter = 0.05f;
            }
            stateMachine._baseCounter = baseCounter;
            stateMachine._playerForce = moveDirection;
            stateMachine.PlayerRigidbody.AddForce(moveDirection.x, moveDirection.y, moveDirection.z, ForceMode.Force);
            return moveDirection;
        }

        /// <summary>
        /// MET�DO QUE MOVE O PLAYER NOS EIXOS X Y(Gravidade) Z (MET�DO QUE CALCULA OS VALORES DE MOVIMENTA��O PARA O PLAYER)
        /// </summary>
        protected void PlayerAimMove()
        {
            float moveDirectionX = stateMachine.Input.MoveInput.x;
            float moveDirectionZ = stateMachine.Input.MoveInput.y;

            float gravityMovement = PlayerFallGravity();
            float jumpingForce = stateMachine._calculateJumpInput;
            stateMachine._slopeDirection = LookForward();

            float velocityAnimator = 200;

            float velocityAnimatorZ = stateMachine.Animator.GetFloat("EixoZ");
            float velocityAnimatorX = stateMachine.Animator.GetFloat("EixoX");
            float newVelocity = PlayerMovementVelocity();

            float stopVelocity = 0.0f;

            int multiplier = 100000;

            float horizontalInput = stateMachine.Input.MoveInput.x;
            float verticalInput = stateMachine.Input.MoveInput.y;

            Vector3 moveDirection;
            //---------------------------------------------------------------------------------------------------------------

            velocityAnimator = Mathf.SmoothStep(velocityAnimator, newVelocity, Time.deltaTime * 25f);

            TouchGround();
            velocityAnimatorX = Mathf.MoveTowards(velocityAnimatorX, 0.5f, Time.deltaTime * 1.5f);
            velocityAnimatorZ = Mathf.MoveTowards(velocityAnimatorZ, 0.5f, Time.deltaTime * 1.5f);
            if (!OnSlope() && !_runIsPressed && (horizontalInput != stopVelocity || verticalInput != stopVelocity))
            {
                stateMachine._onSlope = false;
                moveDirection = stateMachine.PlayerRigidbody.transform.TransformDirection(new Vector3(horizontalInput, PlayerFallGravity(), verticalInput).normalized * Time.deltaTime * 50);
                stateMachine.PlayerRigidbody.AddForce(moveDirection.x * multiplier, moveDirection.y, moveDirection.z * multiplier, ForceMode.Force);
            }
            else
            {
                stateMachine._onSlope = true;
                moveDirection = stateMachine.PlayerRigidbody.transform.TransformDirection(new Vector3(horizontalInput, GetSlopeMoveDirection().y, verticalInput).normalized * Time.deltaTime * 50);
                stateMachine.PlayerRigidbody.AddForce(moveDirection.x * 1000, moveDirection.y * 1000, moveDirection.z * 1000, ForceMode.Force);
            }
            stateMachine._playerForce = moveDirection;

            /*
             float moveDirectionX = stateMachine.Input.MoveInput.x;
            float moveDirectionZ = stateMachine.Input.MoveInput.y;

            float gravityMovement = PlayerFallGravity();
            float jumpingForce = stateMachine._calculateJumpInput;
            stateMachine._slopeDirection = LookForward();

            float velocityAnimator = 200;

            float velocityAnimatorZ = stateMachine.Animator.GetFloat("EixoZ");
            float velocityAnimatorX = stateMachine.Animator.GetFloat("EixoX");
            float newVelocity = PlayerMovementVelocity();

            float stopVelocity = 0.0f;
            float walkVelocity = stateMachine._velocityWalk;
            float jogVelocity = stateMachine._velocityJog;
            float dashVelocity = stateMachine._velocityDash;
            float boostVelocity = stateMachine._velocityBoost;

            int multiplier = 100000;

            float horizontalInput = stateMachine.Input.MoveInput.x;
            float verticalInput = stateMachine.Input.MoveInput.y;

            Vector3 moveDirection;

            stateMachine._velocityMultiple = moveDirectionX * multiplier;
            stateMachine._velocityMultiple = moveDirectionZ * multiplier;
            moveDirectionX *= (stateMachine.PlayerRigidbody.mass * stateMachine._movementMultiplier);
            moveDirectionZ *= (stateMachine.PlayerRigidbody.mass * stateMachine._movementMultiplier);
            //---------------------------------------------------------------------------------------------------------------

            velocityAnimator = Mathf.SmoothStep(velocityAnimator, newVelocity, Time.deltaTime * 25f);

            TouchGround();
            velocityAnimatorX = Mathf.MoveTowards(velocityAnimatorX, 0.5f, Time.deltaTime * 1.5f);
            velocityAnimatorZ = Mathf.MoveTowards(velocityAnimatorZ, 0.5f, Time.deltaTime * 1.5f);
            if (!OnSlope() && !stateMachine._runIsPressed && (horizontalInput != stopVelocity || verticalInput != 0.0f))
                {
                    stateMachine._onSlope = false;
                    moveDirection = stateMachine.PlayerRigidbody.transform.TransformDirection(new Vector3(horizontalInput, PlayerFallGravity(), verticalInput).normalized * Time.deltaTime * 50);
                    stateMachine.PlayerRigidbody.AddForce(moveDirection.x * multiplier, moveDirection.y, moveDirection.z * multiplier, ForceMode.Force);
                }
                else
                {
                    stateMachine._onSlope = true;
                    moveDirection = stateMachine.PlayerRigidbody.transform.TransformDirection(new Vector3(horizontalInput, GetSlopeMoveDirection().y, verticalInput).normalized * Time.deltaTime * 50);
                    stateMachine.PlayerRigidbody.AddForce(moveDirection.x * GetSlopeMoveDirection().y * 10000, GetSlopeMoveDirection().y, moveDirection.z * GetSlopeMoveDirection().y * 10000, ForceMode.Force);
                    /*
                    stateMachine._onSlope = true;
                    moveDirection = stateMachine.PlayerRigidbody.transform.TransformDirection(new Vector3(GetSlopeMoveDirection().y * velocityAnimatorX, GetSlopeMoveDirection().y, GetSlopeMoveDirection().y * velocityAnimatorZ).normalized * Time.deltaTime * 50);
                    stateMachine.PlayerRigidbody.AddForce(moveDirection, ForceMode.Force);
            }*/

            TouchGround();
            //---------------------------------------------------------------------------------------------------------------
#if UNITY_EDITOR
            Debug.DrawRay(stateMachine.PlayerRigidbody.position, stateMachine._playerForce, Color.blue);
#endif
            stateMachine.Animator.SetFloat("EixoZ", moveDirectionZ);
            stateMachine.Animator.SetFloat("EixoX", moveDirectionX);

            //---------------------------------------------------------------------------------------------------------------
        }

        protected void LevelSlope()
        {
            if (OnSlope())
            {
                if (stateMachine._angle == 0.0f)
                {
                    stateMachine._bufferCheckDistance = 0.01f;
                    //stateMachine._aproximateDistance = 0.8f;
                    if (stateMachine._playerFall) { stateMachine.SwitchState(new FallState(stateMachine)); }
                }
                else if (stateMachine._angle <= 25f)
                {
                    stateMachine._bufferCheckDistance = 0.01f;
                    //stateMachine._aproximateDistance = 0.2f;
                    if (stateMachine._playerFall) { PlayerFallGravity(); }
                }
                else if (stateMachine._angle >= 40f) // PERFEITO
                {
                    stateMachine._bufferCheckDistance = 0.05f;
                    //stateMachine._aproximateDistance = 0.15f;
                    //PlayerFallGravity();
                    if (stateMachine._playerFall) { stateMachine.SwitchState(new FallState(stateMachine)); }
                }
                else if (stateMachine._angle >= 50.0f) // PERFEITO
                {
                    stateMachine._bufferCheckDistance = 0.05f;
                    //stateMachine._aproximateDistance = 3.0f;
                    //PlayerFallGravity();
                    if (stateMachine._playerFall) { stateMachine.SwitchState(new FallState(stateMachine)); }
                }
            }
            else
            {
                stateMachine._bufferCheckDistance = 0.01f;
                //stateMachine._aproximateDistance = 0.8f;
                if (stateMachine._playerFall) { stateMachine.SwitchState(new FallState(stateMachine)); }
            }
            /*
            else if (stateMachine._angle != 0.0f)
            {
                stateMachine._bufferCheckDistance = 0.01f;
                stateMachine._aproximateDistance = 0.8f;
                if (stateMachine._playerFall) { stateMachine.SwitchState(new FallState(stateMachine)); }
            }*/
        }

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------//
        //MET�DOS DE MOVIMENTO VOANDO

        protected float PlayerFly()
        {
            float calculateFlyInput = stateMachine.Input.MoveInput.y;

            if (stateMachine._playerIsGrounded && !stateMachine._playerFlying)
            {
                Debug.Log("Voou");
                calculateFlyInput = stateMachine._initialJumpForce;
            }
            if (stateMachine._playerFlying && _jumpIsPressed)
            {
                Debug.Log("Voou Subindo");
                calculateFlyInput = stateMachine._initialJumpForce * 5;
            }
            if (stateMachine._playerFlying && _runIsPressed)
            {
                Debug.Log("Voou Descendo");
                calculateFlyInput = -stateMachine._initialJumpForce * 5;
            }
            stateMachine._calculateJumpInput = calculateFlyInput;
            return calculateFlyInput;
        }

        protected bool FlyBoostCounter()
        {
            bool FlyBoostActive;
            if (stateMachine._playerFlying && stateMachine._FlyBoost && _mouse2IsPressed)
            {
                Debug.Log("Contador");
                stateMachine._flyTimeCounter -= Time.fixedDeltaTime;
                FlyBoostActive = true;
            }
            else
            {
                Debug.Log("Reseta Contador");
                stateMachine._flyTimeCounter = stateMachine._flyTime;
                FlyBoostActive = false;
            }
            return FlyBoostActive;
        }

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------//
        //MET�DOS DE MOVIMENTO PULANDO E CAINDO

        /// <summary>
        /// MET�DO CHECA O CH�O
        /// </summary>
        /// <returns>isGrounded</returns>
        protected bool PlayerGroundCheck()
        {
            bool isGrounded;
            float sphereCastRadius = stateMachine.CapsuleCollider.radius * stateMachine._groundCheckRadiusMultiplier;
            stateMachine._groundCheckDistanceTolerance = stateMachine.CapsuleCollider.height / 2 + stateMachine._bufferCheckDistance;
            if (Physics.SphereCast(stateMachine.PlayerRigidbody.position, sphereCastRadius, Vector3.down, out stateMachine._groundCheckHit, stateMachine._groundCheckDistanceTolerance))
            {
                isGrounded = true;
                stateMachine._playerIsGrounded = true;
                stateMachine._bufferCheckDistance = 0.01f;
                return isGrounded;
            }
            else
            {
                if (stateMachine._playerJumping)
                {
                    isGrounded = false;
                    stateMachine._playerIsGrounded = false;
                    stateMachine._playerFall = false;
                    return isGrounded;
                }
                else
                {
                    isGrounded = false;
                    stateMachine._playerIsGrounded = false;
                    stateMachine._bufferCheckDistance = 0.1f;
                    return isGrounded;
                }
            }
        }

        protected void TouchGround()
        {
            if (stateMachine._onSlope)
                stateMachine._checkTouchGround = 0.12f;
            else
                stateMachine._checkTouchGround = 0.001f;

            stateMachine._touchGroundDistance = stateMachine.CapsuleCollider.height / 2 + stateMachine._checkTouchGround;

            if (Physics.Raycast(stateMachine.Player.position, Vector3.down, stateMachine._touchGroundDistance))
                stateMachine._touchGround = true;
            else
                stateMachine._touchGround = false;
        }

        protected void SetCoyoteTimeCounter()
        {
            if (stateMachine._playerIsGrounded)
                stateMachine._coyoteTimeCounter = stateMachine._coyoteTime;
            else
                stateMachine._coyoteTimeCounter -= Time.fixedDeltaTime;
        }

        protected void SlideMovement()
        {
            if (stateMachine._slideTimer <= stateMachine._maxSlideTime)
            {
                if (stateMachine.Input.Mouse2IsPressed && stateMachine.Input.JumpIsPressed)
                {
                    if (stateMachine._slideTimer <= stateMachine._maxSlideTime && !stateMachine._slided)
                    {
                        stateMachine._slide = true;
                    }
                    else
                    {
                        stateMachine._slide = false;
                    }
                }
            }
            if (stateMachine._slideTimer > 0.0f)
            {
                stateMachine._slideTimer -= 0.1f * Time.deltaTime * stateMachine._slideRechargerTime;
                if (stateMachine._slideTimer < 0.0f)
                {
                    stateMachine._slideTimer = 0.0f;
                }
            }
        }

        /// <summary>
        /// MET�DO APLICA A GRAVIDADE
        /// </summary>
        protected float PlayerFallGravity()
        {
            float gravity = stateMachine._gravityFallMin;
            PlayerGroundCheck();

            if (stateMachine._playerIsGrounded)
            {
                stateMachine._gravityFallCurrent = gravity; //RESET
                stateMachine._playerFall = false;
            }
            else if (stateMachine._fallen && stateMachine._playerIsGrounded)
            {
                gravity = stateMachine._gravity;
                stateMachine._playerFall = false;
            }
            else if (stateMachine._playerFlying || stateMachine._FlyBoost)
            {
                stateMachine._gravityFallCurrent = gravity; //RESET
                stateMachine._playerFall = false;
            }
            else
            {
                stateMachine._gravityFallCurrent += stateMachine._gravityFallIncrementAmount;
                gravity = stateMachine._gravityFallCurrent;
                stateMachine._playerFall = true;
            }

            stateMachine._currentGravity = gravity;
            return gravity;
        }

        protected void GroundCounter()
        {
            if (stateMachine._playerIsGrounded && (stateMachine._fallen || stateMachine._Break))
            {
                stateMachine._baseCounter -= Time.fixedDeltaTime;
                if (stateMachine._baseCounter < 0.0f)
                {
                    ChangeAnimatorState("Andando", 15f);
                    stateMachine._Break = false;
                    stateMachine._fallen = false;
                }
            }
            else
                stateMachine._baseCounter = 0.1f;
        }

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------//
        //MET�DOS DE TRANSI��ES DE ESTADOS DO ANIMADOR COM TEMPOS PR�-DEFINIDOS

        protected void ChangeAnimatorState(string newState, float timeTransition)
        { stateMachine.Animator.CrossFadeInFixedTime(newState, timeTransition); }

        protected void ChangeAnimationState(int animationlayer, string newState, float timeTransition)
        { stateMachine.Animator.CrossFadeInFixedTime(newState, timeTransition, animationlayer); }

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------//
        //MET�DOS GEN�RICOS (EXPERIMENTAL)

        protected bool PowerCount(float MaxTimer, float Timer, float Count, bool Key)
        {
            float maxTimer = MaxTimer;
            float timer = Timer;
            float count = Count;
            bool key = Key;

            timer += count * Time.deltaTime * count;

            if (key && timer <= maxTimer)
                return true;
            else if (timer < 0.0f)
            {
                timer -= count * Time.deltaTime * count / 2;
                if (timer == 0.0f)
                {
                    return false;
                }
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
