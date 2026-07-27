using UnityEngine;
using UnityEngine.Animations.Rigging;

namespace MasterController.FSM.PlayerFSM
{
    using MasterController.WeaponSystem;
    public class SetAnimationWeight : MonoBehaviour
    {
        public PlayerStateMachine stateMachine;
        public GameObject weaponHold;
        public Animator weaponAnim;

        // Start is called before the first frame update
        void Start()
        {
            stateMachine = stateMachine.GetComponent<PlayerStateMachine>();
        }

        /// <summary>
        /// METODO QUE DETERMINA A FORÇA DE ATUAÇÃO DAS LAYERS DE ANIMAÇÃO E DO RIG
        /// </summary>
        public void SetRigWeight()
        {
            // Rig Layers - 7
            float rig_Body_Aim_Weight = stateMachine.Body_AimMode.weight;
            float rig_Weapon_Pose_Guard_Weight = stateMachine.Weapon_Pose_Back.weight;
            float rig_Weapon_Pose_Leave_Weight = stateMachine.Weapon_Pose_Leave.weight;
            float rig_Weapon_Pose_Base_Weight = stateMachine.Weapon_Pose_Base.weight;
            float rig_Weapon_Aim_Weight = stateMachine.Weapon_Aiming.weight;
            float rig_Hands = stateMachine.Rig_Hands.weight;
            float rig_Right_Hand = stateMachine.Right_Hand_Rig.weight;
            float rig_Left_Hand = stateMachine.Left_Hand_Rig.weight;

            // Animation Layers - 5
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

            if (stateMachine._isEquipped)
            {
                Equiped(rig_Body_Aim_Weight, rig_Weapon_Pose_Guard_Weight, rig_Weapon_Pose_Leave_Weight, rig_Weapon_Pose_Base_Weight, rig_Weapon_Aim_Weight, rig_Hands, rig_Right_Hand, rig_Left_Hand, leftArm, rightArm, rightHand, leftHand, layer_left_Hand);
                MoveToCamera(rig_Body_Aim_Weight);
            }
            else if (stateMachine._isChangingWeapon)
            {
                ChangingWeapon(leftArm, rightArm, rightHand, leftHand);
            }

            if (!stateMachine._isEquipped)
            {
                Unequiped(rig_Body_Aim_Weight, rig_Weapon_Pose_Guard_Weight, rig_Weapon_Pose_Leave_Weight, rig_Weapon_Pose_Base_Weight, rig_Weapon_Aim_Weight, rig_Hands, rig_Right_Hand, rig_Left_Hand, leftArm, rightArm, rightHand);
                MoveToCamera(rig_Body_Aim_Weight);
            }

            void MoveToCamera(float bodyAimCurrentWeight)
            {
                stateMachine._moveToCamera = stateMachine._relativeRotationCamera.DetectDistance();

                if (stateMachine._moveToCamera)
                    stateMachine.Body_AimMode.weight = Mathf.MoveTowards(bodyAimCurrentWeight, 0.05f, 4 * Time.deltaTime);
                else
                    stateMachine.Body_AimMode.weight = Mathf.MoveTowards(bodyAimCurrentWeight, 1.0f, 4 * Time.deltaTime);
            }
        }

        public void PickupActiveTime()
        {
            // Rig Layers - 7
            float rig_Body_Aim_Weight = stateMachine.Body_AimMode.weight;
            float rig_Weapon_Aim_Weight = stateMachine.Weapon_Aiming.weight;
            float rig_Left_Hand = stateMachine.Left_Hand_Rig.weight;
            float rig_Weapon_Pose_Guard_Weight = Mathf.MoveTowards(stateMachine.Weapon_Pose_Back.weight, 0.0f, 8 * Time.deltaTime);
            float rig_Weapon_Pose_Leave_Weight = 0.0f;
            float rig_Weapon_Pose_Base_Weight = 0.0f;
            float rig_Hands = 1.0f;
            float rig_Right_Hand = 1.0f;

            stateMachine.Animator.SetTrigger("PickupWeapon");
            weaponHold?.GetComponentInChildren<WeaponManager>().UpdateCurrentWeaponProperties();
            weaponAnim = weaponHold.GetComponentInChildren<WeaponManager>().currentWeapon.GetComponent<Animator>();
            weaponAnim.SetTrigger("isChanging");
            stateMachine._isEquipped = true;
            ChangeWeaponTimeAnimation(rig_Body_Aim_Weight, rig_Weapon_Pose_Guard_Weight, rig_Weapon_Pose_Leave_Weight, rig_Weapon_Pose_Base_Weight, rig_Weapon_Aim_Weight, rig_Hands, rig_Right_Hand, rig_Left_Hand);
        }

