using MasterController.FSM.PlayerFSM;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MasterController.FSM.PlayerFSM
{
    public class FallState : PlayerBaseState
    {
        // stateMachine armazena o acesso aoScript Pai StateMachine [IMPORTANTE]
        public FallState(PlayerStateMachine stateMachine) : base(stateMachine) { }

        public override void EnterState()
        {
            //Debug.Log("Enter FallState: EnterState");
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
            PlayerLook();
            PlayerFallGravity();
            SetCoyoteTimeCounter();

            if (stateMachine._coyoteTimeCounter > 0.0f && stateMachine.Input.JumpIsPressed && !stateMachine._playerJumping)
            {
                stateMachine.SwitchState(new JumpState(stateMachine));
                return;
            }

            if (stateMachine.Input.JumpIsPressed && stateMachine.Input.Mouse2IsPressed)
            {
                stateMachine.SwitchState(new FlyState(stateMachine));
                return;
            }

            if (stateMachine._aimMode && stateMachine._playerIsGrounded)
            {
                ChangeAnimatorState("GirarMirando", 0.15f);
                stateMachine.SwitchState(new AimState(stateMachine));
                return;
            }

            DetectFall();
        }

        public override void ExitState()
        {
            //Debug.Log("Enter FallState: ExitState");
        }

        /// <summary>
        /// METÓDO QUE DEFINE AS ANIMAÇÕES AO TOCAR O SOLO APÓS CAIR
        /// </summary>
        protected void AnimTouchGround()
        {
            if (stateMachine._playerIsGrounded && !_runIsPressed && !_movePressed)
            {
                ChangeAnimatorState("CaindoParado", 0.15f);
                stateMachine._fallen = true;
                stateMachine.SwitchState(new MoveState(stateMachine));
                return;
            }
            else if (stateMachine._playerIsGrounded && !_runIsPressed && !_movePressed && stateMachine._aimMode)
            {
                ChangeAnimatorState("CaindoParado", 0.15f);
                stateMachine._fallen = true;
                stateMachine.SwitchState(new AimState(stateMachine));
                return;
            }
            else
            {
                ChangeAnimatorState("Andando", 0.15f);
                //ChangeAnimatorState15("Jump_Falling_Right");
                stateMachine._fallen = true;
                stateMachine.SwitchState(new MoveState(stateMachine));
                return;
            }
        }

        /// <summary>
        /// METÓDO QUE DETECTA SE ESTÁ CAINDO E CHAMA METÓDOS CORRENPONDENTES
        /// </summary>
        protected void DetectFall()
        {
            if (stateMachine._playerFall && !stateMachine._playerFlying)
            {
                if (!stateMachine._playerIsGrounded && stateMachine._coyoteTimeCounter < 0.0f)
                {
                    ChangeAnimatorState("Caindo", 0.25f);
                    PlayerMove();
                }
                else
                {
                    AnimTouchGround();
                }
            }
            else
            {
                AnimTouchGround();
            }
        }
    }
}
