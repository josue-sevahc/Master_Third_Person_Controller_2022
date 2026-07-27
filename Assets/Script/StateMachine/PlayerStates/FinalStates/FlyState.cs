using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MasterController.FSM.PlayerFSM
{
    public class FlyState : PlayerBaseState
    {
        public FlyState(PlayerStateMachine stateMachine) : base(stateMachine)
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
            AdvancedPlayerInput();
            SetAimState();

            SetCursorState();

            Debug.Log("Enter Fly State: UpdateState");
        }

        public override void UpdatePhysics(float deltaTime)
        {
            //---------------------------------------------------------------------------------------------------------------
            //METÓDO QUE ROTACIONA O PLAYER
            PlayerLook();
            LookForward();
            ChangeRigWeight();

            //---------------------------------------------------------------------------------------------------------------
            //METÓDO QUE MOVIMENTA O PLAYER

            AdvancedPlayerInput();
            PlayerGroundCheck();

            if (stateMachine._fireMode)
            {
                PlayerFiring();
            }

            if (stateMachine._flyBreak)
            {
                ChangeAnimatorState("Levitando", 0.25f);
                stateMachine._flyBreak = false;
            }

            if (_jumpIsPressed && _mouse2IsPressed)
            {
                PlayerFly();
                ChangeAnimatorState("Levitando", 0.25f);
                stateMachine._playerFlying = true;
                stateMachine._playerJumping = false;
            }
            else if (stateMachine._playerFlying && stateMachine._playerIsGrounded && _mouse2IsPressed)
            {
                stateMachine._playerFlying = false;
            }
            else if (_jumpIsPressed && _runIsPressed)
            { // SE DASH PRESSIONADO E RUN PRESSIONADO => FALL STATE
                Debug.Log("Caiu do Voo");
                stateMachine._playerFlying = false;
                _jumpIsPressed = false;
                _runIsPressed = false;
            }

            if (stateMachine._playerFlying)
            {
                StartFly();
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

        public void StartFly()
        {
            Vector3 flyDirection;
            if (!_mouse2IsPressed && (_movePressed || _jumpIsPressed || _runIsPressed))
            { // SE NÃO ESTIVER COM DASH PRESSIONADO E TECLA DE MOVIMENTO PRESSIONADO => APLICA VELOCIDADE DE VOO
                Debug.Log("Voou Normal");
                flyDirection = new Vector3(LookForward().x * PlayerMovementVelocity() * 15, PlayerFly() * 4, LookForward().z * PlayerMovementVelocity() * 15);
                stateMachine.PlayerRigidbody.AddForce(flyDirection, ForceMode.Force);
                stateMachine._flyDirection = flyDirection;
            }
            else if (_mouse2IsPressed) // && stateMachine._flyTimeCounter > 0.0f
            { // SE DASH PRESSIONADO => FLY BOOST É TRUE E MUDA PARA BOOST FLY STATE
                FlyBoostCounter();
                Debug.Log("Voou Rápido");
                stateMachine._FlyBoost = true;
                stateMachine.SwitchState(new BoostFlyingState(stateMachine));
            }
        }
    }
}