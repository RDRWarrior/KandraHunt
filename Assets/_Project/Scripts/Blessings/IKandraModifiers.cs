namespace CosmereHunt.Blessings
{
    public interface IKandraModifiers
    {
        bool AwarenessTrackInquisitors { get; }
        int KnifeHitsToDie { get; }
        float TaskSpeedMultiplier { get; }
        bool ImmuneToReveal { get; }
    }
}
