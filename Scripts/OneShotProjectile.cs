using UnityEngine;

public class OneShotProjectile : MonoBehaviour
{
    public float lifeTime = 5f;

    void Start()
    {
        Destroy(gameObject, lifeTime); 
    }

    void OnCollisionEnter(Collision c)
    {
        
        var target = c.collider.GetComponentInParent<EnemyHealth>();
        if (target != null)
            target.Kill();   

        Destroy(gameObject); 
    }
}
