using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SunFlames : MonoBehaviour
{
    //public ParticleSystem BlackFlameEffet;
    public ParticleSystem FlameEffet;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //BlackFlameEffet.Emit(2000);
        FlameEffet.Emit(1000);
    }
}
