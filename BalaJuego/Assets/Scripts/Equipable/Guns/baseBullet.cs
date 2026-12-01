public class baseBullet : EffectSource
{
    public void grabBullet(PlayerInteractor player)
    {
        player.shoot.addBullets(1);
        player.getBullet();
        Destroy(gameObject);

    }
}