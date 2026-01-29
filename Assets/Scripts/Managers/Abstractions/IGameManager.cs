namespace CarPhysics.Managers.Abstractions
{
    public interface IGameManager
    {
        bool IsMultiplayer { get; }
        bool IsHost { get; }
        bool MpStarted { get; }

        void SetSinglePlayer();
        void SetHostMP();
        void SetClientMP();
    }
}

