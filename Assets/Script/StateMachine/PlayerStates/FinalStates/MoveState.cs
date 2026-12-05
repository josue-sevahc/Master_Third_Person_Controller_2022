using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MasterController.FSM.PlayerFSM
{
    public class MoveState : PlayerBaseState
    {
        // stateMachine armazena o acesso aoScript Pai StateMachine [IMPORTANTE]
        public MoveState(PlayerStateMachine stateMachine) : base(stateMachine) { }

        public override void EnterState()
        {
            stateMachine.Input.JumpEvent += OnJumpPressed;
            //Debug.Log("EnterState: MoveState");
            //ItemWorld itemWorld = stateMachine.itemWorld.SpawnItemWorld(new Vector3(20f, 1f, 20f), new Item.ItemType;
        }


        private void OnJumpPressed()
        {

            if (!stateMachine._playerFall && stateMachine._playerIsGrounded)
            {
                if (stateMachine.Input.Mouse2IsPressed)
                {
                    stateMachine.SwitchState(new EscapeState(stateMachine));
                    return;
                }

                stateMachine.SwitchState(new JumpState(stateMachine));
                return;
            }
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
                return;
            }*/
            //---------------------------------------------------------------------------------------------------------------
            /*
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
            //---------------------------------------------------------------------------------------------------------------


            //Debug.Log("Enter MoveState: UpdateState");
        }

        public override void UpdatePhysics(float deltaTime)
        {
            //---------------------------------------------------------------------------------------------------------------
            //MET�DO QUE ROTACIONA O PLAYER
            PlayerLook();
            LookForward();

            //---------------------------------------------------------------------------------------------------------------
            //MET�DO QUE MOVIMENTA O PLAYER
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
            if (_runIsPressed && _movePressed)
            {
                stateMachine.SwitchState(new RunState(stateMachine));
                return;
            }
            //---------------------------------------------------------------------------------------------------------------
            if (_action1IsPressed)
            {
                stateMachine.SwitchState(new RunState(stateMachine));
                return;
            }
            //---------------------------------------------------------------------------------------------------------------
            if (stateMachine._playerFall)
            {
                stateMachine.SwitchState(new FallState(stateMachine));
                return;
            }
        }

        //---------------------------------------------------------------------------------------------------------------
        public override void ExitState()
        {
            stateMachine.Input.JumpEvent -= OnJumpPressed;
            //Debug.Log("Enter MoveState: ExitState");
        }
    }
}
