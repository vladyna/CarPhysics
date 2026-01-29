using CarPhysics.Managers;
using Zenject;

namespace CarPhysics.Installers
{
    public class CameraManagerInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.Bind<CameraManager>()
                .FromComponentInHierarchy()
                .AsSingle();
        }
    }
}