using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MasterController.FSM.PlayerFSM
{
    public class ChangeWeaponAnimationState : MonoBehaviour
    {
        public PlayerStateMachine stateMachine;
        public GameObject weaponHold;
        public Animator weaponAnim;

        // Start is called before the first frame update
        void Start()
        {
            stateMachine = stateMachine.GetComponent<PlayerStateMachine>();
        }

        // Update is called once per frame
        void Update()
        {

        }

        public void WeaponAnimationRig()
        {
            float rig_Body_Aim_Weight = stateMachine.Body_AimMode.weight;
            float rig_Weapon_Pose_Back_Weight = stateMachine.Weapon_Pose_Back.weight;
            float rig_Weapon_Pose_Guard_Weight = stateMachine.Weapon_Pose_Back.weight;
            float rig_Weapon_Pose_Leave_Weight = stateMachine.Weapon_Pose_Leave.weight;
            float rig_Weapon_Pose_Base_Weight = stateMachine.Weapon_Pose_Base.weight;
            float rig_Weapon_Aim_Weight = stateMachine.Weapon_Aiming.weight;
            float rig_Hands = stateMachine.Rig_Hands.weight;
            float rig_Right_Hand = stateMachine.Right_Hand_Rig.weight;
            float rig_Left_Hand = stateMachine.Left_Hand_Rig.weight;
        }

        public void WeaponAnimationLayer()
        {
            int handleheld = stateMachine.Animator.GetLayerIndex("Handleheld");
            int leftArm = stateMachine.Animator.GetLayerIndex("LeftArms");
            int rightArm = stateMachine.Animator.GetLayerIndex("RightArms");
            int rightHand = stateMachine.Animator.GetLayerIndex("RightHand");
            int leftHand = stateMachine.Animator.GetLayerIndex("LeftHand");

            float layer_Handleheld = stateMachine.Animator.GetLayerWeight(handleheld);
            float layer_Left_Arms = stateMachine.Animator.GetLayerWeight(leftArm);
            float layer_Right_Arms = stateMachine.Animator.GetLayerWeight(rightArm);
            float layer_Right_Hand = stateMachine.Animator.GetLayerWeight(rightHand);
            float layer_left_Hand = stateMachine.Animator.GetLayerWeight(leftHand);
        }
    }
}