using UnityEngine;
using UnityEngine.AI;
using MasterController.FSM.PlayerFSM;

namespace MasterController.WeaponSystem
{
    public class WeaponManager : MonoBehaviour
    {
        public InputReader inputReader;
        public PlayerStatus player;
        public PlayerStateMachine stateMachine;
        public GameObject weaponHolder; // Variável que armazena o GameObject pai das armas
        private GameObject[] weaponObject; // Array que armazena todas as armas disponíveis
        public bool haveWeaponObject; // Array que armazena todas as armas disponíveis
        public GameObject currentWeapon;
        public AudioSource audioSource;
        public AudioClip audioclip;
        public Animator animator; // Componente Animator do personagem
        public Weapon weapon;
        public int pellets;
        public float spread;
        public int damage;
        public float impactForce;

        internal int raycastLayerMask = ~(1 << 3);

        int i;
        public int currentWeaponIndex = 0; // Variável que armazena o índice da arma atual no array de armas
        public int lastWeaponIndex; // Variável que armazena o índice da última arma no array

        public bool isEquipped = false;
        public bool isChangingWeapon; // Variável que indica se a animação de troca de arma está ocorrendo
        public bool forward;

        Ray ray;
        RaycastHit hitInfo;

        void Start()
        {
            stateMachine = this.GetComponent<PlayerStateMachine>();
            inputReader = GetComponent<InputReader>();
            inputReader?.RegisterCallback(HandleFire);
            weaponObject = new GameObject[weaponHolder.transform.childCount];
            for (i = 0; i < weaponObject.Length; i++)
                weaponObject[i] = weaponHolder.transform.GetChild(i).gameObject;

            currentWeaponIndex = -1;
            lastWeaponIndex = weaponObject.Length;
        }

        public void HandleFire()
        {
            Debug.Log("Fire event occurred!");
        }

        void Update()
        {
            haveWeaponObject = stateMachine._haveSelectedWeapon;
            if (Input.GetKeyDown(KeyCode.E))
            {
                HaveWeapon();
            }
        }

        public void Teste()
        {
            SwitchWeapon();
        }

        public void UpdateCurrentWeaponProperties()
        {
            player = this.GetComponent<PlayerStatus>();
            currentWeapon.GetComponent<Weapon>().properties.audioSource = currentWeapon.GetComponent<AudioSource>();
            audioSource = currentWeapon.GetComponent<Weapon>().properties.audioSource;
            audioclip = currentWeapon.GetComponent<Weapon>().properties.fireSound;
            weapon = currentWeapon.GetComponent<Weapon>();
            pellets = currentWeapon.GetComponent<Weapon>().properties.pellets;
            spread = currentWeapon.GetComponent<Weapon>().properties.spread;
            damage = currentWeapon.GetComponent<Weapon>().properties.damage;
            impactForce = currentWeapon.GetComponent<Weapon>().properties.impactForce;
            animator = currentWeapon.GetComponent<Animator>(); // Inicializar o componente Animator
            haveWeaponObject = currentWeapon.GetComponent<Weapon>().haveSelectedWeapon;
            stateMachine._haveSelectedWeapon = haveWeaponObject;
            stateMachine._isChangingWeapon = isChangingWeapon;
        }

        public void HaveWeapon()
        {
            //Instantiate<GameObject>(currentWeapon);
            if (currentWeaponIndex == -1)
            {
                haveWeaponObject = false;
                isEquipped = false;
                for (i = 0; i < weaponObject.Length && !haveWeaponObject; i++)
                {
                    weaponObject[i] = weaponHolder.transform.GetChild(i).gameObject;
                    currentWeaponIndex = i;
                    currentWeapon = weaponObject[currentWeaponIndex];
                    weapon = currentWeapon.GetComponent<Weapon>();
                    UpdateCurrentWeaponProperties();
                    currentWeapon.SetActive(false);
                    Debug.Log("Entrou no loop " + currentWeaponIndex);
                    if (haveWeaponObject)
                    {
                        currentWeapon.SetActive(true);
                        animator.SetTrigger("isChanging");
                        isChangingWeapon = true;
                        isEquipped = true;
                        UpdateCurrentWeaponProperties();
                        return;
                    }
                }
            }
            else
            {
                if (currentWeaponIndex + 1 < lastWeaponIndex)
                {
                    Debug.Log("Entrou na cond: " + currentWeaponIndex);
                    currentWeapon.SetActive(false);
                    currentWeaponIndex++;
                    currentWeapon = weaponObject[currentWeaponIndex];
                    weapon = currentWeapon.GetComponent<Weapon>();
                    UpdateCurrentWeaponProperties();
                    for (i = currentWeaponIndex; !haveWeaponObject; i++)
                    {
                        weaponObject[i] = weaponHolder.transform.GetChild(i).gameObject;
                        currentWeaponIndex = i;
                        currentWeapon = weaponObject[currentWeaponIndex];
                        weapon = currentWeapon.GetComponent<Weapon>();
                        UpdateCurrentWeaponProperties();
                        currentWeapon.SetActive(false);
                        Debug.Log("Entrou no loop " + currentWeaponIndex);
                        if (haveWeaponObject)
                        {
                            currentWeapon.SetActive(true);
                            animator.SetTrigger("isChanging");
                            isChangingWeapon = true;
                            isEquipped = true;
                            UpdateCurrentWeaponProperties();
                            return;
                        }
                    }
                    if(haveWeaponObject)
                    {
                        currentWeapon.SetActive(true);
                        animator.SetTrigger("isChanging");
                        weapon = currentWeapon.GetComponent<Weapon>();
                        isChangingWeapon = true;
                        isEquipped = true;
                        UpdateCurrentWeaponProperties();
                        return;
                    }
                }
                else
                {
                    //haveWeaponObject = false;
                    Disarm();
                }
            }
        }

