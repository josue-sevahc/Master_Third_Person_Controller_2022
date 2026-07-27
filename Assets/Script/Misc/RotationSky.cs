using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RotationSky : MonoBehaviour
{
    [Header("Planet Time Day")]
    private float currentDayCounter = 0;
    public Text dayCurrentText;
    public Text remainingDayTimeText;
    public Text dayTimeText;
    public Text dayTimeMinText;
    public Text dayTimeSecText;

    [Header("Real Time Day")]
    private float minuteTime = 6f;
    public Text minutesLeftText;
    public Text secondsLeftText;

    // Input Object Data
    [field: SerializeField] private Transform centerOrbitPivotRotation;
    [field: SerializeField] private Transform rotationSunAround = null;

    // HUD variables
    public Text currentDegreesText;

    // Final Values variables
    private Vector3 rotation = new Vector3(0f, 1f, 0f);
    private float orbitSpeed; // velocidade de rotação em graus por segundo

    // Time variables
    [field: SerializeField, Range(0f, 360f)] private int inputInitialDayTimeOrbitDegrees;
    private float initialDayTimeOrbitDegreesFloat;

    [field: SerializeField, Range(1f, 60f)] private int dayTimeMinutes = 1;

    private float currentDegreesOrbit;



    public float speedRotationSkyBox = 0.5f;
    public float scaleTime;

    // Start is called before the first frame update
    void Start()
    {
        initialDayTimeOrbitDegreesFloat = CalculateInitialDayTime();
    }

    // Update is called once per frame
    void Update()
    {
        scaleTime = (Time.deltaTime * minuteTime) / dayTimeMinutes;
        CalculateRemainingTime();
        //CalculatePlanetTime(30);

        rotationSunAround.transform.Rotate(CalculateDayTimeDuration() * rotation);
        RenderSettings.skybox.SetFloat("_Rotation", -Time.time * speedRotationSkyBox);
    }
    float CalculateDayTimeDuration()
    {
        float orbitAmount; // calcular quantidade de rotação para este frame
        initialDayTimeOrbitDegreesFloat -= scaleTime;
        if (initialDayTimeOrbitDegreesFloat < 0f)
        {
            initialDayTimeOrbitDegreesFloat = 359f;
        }
        orbitSpeed = 360.0f / (dayTimeMinutes * 60.0f);
        orbitAmount = orbitSpeed * Time.deltaTime;
        return orbitAmount;
    }

    float CalculateInitialDayTime()
    {
        Quaternion initialDayTimeOrbit = Quaternion.Inverse(centerOrbitPivotRotation.rotation);
        initialDayTimeOrbitDegreesFloat = initialDayTimeOrbit.eulerAngles.y;
        currentDegreesOrbit = 360f - initialDayTimeOrbitDegreesFloat;

        return currentDegreesOrbit;
    }

    // função para calcular o tempo restante para a conclusão de uma volta completa
    void CalculateRemainingTime()
    {
        float totalRotationTime = dayTimeMinutes * 60.0f; // tempo total de rotação em segundos
        float elapsedRotationTime = rotationSunAround.rotation.eulerAngles.y / orbitSpeed; // tempo de rotação decorrido em segundos
        float remainingRotationTime = totalRotationTime - elapsedRotationTime; // tempo de rotação restante em segundos
        int remainingTotalTime = Mathf.FloorToInt(remainingRotationTime / dayTimeMinutes); // minutos restantes
        int remainingMinutes = Mathf.FloorToInt(remainingRotationTime / 60.0f); // minutos restantes
        int remainingSeconds = Mathf.FloorToInt(remainingRotationTime % 60.0f); // segundos restantes

        int DegreFloatIntText = Mathf.FloorToInt(initialDayTimeOrbitDegreesFloat);

        currentDegreesText.text = ("Degres : " + DegreFloatIntText);
        dayCurrentText.text = ("Day : " + currentDayCounter);
        remainingDayTimeText.text = ("Real Time left : " + remainingTotalTime);
        minutesLeftText.text = ("Sec : " + remainingMinutes);
        secondsLeftText.text = ("Sec : " + remainingSeconds);

        // chamar CalculatePlanetTime com o tempo de rotação restante em segundos
        //CalculatePlanetTime(30, 0, 0, remainingRotationTime);
        CalculatePlanetTime((int)remainingRotationTime * 10);
    }

    // função para calcular o tempo restante para a conclusão de uma volta completa
    void CalculatePlanetTime(int seconds)
    {
        int hours = Mathf.FloorToInt(seconds / 30.0f); // horas
        int minutes = Mathf.FloorToInt((seconds % 120) / 3); // minutos
        int remainingSeconds = Mathf.FloorToInt(seconds % 120); // segundos

        dayTimeText.text = ("Planet Time: " + hours + " h");
        dayTimeMinText.text = (": " + minutes + " min");
        dayTimeSecText.text = ("Sec : " + remainingSeconds);
    }

    /*
    void CalculatePlanetTime(int hours, int minutes, int seconds, float remainingRotationTime)
    {
        int totalSeconds = hours * 3600 + minutes * 60 + seconds; // converter o tempo fictício em segundos
        totalSeconds += (int)remainingRotationTime; // adicionar o tempo de rotação restante em segundos

        int remainingHours = Mathf.FloorToInt(totalSeconds / 3600.0f); // horas
        int remainingMinutes = Mathf.FloorToInt((totalSeconds % 3600) / 60.0f); // minutos
        int remainingSeconds = Mathf.FloorToInt(totalSeconds % 60); // segundos

        dayTimeText.text = ("Planet Time: " + remainingHours + " h");
        dayTimeMinText.text = (": " + remainingMinutes + " min");
        dayTimeSecText.text = ("Sec : " + remainingSeconds);
        //Debug.Log("Tempo restante: " + remainingHours + " horas, " + remainingMinutes + " minutos e " + remainingSeconds + " segundos");
    }

    void CalculatePlanetTime(int hours, int minutes, int seconds, float remainingRotationTime)
    {
        int totalSeconds = hours * 3600 + minutes * 60 + seconds; // converter o tempo fictício em segundos
        totalSeconds += (int)remainingRotationTime; // adicionar o tempo de rotação restante em segundos

        int remainingHours = Mathf.FloorToInt(totalSeconds / 3600.0f); // horas
        int remainingMinutes = Mathf.FloorToInt((totalSeconds % 3600) / 60.0f); // minutos
        int remainingSeconds = Mathf.FloorToInt(totalSeconds % 60); // segundos

        dayTimeText.text = ("Planet Time: " + remainingHours + " h");
        dayTimeMinText.text = (": " + remainingMinutes + " min");
        dayTimeSecText.text = ("Sec : " + remainingSeconds);

        //Debug.Log("Tempo restante: " + remainingHours + " horas, " + remainingMinutes + " minutos e " + remainingSeconds + " segundos");
    }

    void CalculatePlanetTime(int seconds)
    {
        int hours = Mathf.FloorToInt(seconds / 30.0f); // horas
        int minutes = Mathf.FloorToInt((seconds % 300) / 3); // minutos
        int remainingSeconds = Mathf.FloorToInt(seconds % 30); // segundos

        dayTimeText.text = ("Planet Time: " + hours + " h");
        dayTimeMinText.text = (": " + minutes + " min");
        dayTimeSecText.text = ("Sec : " + remainingSeconds);
    }
    
    void CalculatePlanetTime(int seconds)
    {
        float fixedHours = 30f;
        int hours = Mathf.FloorToInt(seconds / fixedHours); // horas
        int minutes = Mathf.FloorToInt((hours % fixedHours) * 10); // minutos
        int remainingSeconds = Mathf.FloorToInt(minutes % fixedHours * 100); // segundos

        dayTimeText.text = ("Planet Time: " + hours + " h");
        dayTimeMinText.text = (": " + minutes + " min");
        dayTimeSecText.text = ("Sec : " + remainingSeconds);
    }

    void CalculatePlanetTime(int seconds)
    {
        int hours = Mathf.FloorToInt(seconds / 3600.0f); // horas
        int minutes = Mathf.FloorToInt((seconds % 3600) / 60.0f); // minutos
        int remainingSeconds = Mathf.FloorToInt(seconds % 60); // segundos

        dayTimeText.text = ("Planet Time: " + hours + " h");
        dayTimeMinText.text = (": " + minutes + " min");
        dayTimeSecText.text = ("Sec : " + remainingSeconds);

        Debug.Log("Tempo restante: " + hours + " horas, " + minutes + " minutos e " + remainingSeconds + " segundos");
    }
    }*/

}