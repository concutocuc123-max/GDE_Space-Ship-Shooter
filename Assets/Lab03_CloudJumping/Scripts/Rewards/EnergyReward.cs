namespace Lab03
{
    public class EnergyReward : RewardBase
    {
        protected override void ApplyReward(PlayerStats stats)
        {
            stats.AddEnergy(_Amount);
        }
    }
}