using UnityEngine;
using Cinemachine;
using UnityEngine.InputSystem;

public class CameraControll : MonoBehaviour
{
    private InputControll input;
    public CinemachineFreeLook ThirdPersonView;
    public CinemachineVirtualCamera aimView;
    public CinemachineVirtualCamera topView;
    private int cameraState;

    private void Awake()
    {
        input = new InputControll();
        input.Player.TButton.performed += OnTButtonDown;
        input.Player.Mouse2.started += OnRightMouseButtonDown;
        input.Player.Mouse2.canceled += OnRightMouseButtonUp;
        cameraState = 1;
        aimView.gameObject.SetActive(false);
        //ThirdPersonView.m_TransitionDuration = 2.0f; // Define a duração da transição para 2 segundos
        //aimView.m_TransitionDuration = 0.5f; // Define a duração da transição para 0,5 segundos
    }

    private void OnEnable()
    {
        input?.Enable();
    }

    private void OnDisable()
    {
        input?.Disable();
    }

    private void OnTButtonDown(InputAction.CallbackContext context)
    {
        cameraState = cameraState == 1 ? 0 : 1;

        if (cameraState == 1)
        {
            topView.gameObject.SetActive(false);
            ThirdPersonView.gameObject.SetActive(true);
        }
        else
        {
            ThirdPersonView.gameObject.SetActive(false);
            topView.gameObject.SetActive(true);
        }
    }

    private void OnRightMouseButtonDown(InputAction.CallbackContext context)
    {
        cameraState = 0;
        aimView.gameObject.SetActive(true);
        ThirdPersonView.gameObject.SetActive(false);
    }

    private void OnRightMouseButtonUp(InputAction.CallbackContext context)
    {
        cameraState = 1;
        aimView.gameObject.SetActive(false);
        ThirdPersonView.gameObject.SetActive(true);
    }
}
