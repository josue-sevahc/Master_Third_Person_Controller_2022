using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MasterController.FSM.PlayerFSM
{
    public class RunState : PlayerBaseState
    {
        public RunState(PlayerStateMachine stateMachine) : base(stateMachine) { }

        public override void EnterState()
        {
            //Debug.Log("Enter RunState: EnterState");
        }

        public override void UpdateLogic(float deltaTime)
        {
            //---------------------------------------------------------------------------------------------------------------
            //METÓDO DE ENTRADA
            GetMoveInput();
            AdvancedPlayerInput();
            SetAimState();

            SetCursorState();

            //---------------------------------------------------------------------------------------------------------------
            /*
            if (stateMachine._onSlope)
            {
                stateMachine.SwitchState(new SlopeState(stateMachine));
                return;
            }*/
            /*---------------------------------------------------------------------------------------------------------------
            if (stateMachine._slided && !stateMachine._slide && stateMachine._slideTimer == 0.0f)
            {
                stateMachine._slided = false;
            }
            if (stateMachine._movePressed && stateMachine._slide && !stateMachine._slided)
            {
                ChangeAnimatorState15("Slide_Start");
                stateMachine.SwitchState(new SlideState(stateMachine));
                return;
            }*/

        }

        public override void UpdatePhysics(float deltaTime)
        {
            //---------------------------------------------------------------------------------------------------------------
            //METÓDO QUE ROTACIONA O PLAYER
            PlayerLook();
            LookForward();

            //---------------------------------------------------------------------------------------------------------------
            //METÓDO QUE MOVIMENTA O PLAYER
            PlayerMove();
            OnSlope();
            LevelSlope();
            SlideMovement();
            PlayerFallGravity();
            ChangeRigWeight();

            //---------------------------------------------------------------------------------------------------------------

            if (stateMachine._aimMode && !stateMachine._fireMode)
            {
                ChangeAnimatorState("GirarMirando", 0.15f);
                stateMachine.SwitchState(new AimState(stateMachine));
                return;
            }
            else if (!stateMachine._aimMode && stateMachine._fireMode)
            {
                ChangeAnimatorState("GirarMirandoParado", 0.15f);
                stateMachine.SwitchState(new AimState(stateMachine));
                return;
            }
            else
            {
                PlayerMove();
            }
            //---------------------------------------------------------------------------------------------------------------
            if (!_runIsPressed && _movePressed && stateMachine._currentVelocityAnimatorZ <= 2.0f)
            {
                stateMachine.SwitchState(new MoveState(stateMachine));
                return;
            }
            //---------------------------------------------------------------------------------------------------------------
            if (!_movePressed)
            {
                ChangeAnimatorState("Dash Stop", 0.15f);
                stateMachine._Break = true;
                stateMachine.SwitchState(new MoveState(stateMachine));
                return;
            }
            //---------------------------------------------------------------------------------------------------------------
            if (stateMachine._fallen && _movePressed)
            {
                ChangeAnimatorState("Andando", 0.15f);
                stateMachine._fallen = false;
            }
            //---------------------------------------------------------------------------------------------------------------
            if (stateMachine._playerFall)
            {
                stateMachine.SwitchState(new FallState(stateMachine));
                return;
            }
            //---------------------------------------------------------------------------------------------------------------
            /*
            if (_mouse2IsPressed && stateMachine.Input.JumpIsPressed && stateMachine._playerIsGrounded)
            {
                ChangeAnimatorState("EscapeIdle", 0.15f);
                stateMachine.SwitchState(new EscapeState(stateMachine));
                return;
            }

            if (stateMachine.Input.JumpIsPressed)
            {
                ChangeAnimatorState("StartJump", 0.30f);
                stateMachine.SwitchState(new JumpState(stateMachine));
                return;
            }*/
            //---------------------------------------------------------------------------------------------------------------

            if (stateMachine.Input.JumpIsPressed && !stateMachine._playerFall)
            {
                ChangeAnimatorState("StartJump", 0.30f);
                stateMachine.SwitchState(new JumpState(stateMachine));
            }

            if (_mouse2IsPressed && stateMachine.Input.JumpIsPressed && !stateMachine._playerFall && stateMachine._playerIsGrounded)
            {
                ChangeAnimatorState("EscapeIdle", 0.15f);
                stateMachine.SwitchState(new EscapeState(stateMachine));
            }
        }

        public override void ExitState()
        {
            //Debug.Log("Enter RunState: ExitState");
        }
    }
}
