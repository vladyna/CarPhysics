using CarPhysics.Managers;
using CarPhysics.Managers.Abstractions;
using Zenject;

namespace CarPhysics.Installers
{
    public class GameManagerInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.Bind<IGameManager>().To<GameManager>().AsSingle().NonLazy();
        }
    }
}