        void SwitchWeapon()
        {
            currentWeapon.GetComponentInChildren<MeshRenderer>().enabled = true;
            isChangingWeapon = false;
            currentWeapon.SetActive(false);
            
            if (currentWeaponIndex + 1 <= lastWeaponIndex)
            {
                currentWeapon = weaponObject[currentWeaponIndex];
                weapon = currentWeapon.GetComponent<Weapon>();
                currentWeaponIndex++;
            }
            else
            {
                if (isEquipped) currentWeapon.SetActive(false);
                currentWeaponIndex = -1;
                isEquipped = false;
                return;
            }
            if (currentWeaponIndex == lastWeaponIndex)
                Disarm();
            else
            {
                currentWeapon = weaponObject[currentWeaponIndex];
                currentWeapon.SetActive(true);
                UpdateCurrentWeaponProperties();
            }
        }

        void Disarm()
        {
            Debug.Log("Desarmou " + currentWeaponIndex);
            currentWeapon.SetActive(false);
            currentWeaponIndex = -1;
            isEquipped = false;
            isChangingWeapon = false;
        }

        public void StartFiring()
        {
            weapon.isFiring = true;
            UpdateFiring();
        }

        public void UpdateFiring()
        {
            float fireTime = Time.time + weapon.properties.fireRate;
            if (Time.time > weapon.nextFire)
            {
                weapon.nextFire = fireTime; //armazena o próximo tempo de tiro
                FireBullet();
            }
        }

        private void FireBullet()
        {
            ray.origin = weapon.raycastOrigin.position;
            ray.direction = weapon.raycastDestination.position - weapon.raycastOrigin.position;

            audioSource.PlayOneShot(audioclip, (weapon.name == "ShotGunLP30") ? 1f : 0.8f);

            for (int i = 0; i < Mathf.Max(1, pellets); i++)
            {
                Vector3 spreadDirection = Quaternion.Euler(Random.Range(-spread, spread), Random.Range(-spread, spread), 0) * ray.direction;
                ray.direction += spreadDirection;

                var tracer = Instantiate(weapon.tracerEffect, ray.direction, Quaternion.identity);
                tracer.AddPosition(ray.origin);
                HitInfoPoint(tracer);
            }
        }

        private void HitInfoPoint(TrailRenderer tracer)
        {
            if (Physics.Raycast(ray, out hitInfo, Mathf.Infinity, raycastLayerMask))
            {
                Debug.DrawLine(ray.origin, hitInfo.point, Color.red);
                weapon.muzzleFlash.Emit(1);
                tracer.transform.position = hitInfo.point;
                weapon.hitEffect.transform.position = hitInfo.point;
                weapon.hitEffect.transform.forward = hitInfo.normal;
                weapon.hitEffect.Emit(1);

                if (hitInfo.collider.gameObject.GetComponent<Rigidbody>() != null)
                {
                    // Adicione esta linha para aplicar uma força ao objeto atingido
                    hitInfo.collider.gameObject.GetComponent<Rigidbody>().AddForce(ray.direction * impactForce, ForceMode.Impulse);
                    Debug.Log("Hit: " + hitInfo.collider.gameObject.name);
                    if (hitInfo.collider.gameObject.CompareTag("Enemy"))
                    {
                        hitInfo.collider.gameObject.GetComponent<Enemy>().TakeDamage(damage);
                        hitInfo.collider.gameObject.GetComponent<Enemy>().player = this.gameObject;
                        hitInfo.collider.gameObject.GetComponent<Enemy>().viewRadius = 60;
                    }
                }
            }
            else
                tracer.transform.position = ray.GetPoint(500f);
        }

        public void StopFiring()
        {
            weapon.isFiring = false;
        }
    }
}