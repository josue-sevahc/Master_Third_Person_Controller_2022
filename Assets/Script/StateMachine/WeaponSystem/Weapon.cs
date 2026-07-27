using UnityEngine;

namespace MasterController.WeaponSystem
{
    public class Weapon : MonoBehaviour
    {
        public WeaponProperties properties; // Variável que armazena o scriptable object da arma
        public WeaponManager weaponManager;

        public bool haveSelectedWeapon;
        public ParticleSystem muzzleFlash;
        public ParticleSystem hitEffect;

        public Transform raycastOrigin;
        public Transform raycastDestination;
        public TrailRenderer tracerEffect;
        public AudioClip audioClip;

        public bool isFiring = false;
        internal float nextFire = 0f; //armazena o próximo tempo em que pode atirar

        private FunctionTimer timer;

        void Start()
        {
            // Inicializar a arma com as propriedades do scriptable object
            gameObject.name = properties.name;
            audioClip = properties.fireSound;
        }
    }
}