namespace Lab03
{
    public class HealthReward : RewardBase
    {
        protected override void ApplyReward(PlayerStats stats)
        {
            stats.Heal(_Amount);
        }
    }
}