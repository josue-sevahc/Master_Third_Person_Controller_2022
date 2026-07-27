using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotationDirectionalLight : MonoBehaviour
{
    public bool blackSunInSky = false;

    [field: SerializeField] public Transform SunPivot = null;
    [field: SerializeField] public Transform SunPivotInvert = null;
    [field: SerializeField] public Transform BlackSunPivot = null;

    [field: SerializeField] public GameObject SunLight = null;
    [field: SerializeField] public GameObject BlackSunLight = null;

    [field: SerializeField] public Transform CenterMapPivot;
    [field: SerializeField] public Transform DirectionalPosition;

    private float distanceSun = 0.0f;
    private float distanceBlackSun= 0.0f;

    void Start()
    {
        DirectionalPosition = DirectionalPosition.GetComponent<Transform>();
    }

    void Update()
    {
        distanceSun = Vector3.Distance(SunPivot.position, CenterMapPivot.position);
        distanceBlackSun = Vector3.Distance(BlackSunPivot.position, CenterMapPivot.position);

        SunActive(DetectDistance());
    }
    public bool DetectDistance()
    {
        if (distanceSun > distanceBlackSun)
        {
            blackSunInSky = true;
        }
        else if (distanceSun < distanceBlackSun)
        {
            blackSunInSky = false;
        }
        else if (BlackSunPivot.rotation.x == 44.5f)
        {
            Debug.Log("Meia Noite");
        }
        return blackSunInSky;
    }

    void SunActive(bool blackSunActive)
    {
        Quaternion SunLightRotation;
        Quaternion BlackSunLightRotation;

        //Debug.Log(SunLightRotation);
        if (blackSunActive)
        {
            BlackSunLight.SetActive(true);
            BlackSunLightRotation = BlackSunPivot.transform.rotation;
            DirectionalPosition.rotation = Quaternion.Slerp(DirectionalPosition.rotation, BlackSunLightRotation, Time.deltaTime * 5);

            if (BlackSunLight.GetComponent<Light>().intensity < 1.0f)
            {
                BlackSunLight.GetComponent<Light>().intensity += 0.05f * Time.deltaTime;
            }
            else
            {
                BlackSunLight.GetComponent<Light>().intensity = 1.0f;
            }
            SunLight.GetComponent<Light>().intensity -= 0.1f * Time.deltaTime;

            if (SunLight.GetComponent<Light>().intensity <= 0)
            {
                SunLight.SetActive(false);
                SunLight.GetComponent<Light>().intensity = 0.0f;
            }
        }
        else if (!blackSunActive)
        {
            SunLight.SetActive(true);
            SunLightRotation = SunPivot.transform.rotation;

            DirectionalPosition.rotation = Quaternion.Slerp(DirectionalPosition.rotation, SunLightRotation, Time.deltaTime * 5);

            if (SunLight.GetComponent<Light>().intensity < 1.0f)
            {
                SunLight.GetComponent<Light>().intensity += 0.05f * Time.deltaTime;
            }
            else
            {
                SunLight.GetComponent<Light>().intensity = 1.0f;
            }

            BlackSunLight.GetComponent<Light>().intensity -= 0.1f * Time.deltaTime;

            if (BlackSunLight.GetComponent<Light>().intensity <= 0)
            {
                BlackSunLight.SetActive(false);
                BlackSunLight.GetComponent<Light>().intensity = 0.0f;
            }
            //SunLight.GetComponent<Light>().intensity = 0.6f;
            //BlackSunLight.SetActive(false);
            //DirectionalLight.color = new Color(139f, 209f, 202f);
        }
    }

    bool DelayDisableLight()
    {
        bool TimeOut = false;
        return TimeOut;
    }
}
