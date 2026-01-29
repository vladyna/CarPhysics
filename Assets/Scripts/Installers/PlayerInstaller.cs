using Zenject;
using CarPhysics.Input;

namespace CarPhysics.Installers
{
    public class PlayerInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.Bind<InputFactory>().AsSingle();
        }
    }
}