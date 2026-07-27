using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActiveRotationLights : MonoBehaviour
{
    public bool blackSunInSky = false;
    [field: SerializeField] public GameObject SunLight = null;
    [field: SerializeField] public GameObject BlackSunLight = null;
    [field: SerializeField] public GameObject SunPivot = null;
    [field: SerializeField] public GameObject BlackSunPivot = null;
    [field: SerializeField] public GameObject CenterMapPivot = null;

    private float distanceSun = 0.0f;
    private float distanceBlackSun= 0.0f;
    private Vector3 CenterMapPosition;

    void Update()
    {
        CenterMapPosition = CenterMapPivot.transform.position;
        distanceSun = Vector3.Distance(SunPivot.transform.position, CenterMapPosition);
        distanceBlackSun = Vector3.Distance(BlackSunPivot.transform.position, CenterMapPosition);
        SunActive(DetectDistance());
    }
    public bool DetectDistance()
    {
        if (distanceSun > distanceBlackSun)
        {
            blackSunInSky = true;
        }
        else
        {
            blackSunInSky = false;
        }
        return blackSunInSky;
    }

    void SunActive(bool blackSunActive)
    {
        if (blackSunActive)
        {
            SunLight.SetActive(false);
            BlackSunLight.SetActive(true);
        }
        else
        {
            SunLight.SetActive(true);
            BlackSunLight.SetActive(false);
        }
    }
}
