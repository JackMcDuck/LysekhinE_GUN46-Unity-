using UnityEngine;
using Zenject;

public class GameInstaller : MonoInstaller
{
    private Controls _controls;
    [SerializeField] private SceneController _sceneController;


    public override void InstallBindings()
    {
        _controls = new Controls();
        _controls.Game.Enable();
        Container.BindInstance(_controls.Game).AsSingle();
        Container.BindInstance(_sceneController).AsSingle();
    }
}
