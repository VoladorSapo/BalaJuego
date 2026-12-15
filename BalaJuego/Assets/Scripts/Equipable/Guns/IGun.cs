using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IGun : IEquipable
{
    public void addBullets(int bul);
    public void setBullets(int bul);

    public bool shoot();

    public void runOutOfBullets();

    public Animator getAnim();
    public int getBullets();

    public void restart();

    public void setShooting(bool _shoot);
    public void spawnBullet();
    public void endShootAnim();

    public void subscribeToGunShoot(Action<int> action);
    public void unsubscribeToGunShoot(Action<int> action);


}
