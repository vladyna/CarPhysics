using CarPhysics.Input.Abstractions;
using CarPhysics.Managers.Abstractions;

namespace CarPhysics.Input
{
    public class InputFactory
    {
        private readonly IGameManager _gameManager;

        public InputFactory(IGameManager gameManager)
        {
            _gameManager = gameManager;
        }

        public ICharacterInput CreateCharacterInput(bool isOwner)
        {
            if (_gameManager.IsMultiplayer)
            {
                if (isOwner)
                {
                    return new LocalCharacterInput();
                }
                
                return new NetworkCharacterInput();
            }
            
            return new LocalCharacterInput();
        }

        public IVehicleInput CreateVehicleInput(bool isOwner)
        {
            if (_gameManager.IsMultiplayer)
            {
                if (isOwner)
                {
                    return new LocalVehicleInput();
                }
                
                return new NetworkVehicleInput();
            }
            
            return new LocalVehicleInput();
        }

        public IReadableCharacterInput CreateReadableCharacterInput()
        {
            return new LocalCharacterInput();
        }

        public IReadableVehicleInput CreateReadableVehicleInput()
        {
            return new LocalVehicleInput();
        }
    }
}
