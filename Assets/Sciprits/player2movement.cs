using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Pool;

public class player2movement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float moveSpeed1 = 5f;
    private Rigidbody2D rb1;
    private Vector2 moveInpu1t;
    public float degrees = 10f;
    public float xbound;
    public float ybound;

    public GameObject missliePre;            // This is all missle stuff
    public float fireCoolDown = 0.3f;
    public float missleLifetime = 3f;
    private IObjectPool<GameObject> misslePool;
    private float nextFireTime;
    void Start()
    {
        rb1 = GetComponent<Rigidbody2D>();
    }


    void Awake()
    {
        misslePool = new ObjectPool<GameObject>(() => Instantiate(missliePre),m => m.SetActive(true),m => m.SetActive(false),m => Destroy(m),true, 10, 30);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        rb1.linearVelocity = moveInpu1t * moveSpeed1;
        rb1.linearVelocity = moveInpu1t * moveSpeed1;
        if (Player1Movement.movePlayer2Right == true || Keyboard.current.rightArrowKey.isPressed)
        {
            transform.Rotate(0, 0, degrees);
        }
        if (Player1Movement.movePlayer2Left == true || Keyboard.current.leftArrowKey.isPressed)
        {
            transform.Rotate(0, 0, -degrees);
        }


        transform.Translate(-Vector3.up*moveSpeed1);
        //rb.AddForce(-transform.up * moveforce);

        //wrap around for x
        if (transform.position.x > xbound)
        {
            transform.position = new Vector3(-xbound + 1, transform.position.y, transform.position.z);
        }
        if (transform.position.x < -xbound)
        {
            transform.position = new Vector3(xbound - 1, transform.position.y, transform.position.z);
        }

        //wrap around the screen y
        if (transform.position.y > ybound)
        {
            transform.position = new Vector3(transform.position.x, -ybound + 1, transform.position.z);
        }
        if (transform.position.y < -ybound)
        {
            transform.position = new Vector3(transform.position.x, ybound - 1, transform.position.z);
        }


    }
    private void Update()
    {
        if (Player1Movement.shootPlayer2==true || Keyboard.current.upArrowKey.isPressed)
        {
            fireMissile();
        }
    }
    public void fireMissile()
    {
        //GameObject missle = Instantiate(missliePre, transform.position + transform.up, transform.rotation);
        //missle.GetComponent<Rigidbody2D>().linearVelocity = transform.up * 20;
        if (Time.time < nextFireTime)
        {
            return;
        }
        nextFireTime = Time.time + fireCoolDown;

        GameObject missle = misslePool.Get();
        missle.GetComponent<Missle>().Pool = misslePool;
        Rigidbody2D mrb = missle.GetComponent<Rigidbody2D>();

       //Changed cause for some reason the sprit was backwards
        missle.transform.SetPositionAndRotation(transform.position - transform.up, transform.rotation);
        mrb.position = missle.transform.position;      
        mrb.rotation = transform.eulerAngles.z;
        mrb.angularVelocity = 0f;

       //Changed cause the sprit was backwards
        mrb.linearVelocity = -transform.up * 20;

        //clears any trail from the missle previously
        TrailRenderer trail = missle.GetComponent<TrailRenderer>();
        if (trail != null)
        {
            trail.Clear();
        }

        StartCoroutine(ReleaseMissle(missle));
}

    IEnumerator ReleaseMissle(GameObject missle)
    {
        yield return new WaitForSeconds(missleLifetime);
        if (missle != null && missle.activeSelf)
        {
            misslePool.Release(missle);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision.gameObject.CompareTag("player1Shooter"))
        {
            //damage = false;
            gameObject.SetActive(false);
        }

    }
}
