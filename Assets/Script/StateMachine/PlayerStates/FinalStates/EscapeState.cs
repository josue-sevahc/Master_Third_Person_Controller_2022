using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MasterController.FSM.PlayerFSM
{
    public class EscapeState : PlayerBaseState
    {
        private enum EscapeTransition
        {
            None,
            Fall,
            Move
        }

        public EscapeState(PlayerStateMachine stateMachine) : base(stateMachine)
        {
        }

        public override void EnterState()
        {
            stateMachine.Input.JumpEvent += OnJumpPressed;
            ChangeAnimatorState("EscapeIdle", 0.15f);
        }

        private void OnJumpPressed()
        {

        }

        public override void UpdateLogic(float deltaTime)
        {
            //---------------------------------------------------------------------------------------------------------------
            //METÓDO DE ENTRADA
            GetMoveInput();
            AdvancedPlayerInput();
        }

        public override void UpdatePhysics(float deltaTime)
        {
            //---------------------------------------------------------------------------------------------------------------
            //METÓDO QUE ROTACIONA O PLAYER
            PlayerLook();

            //---------------------------------------------------------------------------------------------------------------
            //METÓDO QUE MOVIMENTA O PLAYER

            PlayerGroundCheck();
            PlayerFallGravity();
            SetJumpBufferTimeCounter();

            _jumpIsPressed = stateMachine.Input.Mouse2IsPressed;

            if (_jumpIsPressed)
            {
                JumpCounter();
                float jumpInput = PlayerJump(out EscapeTransition transition);
                if (transition == EscapeTransition.Fall)
                {
                    stateMachine.SwitchState(new FallState(stateMachine));
                    return;
                }

                if (transition == EscapeTransition.Move)
                {
                    ChangeAnimatorState("Andando", 0.15f);
                    stateMachine.SwitchState(new MoveState(stateMachine));
                    return;
                }

                StartScape(jumpInput);
            }
            else
            {
                ChangeAnimatorState("Andando", 0.15f);
                stateMachine.SwitchState(new MoveState(stateMachine));
                return;
            }
        }

        public override void ExitState()
        {
            stateMachine.Input.JumpEvent -= OnJumpPressed;
        }

        public void StartScape(float jumpInput)
        {
            Vector3 EscapeDirection;
            if (!stateMachine._aimMode)
            {
                ChangeAnimatorState("JumpUp", 0.15f);
                EscapeDirection = new Vector3(LookForward().normalized.x * PlayerMovementVelocity() / 20, jumpInput, LookForward().normalized.z * PlayerMovementVelocity() / 20);
                stateMachine.PlayerRigidbody.AddForce(EscapeDirection, ForceMode.Impulse);
            }
            else
            {
                PlayerAimMove();
                EscapeDirection = stateMachine._playerForce;
                EscapeDirection = new Vector3(EscapeDirection.normalized.x * 70000, jumpInput, EscapeDirection.normalized.z * 70000);
                stateMachine.PlayerRigidbody.AddForce(EscapeDirection, ForceMode.Impulse);
            }
            // * PlayerMovementVelocity() stateMachine._jumpForce = jumpDirection;
            //Vector3 jumpDirection = new Vector3(LookForward().x * PlayerMovementVelocity() / 10, PlayerJump(), LookForward().z * PlayerMovementVelocity() / 10);// * PlayerMovementVelocity() stateMachine._jumpForce = jumpDirection;

        }
        private float PlayerJump(out EscapeTransition transition)
        {
            transition = EscapeTransition.None;
            SetJumpTimeCounter();

            float calculateJumpInput = stateMachine.Input.MoveInput.y;

            if (stateMachine._playerIsGrounded && stateMachine._aimMode && stateMachine._jumpPressedBufferCounter > 0.0f)
            {
                //Debug.Log("Pulou");
                stateMachine._playerJumping = true;
                calculateJumpInput = stateMachine._continuousJumpMultiplier;
                stateMachine._coyoteTimeCounter = 0.0f;
                //stateMachine._jumpPressedBufferCounter = 0.0f;
            }
            else if (stateMachine._playerIsGrounded && stateMachine._aimMode && stateMachine._jumpPressedBufferCounter < 0.0f) // && !stateMachine._jumpIsPressed
            {
                //Debug.Log("Pulou");
                stateMachine._playerJumping = false;
                calculateJumpInput = stateMachine._continuousJumpMultiplier;
                stateMachine._coyoteTimeCounter = 0.0f;
            }
            else if (stateMachine._playerJumping && _jumpIsPressed && !stateMachine._playerIsGrounded && stateMachine._jumpTimeCounter > 0.0f)
            {
                //Debug.Log("Subindo");
                stateMachine._jumpWasPressedLastTime = stateMachine._playerJumping;
                calculateJumpInput = stateMachine._initialJumpForce * stateMachine._continuousJumpMultiplier;
            }
            else if (_jumpIsPressed && stateMachine._jumpTimeCounter <= 0.0f && stateMachine._playerJumping)
            {
                //Debug.Log("Acabou Pulo");
                calculateJumpInput = 0.0f;
                transition = EscapeTransition.Fall;
            }
            else if (!_jumpIsPressed && stateMachine._jumpTimeCounter <= 0.0f)
            {
                //Debug.Log("Desceu");
                calculateJumpInput = 0.0f;
                stateMachine._playerJumping = false;
                transition = EscapeTransition.Fall;
            }
            else if (stateMachine._playerIsGrounded && !_jumpIsPressed)
            {
                //Debug.Log("Caiu");
                stateMachine._playerJumping = false;
                calculateJumpInput = 0.0f;
                transition = EscapeTransition.Move;
            }

            /*
            if (stateMachine._playerIsGrounded && !stateMachine._playerJumping) // && stateMachine._coyoteTimeCounter > 0.0f
            {
                Debug.Log("Pulou");
                stateMachine._playerJumping = true;
                calculateJumpInput = stateMachine._initialJumpForce;
                //stateMachine._jumpPressedBufferCounter = 0.0f;
                //stateMachine._coyoteTimeCounter = 0.0f;
            }
            else if (stateMachine._jumpIsPressed && stateMachine._playerJumping && !stateMachine._playerIsGrounded && stateMachine._jumpTimeCounter > 0.0f)
            {
                Debug.Log("Subindo");
                calculateJumpInput = stateMachine._initialJumpForce * stateMachine._continuousJumpMultiplier;
            }
            else if (stateMachine._playerJumping && stateMachine._playerIsGrounded)
            {
                Debug.Log("Desceu");
                stateMachine._playerJumping = false;
                //ChangeAnimatorState15("Andando");
                //stateMachine.SwitchState(new MoveState(stateMachine));
            }*/
            //stateMachine._calculateJumpInput = calculateJumpInput;
            //return calculateJumpInput;
            /*
            else if (!stateMachine._jumpIsPressed && !stateMachine._playerJumping)
            {
                stateMachine._playerJumping = false;
                stateMachine.SwitchState(new MoveState(stateMachine));
            }*/
            /*
            else if (stateMachine._playerJumping && stateMachine._jumpIsPressed && jumpCounter > 0)
            {
                Debug.Log("Pulo Duplo");
                calculateJumpInput = stateMachine._initialJumpForce;
            }*/
            stateMachine._calculateJumpInput = calculateJumpInput;
            return calculateJumpInput;
        }

        protected void SetJumpTimeCounter()
        {
            if (stateMachine._playerJumping && !stateMachine._playerIsGrounded)
            {
                stateMachine._jumpTimeCounter -= Time.fixedDeltaTime;

            }
            else
            {
                stateMachine._jumpTimeCounter = stateMachine._jumpTime;
            }
        }

        private void SetJumpBufferTimeCounter()
        {
            if (!stateMachine._jumpWasPressedLastTime && stateMachine.Input.JumpIsPressed)
            {
                stateMachine._jumpPressedBufferCounter = stateMachine._jumpPressedBuffer;
            }
            else if (stateMachine._jumpPressedBufferCounter > 0.0f)
            {
                stateMachine._jumpPressedBufferCounter -= Time.fixedDeltaTime;
            }
            stateMachine._jumpWasPressedLastTime = stateMachine.Input.JumpIsPressed;
        }

        private int JumpCounter()
        {
            int jumpCounter = 0;
            if (_jumpIsPressed && !stateMachine._playerIsGrounded)
            {
                jumpCounter += 1;
            }
            else if (_jumpIsPressed && stateMachine._playerIsGrounded)
            {
                jumpCounter = 0;
            }
            stateMachine._JumpCounter = jumpCounter;
            return jumpCounter;
        }

        private float JumpMovement()
        {
            float calculateJumpForce = stateMachine._calculateJumpInput;
            if (stateMachine.Input.JumpIsPressed)
            {
                _jumpIsPressed = true;
                return calculateJumpForce;
            }
            else
            {
                _jumpIsPressed = false;
                return calculateJumpForce;
            }
        }
    }
}
