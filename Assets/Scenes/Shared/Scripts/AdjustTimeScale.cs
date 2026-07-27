using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using TMPro;


public class AdjustTimeScale : MonoBehaviour
{
    //public TextMeshProUGUI textMesh;
    public Text textMesh;
    private void Start()
    {
        //textMesh = GetComponent<TextMeshProUGUI>();
        textMesh.text = "Time Scale : " + System.Math.Round(Time.timeScale, 2);
    }

    void Update()
    {
        if (Input.GetAxis("Mouse ScrollWheel") > 0f)
        {
            if (Time.timeScale < 1.0F)
            {
                Time.timeScale += 0.1f;
            }
               
            Time.fixedDeltaTime = 0.02F * Time.timeScale;

            if (textMesh != null)
            {
                textMesh.text = "Time Scale : " + System.Math.Round(Time.timeScale, 2);
            }
          
        }
        else if (Input.GetAxis("Mouse ScrollWheel") < 0f)
        {
            if (Time.timeScale >= 0.2F)
            {
                Time.timeScale -= 0.1f;
            }
                
            Time.fixedDeltaTime = 0.02F * Time.timeScale;

            if (textMesh != null)
            {
                textMesh.text = "Time Scale : " + System.Math.Round(Time.timeScale, 2);
            }
        }
    }

    void OnApplicationQuit()
    {
        Time.timeScale = 1.0F;
        Time.fixedDeltaTime = 0.02F;
    }
}