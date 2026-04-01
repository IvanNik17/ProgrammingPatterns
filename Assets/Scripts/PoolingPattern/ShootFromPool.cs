using UnityEngine;
using UnityEngine.InputSystem;

public class ShootFromPool : MonoBehaviour
{

    [SerializeField] private ObjectPool bulletPool;
    [SerializeField] private float fireRate = 0.1f;
    [SerializeField] private float bulletSpeed = 10f;


    [SerializeField] private float maxDistanceFromGun = 50f;


    private float nextFireTime = 0f;
    private Transform gunTransform;


    public InputAction shootAction;


    void Start()
    {
        gunTransform = transform;

        //shootAction = InputSystem.actions.FindAction("Attack");
    }

    void OnEnable()
    {
        shootAction.Enable();
    }

    void OnDisable()
    {
        shootAction.Disable();
    }


    void Update()
    {
        Debug.Log(shootAction.IsPressed());
        if (shootAction.IsPressed() && Time.time > nextFireTime)
        {
            nextFireTime = Time.time + fireRate; // Set the next fire time
            Shoot();
        }

        
        CheckBulletDistance();
    }



    private void Shoot()
    {
        PooledBullet bullet = bulletPool.GetBullet();
        if (bullet == null) return;

        bullet.transform.position = gunTransform.position; 
        bullet.transform.rotation = gunTransform.rotation;

        // Get the Rigidbody2D component and set velocity
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = (bullet.transform.up + new Vector3(Random.Range(-0.5f, 0.5f), Random.Range(-0.5f, 0.5f), Random.Range(-0.5f, 0.5f)) ) * bulletSpeed; 
        }
    }


    private void CheckBulletDistance()
    {
        
        foreach (PooledBullet bullet in bulletPool.bulletPool)
        {
            if (bullet.gameObject.activeInHierarchy) // Only check active bullets
            {
                // Calculate distance from the gun
                float distanceFromGun = Vector2.Distance(
                    gunTransform.position,
                    bullet.transform.position
                );

                // Deactivate if too far
                if (distanceFromGun > maxDistanceFromGun)
                {
                    bulletPool.ReturnToPool(bullet);
                }
            }
        }
    }
}