        public void ChangeWeaponTimeAnimation(float rig_Body_Aim_Weight, float rig_Weapon_Pose_Guard_Weight, float rig_Weapon_Pose_Leave_Weight, float rig_Weapon_Pose_Base_Weight, float rig_Weapon_Aim_Weight, float rig_Hands, float rig_Right_Hand, float rig_Left_Hand)
        {
            stateMachine.Weapon_Pose_Back.weight = Mathf.MoveTowards(rig_Weapon_Pose_Guard_Weight, 0.0f, 8 * Time.deltaTime);
            stateMachine.Weapon_Pose_Leave.weight = Mathf.MoveTowards(rig_Weapon_Pose_Leave_Weight, 0.0f, 8 * Time.deltaTime);
            stateMachine.Weapon_Pose_Base.weight = Mathf.MoveTowards(rig_Weapon_Pose_Base_Weight, 0.0f, 8 * Time.deltaTime);
            stateMachine.Body_AimMode.weight = Mathf.MoveTowards(rig_Body_Aim_Weight, 0.0f, 4 * Time.deltaTime);
            stateMachine.Weapon_Aiming.weight = Mathf.MoveTowards(rig_Weapon_Aim_Weight, 0.0f, 8 * Time.deltaTime);
            stateMachine.Rig_Hands.weight = Mathf.MoveTowards(rig_Hands, 0.0f, 8 * Time.deltaTime);
            stateMachine.Left_Hand_Rig.weight = Mathf.MoveTowards(rig_Left_Hand, 0.0f, 8 * Time.deltaTime);
            stateMachine.Right_Hand_Rig.weight = Mathf.MoveTowards(rig_Right_Hand, 0.0f, 8 * Time.deltaTime);
        }

        private void ChangingWeapon(int leftArm, int rightArm, int rightHand, int leftHand)
        {
            stateMachine._relativeRotationCamera.DetectDistance();
            stateMachine.Animator.SetLayerWeight(leftArm, 1.0f);
            stateMachine.Animator.SetLayerWeight(rightArm, 1.0f);
            stateMachine.Animator.SetLayerWeight(leftHand, 0.0f);
            stateMachine.Animator.SetLayerWeight(rightHand, 1.0f);
            stateMachine.Animator.SetTrigger("ChangeWeapon");
        }

