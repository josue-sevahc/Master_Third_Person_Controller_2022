using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotationSun : MonoBehaviour
{
    Transform rotationSun = null;
    public Vector3 rotation;
    public float velocityRotation;

    // Start is called before the first frame update
    void Start()
    {
        rotationSun = GetComponent<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(Time.deltaTime * velocityRotation * rotation);
    }
}
