using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MasterController.FSM.PlayerFSM
{
    public class JumpState : PlayerBaseState
    {
        public JumpState(PlayerStateMachine stateMachine) : base(stateMachine) { }

        public override void EnterState()
        {
            ChangeAnimatorState("StartJump", 0.30f);
        }

        public override void UpdateLogic(float deltaTime)
        {
            //---------------------------------------------------------------------------------------------------------------
            //MET�DO DE ENTRADA
            GetMoveInput();
            AdvancedPlayerInput();

            Debug.Log("Enter Jump State: UpdateState");
        }

        public override void UpdatePhysics(float deltaTime)
        {
            //---------------------------------------------------------------------------------------------------------------
            //MET�DO QUE ROTACIONA O PLAYER
            PlayerLook();

            //---------------------------------------------------------------------------------------------------------------
            //MET�DO QUE MOVIMENTA O PLAYER

            PlayerGroundCheck();
            ChangeRigWeight();

            SetJumpBufferTimeCounter();

            if (stateMachine.Input.JumpIsPressed)
            {
                _jumpIsPressed = true;
                JumpCounter();
                PlayerJump();
            }
            else
            {
                _jumpIsPressed = false;
            }

            if (stateMachine._playerJumping)
            {
                StartJump();
            }
            else
            {
                ChangeAnimatorState("Andando", 0.15f);
                stateMachine.SwitchState(new MoveState(stateMachine));
            }

            if (stateMachine._aimMode && !stateMachine._playerJumping)
            {
                ChangeAnimatorState("GirarMirando", 0.15f);
                stateMachine.SwitchState(new AimState(stateMachine));
            }
        }

        public override void ExitState()
        {

        }

        public void StartJump()
        {
            Vector3 jumpDirection;
            if (!stateMachine._aimMode)
            {
                ChangeAnimatorState("JumpUp", 0.15f);
                jumpDirection = new Vector3(LookForward().normalized.x * PlayerMovementVelocity() / 30, PlayerJump(), LookForward().normalized.z * PlayerMovementVelocity() / 30);
                stateMachine.PlayerRigidbody.AddForce(jumpDirection, ForceMode.Impulse);
            }
            else
            {
                PlayerAimMove();
                jumpDirection = stateMachine._playerForce;
                jumpDirection = new Vector3(jumpDirection.normalized.x * 70000, PlayerJump(), jumpDirection.normalized.z * 70000);
                stateMachine.PlayerRigidbody.AddForce(jumpDirection, ForceMode.Impulse);
            }
            // * PlayerMovementVelocity() stateMachine._jumpForce = jumpDirection;
            //Vector3 jumpDirection = new Vector3(LookForward().x * PlayerMovementVelocity() / 10, PlayerJump(), LookForward().z * PlayerMovementVelocity() / 10);// * PlayerMovementVelocity() stateMachine._jumpForce = jumpDirection;

        }
        public float PlayerJump()
        {
            SetJumpTimeCounter();
            SetCoyoteTimeCounter();

            float calculateJumpInput = stateMachine.Input.MoveInput.y;

            if (stateMachine._playerIsGrounded && stateMachine._coyoteTimeCounter > 0.0f)
            {
                //Debug.Log("Pulou");
                stateMachine._playerJumping = true;
                calculateJumpInput = stateMachine._initialJumpForce;
                stateMachine._coyoteTimeCounter = 0.0f;
            }
            else if (!stateMachine._playerIsGrounded && stateMachine._coyoteTimeCounter > 0.0f && stateMachine._playerFall)
            {
                //Debug.Log("Pulou");
                stateMachine._playerJumping = true;
                calculateJumpInput = stateMachine._initialJumpForce;
                stateMachine._coyoteTimeCounter = 0.0f;
            }/*
            else if (stateMachine._playerJumping && stateMachine._jumpIsPressed && !stateMachine._playerIsGrounded && stateMachine._jumpTimeCounter > 0.0f)
            {
                //Debug.Log("Subindo");
                stateMachine._jumpWasPressedLastTime = stateMachine._playerJumping;
                calculateJumpInput = stateMachine._initialJumpForce * stateMachine._continuousJumpMultiplier;
            }*/
            else if (_jumpIsPressed && stateMachine._jumpTimeCounter <= 0.0f && stateMachine._playerJumping)
            {
                Debug.Log("Acabou Pulo");
                calculateJumpInput = 0.0f;
                stateMachine._playerFall = true;
                stateMachine.SwitchState(new FallState(stateMachine));
            }
            else if (!_jumpIsPressed && stateMachine._jumpTimeCounter <= 0.0f)
            {
                Debug.Log("Desceu");
                calculateJumpInput = 0.0f;
                stateMachine._playerJumping = false;
                stateMachine.SwitchState(new FallState(stateMachine));
            }
            else if (stateMachine._playerIsGrounded && !_jumpIsPressed)
            {
                Debug.Log("Caiu");
                stateMachine._playerJumping = false;
                calculateJumpInput = 0.0f;
                stateMachine.SwitchState(new MoveState(stateMachine));
            }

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
