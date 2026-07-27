using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Recursos : MonoBehaviour
{
    private bool activatedGame = false;

    // Start is called before the first frame update
    void Start()
    {
        activatedGame = Application.isPlaying;
    }

    // Update is called once per frame
    void Update()
    {
        if (activatedGame == true)
        {
            bool focus = true;
            OnApplicationFocus(focus);
        }
    }

    // Oculta o cursor enquanto o game estiver em Foco
    private void OnApplicationFocus(bool focus)
    {
        if (focus)
        {
            Cursor.lockState = CursorLockMode.Locked;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
        }

    }
}
