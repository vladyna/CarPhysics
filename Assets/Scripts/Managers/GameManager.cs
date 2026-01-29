using CarPhysics.Managers.Abstractions;
namespace CarPhysics.Managers
{
    public class GameManager : IGameManager
    {
        public bool IsMultiplayer { get; private set; } = false;
        public bool IsHost { get; private set; } = true;
        public bool MpStarted { get; private set; } = false;

        public void SetSinglePlayer()
        {
            IsMultiplayer = false;
            IsHost = true;
            MpStarted = false;
        }

        public void SetHostMP()
        {
            IsMultiplayer = true;
            IsHost = true;
            MpStarted = true;
        }

        public void SetClientMP()
        {
            IsMultiplayer = true;
            IsHost = false;
            MpStarted = true;
        }
    }

}
