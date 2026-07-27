using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MasterController.FSM.PlayerFSM
{
    public class PlayerRotationRelativeToCamera : MonoBehaviour
    {
        [field: SerializeField] public GameObject FrontPivot = null;
        [field: SerializeField] public GameObject BackPivot = null;
        [field: SerializeField] public Vector3 cameraPosition;

        private float distanceFront = 0.0f;
        private float distanceBack = 0.0f;

        private bool moveToCamera = false;

        public void Start()
        {
            cameraPosition = GetComponent<Transform>().position;
            DetectDistance();
        }

        void Update()
        {
            distanceFront = Vector3.Distance(FrontPivot.transform.position, cameraPosition);
            distanceBack = Vector3.Distance(BackPivot.transform.position, cameraPosition);
            cameraPosition = GetComponent<Transform>().position;

            DetectDistance();
        }

        public bool DetectDistance()
        {
            if (distanceFront < distanceBack)
                moveToCamera = true;
            else
                moveToCamera = false;

            return moveToCamera;
        }
    }
}
