using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class atributos : MonoBehaviour
{
    
    [Header("Configurações do Player")]

    /*
    [SerializeField] [Range(2.0f, 20.0f)]
    [Tooltip("Define a velocidade do Player")]

    private float velocidadePlayer = 2.0f;
    */
    [SerializeField]
    [Range(0, 100)]
    [Tooltip("Vida do Player")]
    
    private int vidaPlayer = 15;

    void Start()
    {
        vidaPlayer = 10;
    }

    void Update()
    {
        Debug.Log(vidaPlayer);
    }

}
