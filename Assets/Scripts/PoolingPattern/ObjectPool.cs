using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    [SerializeField] private PooledBullet bulletPrefab;
    [SerializeField] private int poolSize = 20;
    public List<PooledBullet> bulletPool = new List<PooledBullet>();



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetupPool();
    }

    private void SetupPool()
    {
        for (int i = 0; i < poolSize; i++)
        {
            PooledBullet newBullet = Instantiate(bulletPrefab);
            newBullet.gameObject.SetActive(false);
            bulletPool.Add(newBullet);
        }
    }


    public PooledBullet GetBullet()
    {
        // inactive bullet in the list
        foreach (PooledBullet bullet in bulletPool)
        {
            if (!bullet.gameObject.activeInHierarchy)
            {
                bullet.gameObject.SetActive(true);
                return bullet;
            }
        }

        // If no inactive bullets are found, create a new one
        Debug.LogWarning("Pool is empty! Creating a new bullet.");
        PooledBullet newBullet = Instantiate(bulletPrefab);
        bulletPool.Add(newBullet);
        return newBullet;
    }

    public void ReturnToPool(PooledBullet bullet)
    {
        bullet.Release(); // Call Release() to deactivate the bullet
    }

}
