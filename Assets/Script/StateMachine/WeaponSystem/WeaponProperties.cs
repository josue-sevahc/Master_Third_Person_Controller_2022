using UnityEngine.Animations.Rigging;
using UnityEngine;

namespace MasterController.WeaponSystem
{
    [CreateAssetMenu(fileName = "New Weapon", menuName = "Weapon/WeaponProperties")]
    public class WeaponProperties : ScriptableObject
    {
        public bool twoHands;

        public int magazineCapacity;
        public int currentAmmo;

        public int damage;
        public float fireRate;
        public int pellets;
        public float spread;
        public float impactForce;

        public float reloadTime;
        public bool recovery;
        public bool isAuto;
        public bool isReloading;

        public AudioSource audioSource;
        public AudioClip fireSound;

        //public Animator animator;

        // Propriedades para armazenar a posi��o e rota��o das m�os do personagem
        //public Vector3 leftHandPosition;
        //public Quaternion leftHandRotation;
        //public Vector3 rightHandPosition;
        //public Quaternion rightHandRotation;
        //public Vector3 RightWeaponTarget;
        //public Quaternion RightWeaponTargetRot;

        // Informa��es do proj�til
        //public GameObject projectilePrefab;
        //public float projectileSpeed;

        // Informa��es da arma
        //public GameObject weaponPrefab;

        // Fun��o para aplicar o IK Rigging usando as informa��es da arma
        public void UpdateIK(Animator animator)
        {
            // Atualizar a posi��o da m�o esquerda do personagem na Layer do Animator com IK Rigging
            //animator.SetIKPosition(AvatarIKGoal.LeftHand, leftHandPosition);
            //animator.SetIKRotation(AvatarIKGoal.LeftHand, leftHandRotation);

            // Atualizar a posi��o da m�o direita do personagem na Layer do Animator com IK Rigging
            //animator.SetIKPosition(AvatarIKGoal.RightHand, rightHandPosition);
            //animator.SetIKRotation(AvatarIKGoal.RightHand, rightHandRotation);

            // Atualizar a posi��o do objeto guia  da arma do personagem na Layer do Animator com IK Rigging
            //animator.SetIKPosition(AvatarIKGoal.RightHand, RightWeaponTarget);
            //animator.SetIKRotation(AvatarIKGoal.RightHand, RightWeaponTargetRot);
        }
    }
}
