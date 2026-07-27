using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RaycastWeapon : MonoBehaviour
{
    private FunctionTimer timer;

    public bool isFiring = false;

    private float fireRate = 0.5f; //determina o tempo entre cada tiro
    private float nextFire = 1f; //armazena o próximo tempo em que pode atirar

    public ParticleSystem muzzleFlash;
    public ParticleSystem hitEffect;

    int raycastLayerMask = ~(1<<3);
    public Transform raycastOrigin;
    public Transform raycastDestination;
    public TrailRenderer tracerEffect;

    Ray ray;
    RaycastHit hitInfo;

    public void StartFiring()
    {
        isFiring = true;
        UpdateFiring();
    }

    public void UpdateFiring()
    {
        float fireTime = Time.time + fireRate;
        if (Time.time > nextFire)
        {
            nextFire = fireTime; //armazena o próximo tempo de tiro
            FireBullet();
        }
    }

    private void FireBullet()
    {
        muzzleFlash.Emit(1);

        ray.origin = raycastOrigin.position;
        ray.direction = raycastDestination.position - raycastOrigin.position;

        var tracer = Instantiate(tracerEffect, ray.origin, Quaternion.identity);
        tracer.AddPosition(ray.origin);
        HitInfoPoint(tracer);
    }

    private void HitInfoPoint(TrailRenderer tracer)
    {
        if (Physics.Raycast(ray, out hitInfo, Mathf.Infinity, raycastLayerMask))
        {
            Debug.DrawLine(ray.origin, hitInfo.point, Color.red);
            hitEffect.transform.position = hitInfo.point;
            hitEffect.transform.forward = hitInfo.normal;
            hitEffect.Emit(1);

            tracer.transform.position = hitInfo.point;
        }
        else
        {
            tracer.transform.position = ray.GetPoint(500f);
        }
    }

    public void StopFiring()
    {
        isFiring = false;
    }
}
