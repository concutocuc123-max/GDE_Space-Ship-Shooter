namespace Lab03
{
    public interface ICloudEffect
    {
        void OnPlayerLand(CloudPlatform cloud, PlayerMover player);
        void OnPlayerLeave(CloudPlatform cloud, PlayerMover player);
    }
}