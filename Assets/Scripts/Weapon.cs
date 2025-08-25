using UnityEngine;
using System.Collections;

public class Weapon : MonoBehaviour
{
    [Header("Weapon Settings")] public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 0.05f;

    [Header("Weapon Stats")] public int damage = 25;
    public float bulletSpeed = 20f;
    public float spreadAngle = 5f;

    [Header("Controls")] public KeyCode shootKey = KeyCode.Space;

    private float nextFireTime = 0f;

    void Start()
    {
        if (firePoint == null)
        {
            firePoint = transform;
        }
    }

    void Update()
    {
        if (Input.GetKey(shootKey) && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }


    void Shoot()
    {
        if (bulletPrefab != null && firePoint != null)
        {
            Vector3 randomSpread = new Vector3(
                Random.Range(-spreadAngle, spreadAngle),
                Random.Range(-spreadAngle, spreadAngle),
                0f
            );

            Quaternion spreadRotation = firePoint.rotation * Quaternion.Euler(randomSpread);
            GameObject bullet = Instantiate(bulletPrefab, firePoint.position, spreadRotation);
            Bullet bulletScript = bullet.GetComponent<Bullet>();
            Rigidbody bulletRb = bullet.GetComponent<Rigidbody>();

            if (bulletRb != null)
            {
                bulletRb.velocity = spreadRotation * Vector3.forward * bulletSpeed;
            }
            else
            {
                Debug.LogError("Bullet has no Rigidbody component!");
            }

            if (bulletScript != null)
            {
                bulletScript.damage = damage;
            }
            else
            {
                Debug.LogError("Bullet has no Bullet component!");
            }
        }
        else
        {
            if (bulletPrefab == null)
                Debug.LogError("bulletPrefab is null! Assign a bullet prefab in the inspector.");
            if (firePoint == null)
                Debug.LogError("firePoint is null! Assign a fire point transform in the inspector.");
        }
    }
}