        private void Unequiped(float rig_Body_Aim_Weight, float rig_Weapon_Pose_Guard_Weight, float rig_Weapon_Pose_Leave_Weight, float rig_Weapon_Pose_Base_Weight, float rig_Weapon_Aim_Weight, float rig_Hands, float rig_Right_Hand, float rig_Left_Hand, int leftArm, int rightArm, int rightHand)
        {
            stateMachine._relativeRotationCamera.DetectDistance();
            stateMachine.Weapon_Pose_Back.weight = Mathf.MoveTowards(rig_Weapon_Pose_Guard_Weight, 1.0f, 8 * Time.deltaTime);
            stateMachine.Weapon_Pose_Leave.weight = Mathf.MoveTowards(rig_Weapon_Pose_Leave_Weight, 0.0f, 8 * Time.deltaTime);
            stateMachine.Weapon_Pose_Base.weight = Mathf.MoveTowards(rig_Weapon_Pose_Base_Weight, 0.0f, 8 * Time.deltaTime);
            stateMachine.Body_AimMode.weight = Mathf.MoveTowards(rig_Body_Aim_Weight, 0.0f, 4 * Time.deltaTime);
            stateMachine.Weapon_Aiming.weight = Mathf.MoveTowards(rig_Weapon_Aim_Weight, 0.0f, 8 * Time.deltaTime);
            stateMachine.Rig_Hands.weight = Mathf.MoveTowards(rig_Hands, 0.0f, 8 * Time.deltaTime);
            stateMachine.Left_Hand_Rig.weight = Mathf.MoveTowards(rig_Left_Hand, 0.0f, 8 * Time.deltaTime);
            stateMachine.Right_Hand_Rig.weight = Mathf.MoveTowards(rig_Right_Hand, 0.0f, 8 * Time.deltaTime);
            stateMachine.Animator.SetLayerWeight(rightArm, 0.0f);
            stateMachine.Animator.SetLayerWeight(leftArm, 0.0f);
            stateMachine.Animator.SetLayerWeight(rightHand, 0.0f);
            if (!stateMachine.Input.MovePressed)
            {
                stateMachine.Weapon_Pose_Leave.weight = Mathf.MoveTowards(rig_Weapon_Pose_Leave_Weight, 0.0f, 8 * Time.deltaTime);
                stateMachine.Weapon_Pose_Base.weight = Mathf.MoveTowards(rig_Weapon_Pose_Base_Weight, 0.0f, 8 * Time.deltaTime);
                stateMachine.Animator.SetLayerWeight(rightHand, 0.0f);
            }
            else
            {
                stateMachine.Weapon_Pose_Leave.weight = Mathf.MoveTowards(rig_Weapon_Pose_Leave_Weight, 0.0f, 8 * Time.deltaTime);
                stateMachine.Weapon_Pose_Base.weight = Mathf.MoveTowards(rig_Weapon_Pose_Base_Weight, 1.0f, 8 * Time.deltaTime);
            }
        }

