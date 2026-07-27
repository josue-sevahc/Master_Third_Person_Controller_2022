using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MasterController.FSM.PlayerFSM
{
    public class SlideState : PlayerBaseState
    {
        public SlideState(PlayerStateMachine stateMachine) : base(stateMachine)
        {
        }

        public override void EnterState()
        {
            //throw new System.NotImplementedException();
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
            PlayerMove();

            SlideMovement();

            StartSlide();
            Debug.Log("Enter Slide State: UpdateState");
        }

        public override void ExitState()
        {
            //throw new System.NotImplementedException();
        }

        public void StartSlide()
        {
            Vector3 playerPosition = stateMachine.PlayerModel.transform.position;
            Vector3 capsuleCenter = stateMachine.CapsuleCollider.center;
            float divider = stateMachine._slideDivider;
            //---------------------------------------------------------------------------------------------------------------
            if (stateMachine._slide && stateMachine._slideTimer <= stateMachine._maxSlideTime && !stateMachine._slided)
            {
                stateMachine._slideTimer += 0.2f * Time.deltaTime * 10;

                Vector3 slideVelocity = new Vector3(stateMachine._playerForce.x / divider, stateMachine._playerForce.y / divider, stateMachine._playerForce.z / divider);
                stateMachine.PlayerRigidbody.AddForce(slideVelocity, ForceMode.Impulse);
                slideVelocity.y = Mathf.MoveTowards(slideVelocity.y, 0.0f, Time.deltaTime * 0.5f);

                stateMachine.CapsuleCollider.height = 0.87f;
                capsuleCenter.y = -0.6f;
                //stateMachine._aproximateDistance = -0.27f;
                stateMachine._bufferCheckDistance = 0.35f;
                playerPosition.y = 0.1f;
                stateMachine.PlayerModel.transform.position = new Vector3(playerPosition.x, playerPosition.y, playerPosition.z);
            }
            else
            {
                //stateMachine._slide = false;
                stateMachine._slided = true;
                ChangeAnimatorState("Andando", 0.15f);
                stateMachine.SwitchState(new MoveState(stateMachine));

                stateMachine.CapsuleCollider.height = 1.95f;
                capsuleCenter.y = 0.0f;
                //stateMachine._aproximateDistance = 0.8f;
                stateMachine._bufferCheckDistance = 0.01f;
                playerPosition.y = -0.52f;
                stateMachine.PlayerModel.transform.position = new Vector3(playerPosition.x, playerPosition.y, playerPosition.z);
            }
        }

        public override void UpdatePhysics(float deltaTime)
        {
            
        }
    }
}