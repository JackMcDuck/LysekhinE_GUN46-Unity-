using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Zenject;

public class InputManager : MonoBehaviour
{
    private Controls.GameActions _controls;
    private SceneController _sceneController;
    [SerializeField] private Image _restartBG;
    private float _restartTimer = 2f;



    // Start is called before the first frame update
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

    // Update is called once per frame
    void Update()
    {
        
    }

    [Inject]
    private void Construct(Controls.GameActions controls, SceneController sceneController)
    {
        _controls = controls;
        _sceneController = sceneController;
        Debug.Log($"Injected {_sceneController}");
    }
}