        private void Equiped(float rig_Body_Aim_Weight, float rig_Weapon_Pose_Guard_Weight, float rig_Weapon_Pose_Leave_Weight, float rig_Weapon_Pose_Base_Weight, float rig_Weapon_Aim_Weight, float rig_Hands, float rig_Right_Hand, float rig_Left_Hand, int leftArm, int rightArm, int rightHand, int leftHand, float layer_left_Hand)
        {
            stateMachine._relativeRotationCamera.DetectDistance();
            stateMachine.Weapon_Pose_Back.weight = Mathf.MoveTowards(rig_Weapon_Pose_Guard_Weight, 1.0f, 8 * Time.deltaTime);
            stateMachine.Weapon_Pose_Leave.weight = Mathf.MoveTowards(rig_Weapon_Pose_Leave_Weight, 1.0f, 8 * Time.deltaTime);
            stateMachine.Weapon_Pose_Base.weight = Mathf.MoveTowards(rig_Weapon_Pose_Base_Weight, 0.0f, 8 * Time.deltaTime);
            stateMachine.Body_AimMode.weight = Mathf.MoveTowards(rig_Body_Aim_Weight, 0.0f, 4 * Time.deltaTime);
            stateMachine.Weapon_Aiming.weight = Mathf.MoveTowards(rig_Weapon_Aim_Weight, 0.0f, 8 * Time.deltaTime);
            stateMachine.Rig_Hands.weight = Mathf.MoveTowards(rig_Hands, 1.0f, 8 * Time.deltaTime);
            stateMachine.Left_Hand_Rig.weight = Mathf.MoveTowards(rig_Left_Hand, 0.0f, 8 * Time.deltaTime);
            stateMachine.Right_Hand_Rig.weight = Mathf.MoveTowards(rig_Right_Hand, 1.0f, 8 * Time.deltaTime);
            stateMachine.Animator.SetLayerWeight(leftArm, 1.0f);
            stateMachine.Animator.SetLayerWeight(rightArm, 1.0f);
            stateMachine.Animator.SetLayerWeight(leftHand, 0.0f);
            stateMachine.Animator.SetLayerWeight(rightHand, 1.0f);
            if (stateMachine._aimMode || stateMachine._fireMode)
            {
                stateMachine.Weapon_Pose_Leave.weight = Mathf.MoveTowards(rig_Weapon_Pose_Leave_Weight, 0.0f, 8 * Time.deltaTime);
                stateMachine.Weapon_Pose_Base.weight = Mathf.MoveTowards(rig_Weapon_Pose_Base_Weight, 0.0f, 8 * Time.deltaTime);
                stateMachine.Body_AimMode.weight = Mathf.MoveTowards(rig_Body_Aim_Weight, 1.0f, 4 * Time.deltaTime);
                stateMachine.Weapon_Aiming.weight = Mathf.MoveTowards(rig_Weapon_Aim_Weight, 1.0f, 8 * Time.deltaTime);
                stateMachine.Rig_Hands.weight = Mathf.MoveTowards(rig_Hands, 1.0f, 8 * Time.deltaTime);
                stateMachine.Left_Hand_Rig.weight = Mathf.MoveTowards(rig_Left_Hand, 1.0f, 8 * Time.deltaTime);
                stateMachine.Right_Hand_Rig.weight = Mathf.MoveTowards(rig_Right_Hand, 1.0f, 8 * Time.deltaTime);
                stateMachine.Animator.SetLayerWeight(leftArm, 0.0f);
                stateMachine.Animator.SetLayerWeight(rightArm, 0.0f);
                stateMachine.Animator.SetLayerWeight(leftHand, 1.0f);
                stateMachine.Animator.SetLayerWeight(rightHand, 1.0f);
            }
            if (stateMachine.Input.MovePressed)
            {
                stateMachine.Weapon_Pose_Leave.weight = Mathf.MoveTowards(rig_Weapon_Pose_Leave_Weight, 1.0f, 1 * Time.deltaTime);
                stateMachine.Weapon_Pose_Base.weight = Mathf.MoveTowards(rig_Weapon_Pose_Base_Weight, 0.8f, 8 * Time.deltaTime);
                stateMachine.Left_Hand_Rig.weight = Mathf.MoveTowards(rig_Left_Hand, 1.0f, 8 * Time.deltaTime);
                stateMachine.Right_Hand_Rig.weight = Mathf.MoveTowards(rig_Right_Hand, 1.0f, 8 * Time.deltaTime);
                stateMachine.Animator.SetLayerWeight(leftArm, 0.0f);
                stateMachine.Animator.SetLayerWeight(rightArm, 0.0f);
            }
            if (stateMachine._playerJumping)
            {
                stateMachine.Animator.SetLayerWeight(leftArm, 0.0f);
                stateMachine.Animator.SetLayerWeight(rightArm, 0.0f);
            }
            if (stateMachine._playerFlying)
            {
                stateMachine.Weapon_Pose_Leave.weight = Mathf.MoveTowards(rig_Weapon_Pose_Leave_Weight, 1.0f, 1 * Time.deltaTime);
                stateMachine.Weapon_Pose_Base.weight = Mathf.MoveTowards(rig_Weapon_Pose_Base_Weight, 0.6f, 8 * Time.deltaTime);
                stateMachine.Animator.SetLayerWeight(leftArm, 0.0f);
                stateMachine.Animator.SetLayerWeight(rightArm, 0.0f);
                stateMachine.Animator.SetLayerWeight(leftHand, Mathf.MoveTowards(layer_left_Hand, 0.0f, 8 * Time.deltaTime));
                stateMachine.Animator.SetLayerWeight(rightHand, 1.0f);
            }
            if (stateMachine._playerFall)
            {
                stateMachine.Animator.SetLayerWeight(leftArm, 0.0f);
                stateMachine.Animator.SetLayerWeight(rightArm, 0.0f);
            }
        }
    }
}
