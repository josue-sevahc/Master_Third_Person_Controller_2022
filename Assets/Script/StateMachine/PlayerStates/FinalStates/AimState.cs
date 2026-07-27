using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MasterController.FSM.PlayerFSM
{
    public class AimState : PlayerBaseState
    {
        // stateMachine armazena o acesso aoScript Pai StateMachine [IMPORTANTE]
        public AimState(PlayerStateMachine stateMachine) : base(stateMachine) { }

        public override void EnterState()
        {

        }

        public override void UpdateLogic(float deltaTime)
        {
            //---------------------------------------------------------------------------------------------------------------
            //MET�DO DE ENTRADA
            GetMoveInput();
            AdvancedPlayerInput();
            //GetWeaponState();
            SetAimState();

            SetCursorState();

            //---------------------------------------------------------------------------------------------------------------
            /*
            if (stateMachine._onSlope)
            {
                stateMachine.SwitchState(new SlopeState(stateMachine));
            }*/


            //Debug.Log("Enter AimState: UpdateState");
        }

        public override void UpdatePhysics(float deltaTime)
        {
            //---------------------------------------------------------------------------------------------------------------
            //MET�DO QUE ROTACIONA O PLAYER
            PlayerLook();
            LookForward();

            //---------------------------------------------------------------------------------------------------------------
            //MET�DO QUE MOVIMENTA O PLAYER

            OnSlope();
            LevelSlope();
            SlideMovement();
            PlayerFallGravity();
            ChangeRigWeight();

            if (stateMachine._fireMode)
            {
                PlayerFiring();
            }

            if (!stateMachine._aimMode && !stateMachine._fireMode)
            {
                ChangeAnimatorState("Andando", 0.15f);
                stateMachine.SwitchState(new MoveState(stateMachine));
                return;
            }
            else
            {
                PlayerAimMove();
            }

            //---------------------------------------------------------------------------------------------------------------
            if (stateMachine._playerFall)
            {
                stateMachine.SwitchState(new FallState(stateMachine));
                return;
            }

            if (!_movePressed && stateMachine.Input.JumpIsPressed && !stateMachine._playerFall && stateMachine._playerIsGrounded)
            {
                ChangeAnimatorState("StartJump", 0.15f);
                stateMachine.SwitchState(new JumpState(stateMachine));
                return;
            }

            if (_movePressed && stateMachine.Input.JumpIsPressed && !stateMachine._playerFall && stateMachine._playerIsGrounded)
            {
                ChangeAnimatorState("EscapeIdle", 0.15f);
                stateMachine.SwitchState(new EscapeState(stateMachine));
                return;
            }
        }

        public override void ExitState()
        {

        }
    }
}
