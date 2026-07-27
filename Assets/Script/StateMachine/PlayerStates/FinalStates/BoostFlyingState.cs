using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MasterController.FSM.PlayerFSM
{
    public class BoostFlyingState : PlayerBaseState
    {
        public BoostFlyingState(PlayerStateMachine stateMachine) : base(stateMachine)
        {
        }

        public override void EnterState()
        {

        }

        public override void UpdateLogic(float deltaTime)
        {
            //---------------------------------------------------------------------------------------------------------------
            //METÓDO DE ENTRADA
            GetMoveInput();

            Debug.Log("Enter Boost Fly State: UpdateState");
        }

        public override void UpdatePhysics(float deltaTime)
        {
            //---------------------------------------------------------------------------------------------------------------
            //METÓDO QUE ROTACIONA O PLAYER
            PlayerLook();

            //---------------------------------------------------------------------------------------------------------------
            //METÓDO QUE MOVIMENTA O PLAYER

            AdvancedPlayerInput();

            PlayerGroundCheck();
            ChangeRigWeight();

            if (stateMachine._playerFlying && _mouse2IsPressed)
            {
                PlayerFly();

                if (stateMachine._currentVelocityAnimatorZ > 1.0f && !_movePressed)
                {
                    stateMachine._flyBreak = true;
                    ChangeAnimatorState("Flying_end", 0.30f);
                }
            }

            if (stateMachine._playerFlying)
            {
                BoostFlying();
            }
            else
            {
                ChangeAnimatorState("Andando", 0.15f);
                stateMachine.SwitchState(new MoveState(stateMachine));
            }
        }

        public override void ExitState()
        {

        }

        public void BoostFlying()
        {
            Vector3 flyDirection;
            if (stateMachine._flyTimeCounter < 0.0f || !_mouse2IsPressed)
            { // Se contador de Boost Flying for menor que zero => Fly Boost é false e Retorna ao Fly State
                Debug.Log("Voou Normal");
                stateMachine._FlyBoost = false;
                stateMachine.SwitchState(new FlyState(stateMachine));
            }
            else if (_mouse2IsPressed && stateMachine._flyTimeCounter > 0.0f && (_movePressed || _jumpIsPressed || _runIsPressed))
            { // Se Dash está Pressionado e se contador de Boost Flying for maior que zero => Aplica Impulso de Fly Boost
                FlyBoostCounter();
                Debug.Log("Voou Rápido");
                flyDirection = new Vector3(LookForward().x * PlayerMovementVelocity() / 2, PlayerFly() / 4, LookForward().z * PlayerMovementVelocity() / 2);
                stateMachine.PlayerRigidbody.AddForce(flyDirection, ForceMode.Impulse);
                stateMachine._flyDirection = flyDirection;
            }
        }
    }
}