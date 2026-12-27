using UnityEngine;

public class baseBullet : EffectSource
{
    public void grabBullet(PlayerInteractor player)
    {
        print("grav");
        player.shoot.addBullets(1);
        player.getBullet();
        Destroy(gameObject);

    }
    

}
