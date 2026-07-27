using UnityEngine;

public class Weapon : MonoBehaviour
{
    public Transform firePoint;
    public GameObject bulletPrefab;
    public float fireRate = 1f;
    private float timeToFire = 0f;
    public float bulletSpeed = 10f;

    private void Update()
    {
        if (Time.time >= timeToFire)
        {
            timeToFire = Time.time + 1 / fireRate;
            Shoot();
        }
    }

    public void Shoot()
    {
        Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        bulletPrefab.GetComponent<Rigidbody>().AddForce(firePoint.forward * bulletSpeed, ForceMode.Impulse);
        //bullet.GetComponent<Bullet>().damage = weapon.GetComponent<Weapon>().damage;
        //player.GetComponent<PlayerStatus>().TakeDamage(weapomDamage);
    }
}