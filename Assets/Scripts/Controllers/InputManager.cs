using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class InputManager : MonoBehaviour
{
    [SerializeField] private SceneController _sceneController;
    [SerializeField] private Image _restartBG;
    private Controls.GameActions _controls;
    private float _restartTimer = 2f;

    private void Awake()
    {
        _controls = new Controls().Game;
        _controls.Enable();
    }


    private void Start()
    {
        _controls.Restart.performed += OnRestartPerformed;
        _controls.Restart.canceled += OnRestartCanceled;
        _restartBG.fillAmount = 0f;
    }

    private void OnDestroy()
    {
        _controls.Restart.performed -= OnRestartPerformed;
        _controls.Restart.canceled -= OnRestartCanceled;
        _controls.Disable();
    }

    private void OnRestartCanceled(InputAction.CallbackContext context)
    {
        StopAllCoroutines();
        _restartBG.fillAmount = 0f;
    }

    private void OnRestartPerformed(InputAction.CallbackContext context)
    {
        StartCoroutine(Restarter());
    }

    private IEnumerator Restarter()
    {
        Debug.Log("Coroutine started");
        for (float i = 0; i < _restartTimer; i += Time.deltaTime)
        {
            _restartBG.fillAmount = i / _restartTimer;
            yield return null;
        }
        _sceneController.RestartScene();
    }


}
