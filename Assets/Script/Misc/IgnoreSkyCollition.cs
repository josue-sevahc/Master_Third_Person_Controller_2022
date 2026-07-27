using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IgnoreSkyCollition : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Physics.IgnoreLayerCollision(3, 8, true);
        Physics.IgnoreLayerCollision(6, 8, true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
