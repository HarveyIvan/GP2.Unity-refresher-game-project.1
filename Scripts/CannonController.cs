using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CannonController : MonoBehaviour
{
    [Header("Projectile Settings")]
    public GameObject projectilePrefab;
    public Transform projectileSpawnPoint;
    public float launchAcceleration = 10f;
    public float initialVelocity = 5f;

    void Update()
    {
        
        if (Input.GetKeyDown(KeyCode.Space))
        {
            FireProjectile();
        }
    }

    void FireProjectile()
    {
        
        if (projectilePrefab == null || projectileSpawnPoint == null)
        {
            Debug.LogError("Missing projectilePrefab or projectileSpawnPoint!");
            return;
        }

        
        float spawnOffset = 0.6f;
        Vector3 spawnPos = projectileSpawnPoint.position + projectileSpawnPoint.forward * spawnOffset;
        Quaternion spawnRot = projectileSpawnPoint.rotation;

        
        GameObject projectile = Instantiate(projectilePrefab, spawnPos, spawnRot);

        
        Collider bulletCol = projectile.GetComponent<Collider>();
        Collider cannonCol = GetComponent<Collider>();
        if (bulletCol != null && cannonCol != null)
        {
            Physics.IgnoreCollision(bulletCol, cannonCol);
        }

        
        if (bulletCol != null)
        {
            foreach (var childCollider in GetComponentsInChildren<Collider>())
            {
                Physics.IgnoreCollision(bulletCol, childCollider);
            }
        }

        
        Rigidbody rb = projectile.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

            float v = initialVelocity + launchAcceleration * 1f; 
            Vector3 launchDir = projectileSpawnPoint.forward * v;

            Debug.Log("Launching with impulse: " + launchDir);
            rb.velocity = launchDir; 
        }
        else
        {
            Debug.LogWarning("Projectile prefab has no Rigidbody — it won’t move!");
        }
    }
}

