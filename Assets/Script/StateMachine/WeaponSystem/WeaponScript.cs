using System.Collections;
using System.Collections.Generic;
using UnityEngine.Animations.Rigging;
using UnityEngine;

[CreateAssetMenu(fileName = "New Weapon", menuName = "Weapon")]
public class WeaponScript : ScriptableObject
{
    public bool isEquipped;

    // Propriedades para armazenar a posição e rotação das mãos do personagem
    public Vector3 leftHandPosition;
    public Quaternion leftHandRotation;
    public Vector3 rightHandPosition;
    public Quaternion rightHandRotation;
    public Vector3 RightWeaponTarget;
    public Quaternion RightWeaponTargetRot;

    // Informações do projétil
    public GameObject projectilePrefab;
    public float projectileSpeed;

    // Informações da arma
    public GameObject weaponPrefab;
    public int magazineCapacity;
    public int currentAmmo;
    public float damage;
    public float fireRate;
    public float reloadTime;
    public bool isAuto;
    public bool isReloading;
    public AudioClip fireSound;

    // Informações do IK Rigging
    public Animator animator;
    public RigBuilder RigLayer = null;
    public Rig Layer_Body_AimMode = null;
    public Rig Layer_Weapon_Pose_Leave = null;
    public Rig Layer_Weapon_Pose_Base = null;
    public Rig Layer_WeaponAiming = null;
    public Rig RigHandsLayer = null;
    public TwoBoneIKConstraint RightHandRig = null;
    public TwoBoneIKConstraint LeftHandRig = null;

    // Função para aplicar o IK Rigging usando as informações da arma
    public void UpdateIK(Animator animator)
    {
        // Atualizar a posição da mão esquerda do personagem na Layer do Animator com IK Rigging
        animator.SetIKPosition(AvatarIKGoal.LeftHand, leftHandPosition);
        animator.SetIKRotation(AvatarIKGoal.LeftHand, leftHandRotation);

        // Atualizar a posição da mão direita do personagem na Layer do Animator com IK Rigging
        animator.SetIKPosition(AvatarIKGoal.RightHand, rightHandPosition);
        animator.SetIKRotation(AvatarIKGoal.RightHand, rightHandRotation);

        // Atualizar a posição do objeto guia  da arma do personagem na Layer do Animator com IK Rigging
        //animator.SetIKPosition(AvatarIKGoal.RightHand, RightWeaponTarget);
        //animator.SetIKRotation(AvatarIKGoal.RightHand, RightWeaponTargetRot);
    }

    protected void ChangeRigWeight()
    {
        float bodyAimCurrentWeight = Layer_Body_AimMode.weight;
        float weaponPoseLeaveCurrentWeight = Layer_Weapon_Pose_Leave.weight;
        float weaponPoseBaseCurrentWeight = Layer_Weapon_Pose_Base.weight;
        float aimCurrentWeight = Layer_WeaponAiming.weight;
        float rigHands = RigHandsLayer.weight;
        float rightHandRig = RightHandRig.weight;
        float leftHandRig = LeftHandRig.weight;
        int indexHandleLayerMask = animator.GetLayerIndex("Handleheld");
        int indexLeftHandleLayerMask = animator.GetLayerIndex("LeftHand");
        
        Layer_Body_AimMode.weight = Mathf.MoveTowards(bodyAimCurrentWeight, 1.0f, 4 * Time.deltaTime);
        Layer_Weapon_Pose_Leave.weight = Mathf.MoveTowards(weaponPoseLeaveCurrentWeight, 0.0f, 8 * Time.deltaTime);
        Layer_Weapon_Pose_Base.weight = Mathf.MoveTowards(weaponPoseBaseCurrentWeight, 0.0f, 8 * Time.deltaTime);
        Layer_WeaponAiming.weight = Mathf.MoveTowards(aimCurrentWeight, 0.0f, 8 * Time.deltaTime);
        RigHandsLayer.weight = Mathf.MoveTowards(rigHands, 1.0f, 8 * Time.deltaTime);
        RightHandRig.weight = Mathf.MoveTowards(rightHandRig, 1.0f, 8 * Time.deltaTime);
        LeftHandRig.weight = Mathf.MoveTowards(leftHandRig, 0.0f, 8 * Time.deltaTime);
        animator.SetLayerWeight(indexHandleLayerMask, 0.0f);
        animator.SetLayerWeight(indexLeftHandleLayerMask, 1.0f);
    }
}
