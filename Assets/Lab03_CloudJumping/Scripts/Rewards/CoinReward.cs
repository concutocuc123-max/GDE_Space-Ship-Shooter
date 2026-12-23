namespace Lab03
{
    public class CoinReward : RewardBase
    {
        protected override void ApplyReward(PlayerStats stats)
        {
            CloudGameManager.Instance?.AddCoins(_Amount);
        }
    }
}