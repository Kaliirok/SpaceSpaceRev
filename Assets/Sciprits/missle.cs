using UnityEngine;
using UnityEngine.Pool;

public class Missle : MonoBehaviour
{
    public IObjectPool<GameObject> Pool;
    public float lifetime = 3f;
    private Rigidbody2D rb;

    void Awake() {
        rb = GetComponent<Rigidbody2D>(); 
    }

    public void Launch(Vector3 pos, Quaternion rot, float speed)
    {
        transform.SetPositionAndRotation(pos, rot);
      //  rb.angularVelocity = 0f;
        rb.linearVelocity = transform.up * speed;   
        CancelInvoke();
        Invoke(nameof(Despawn), lifetime);          
    }

    void Despawn()
    {
        if (gameObject.activeSelf)
        {
            Pool.Release(gameObject);
        }
    }

    //If collides with anything despawn so it should go back in pool
    void OnCollisionEnter2D(Collision2D collision) {
        if (collision.gameObject.CompareTag("obs"))
        {
            Debug.Log("Hit: with player shoot " + collision.gameObject.name + " tag: " + collision.gameObject.tag);
            //damage = false;
            //WHY DON'T you go back in pool!!!
            Despawn();
        }
        
    }
}