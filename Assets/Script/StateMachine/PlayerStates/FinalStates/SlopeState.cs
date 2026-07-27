using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MasterController.FSM.PlayerFSM
{
    public class SlopeState : PlayerBaseState
    {
        public SlopeState(PlayerStateMachine stateMachine) : base(stateMachine) { }

        public override void EnterState()
        {

        }

        public override void UpdateLogic(float deltaTime)
        {
            //---------------------------------------------------------------------------------------------------------------
            //METÓDO DE ENTRADA
            GetMoveInput();
            //stateMachine._playerMoveInput = PlayerSlope();
            //---------------------------------------------------------------------------------------------------------------
            //METÓDO QUE ROTACIONA O PLAYER
            PlayerLook();

            //---------------------------------------------------------------------------------------------------------------
            //METÓDO QUE MOVIMENTA O PLAYER
            SlideMovement();

            OnSlope();

            LevelSlope();
            PlayerFallGravity();


            //---------------------------------------------------------------------------------------------------------------

            if (stateMachine._aimMode && !stateMachine._fireMode)
            {
                ChangeAnimatorState("GirarMirando", 0.15f);
                stateMachine.SwitchState(new AimState(stateMachine));
            }
            else if (!stateMachine._aimMode && stateMachine._fireMode)
            {
                ChangeAnimatorState("GirarMirandoParado", 0.15f);
                stateMachine.SwitchState(new AimState(stateMachine));
            }
            else
            {
                PlayerMove();
            }
            //---------------------------------------------------------------------------------------------------------------
            if (stateMachine._Break && _movePressed)
            {
                ChangeAnimatorState("Andando", 0.15f);
                stateMachine._Break = false;
            }
            //---------------------------------------------------------------------------------------------------------------
            if (stateMachine._fallen && _movePressed)
            {
                ChangeAnimatorState("Andando", 0.15f);
                stateMachine._fallen = false;
            }
            //---------------------------------------------------------------------------------------------------------------
            if (!stateMachine._onSlope)
            {
                stateMachine.SwitchState(new MoveState(stateMachine));
                if (stateMachine._playerFall)
                {
                    ChangeAnimatorState("Andando", 0.15f);
                }
            }
            //---------------------------------------------------------------------------------------------------------------
            if (stateMachine.Input.JumpIsPressed && !stateMachine._playerFall)
            {
                ChangeAnimatorState("StartJump", 30f);
                stateMachine.SwitchState(new JumpState(stateMachine));
            }

            Debug.Log("Enter SlopeState: UpdateState");
        }


        public override void ExitState()
        {

        }

        public override void UpdatePhysics(float deltaTime)
        {
            
        }
    }
}
