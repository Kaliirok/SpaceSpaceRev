using System.Collections;
using System.Diagnostics.Eventing.Reader;
using System.IO.Ports;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Pool;
using UnityEngine.Pool;
using System.Collections;
using static UnityEngine.RuleTile.TilingRuleOutput;
public class Player1Movement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
        public float moveSpeed1 = 5f;
        private Rigidbody2D rb1;
        private Vector2 moveInpu1t;
        public float degrees = 10f;
        public float xbound;
        public float ybound;

  

public GameObject missliePre;            // This is all missle stuff
public float fireCooldown = 0.3f;
public float missleLifetime = 3f;
private IObjectPool<GameObject> misslePool;
private float nextFireTime;
//This is all ardino stuff
SerialPort serial = new SerialPort("COM3", 9600);
        private bool movePlayer1LeftCoverLight = false;
        private bool movePlayer1RightCoverLight = false;
        private bool shootPlayer1CoverLight = false;
    public static bool movePlayer2Left = false;
    public static bool movePlayer2Right = false;
    public static bool shootPlayer2 = false;
    public static string latest;
    void Start()
    {
        //Used video for ardino
            rb1 = GetComponent<Rigidbody2D>();
            serial.ReadTimeout = 50;
            try
            {
                serial.Open();
                Debug.Log("Here");
            }
            catch (System.Exception e)
            {
                Debug.LogError("Could not open serial port: " + e.Message);
            }
    }
    

void Awake()
{
    misslePool = new ObjectPool<GameObject>(() => Instantiate(missliePre), m => m.SetActive(true), m => m.SetActive(false), m => Destroy(m), true, 10, 30);
}

public void fireMissile()
{
        //So we can't shoot everytime
        if (Time.time < nextFireTime)
        {
            return;
        }
    nextFireTime = Time.time + fireCooldown;

    GameObject missle = misslePool.Get();
    missle.GetComponent<Missle>().Pool = misslePool;
    Rigidbody2D mrb = missle.GetComponent<Rigidbody2D>();

    
    missle.transform.SetPositionAndRotation(transform.position + transform.up, transform.rotation);
    mrb.position = missle.transform.position;      
    mrb.rotation = transform.eulerAngles.z;
    mrb.angularVelocity = 0f;

   
    mrb.linearVelocity = transform.up * 20;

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


// Update is called once per frame
void FixedUpdate()
        {
            rb1.linearVelocity = moveInpu1t * moveSpeed1;
            if (movePlayer1RightCoverLight==true || Keyboard.current.dKey.isPressed)
            {
                transform.Rotate(0, 0, -degrees);
            }
            if (movePlayer1LeftCoverLight==true || Keyboard.current.aKey.isPressed)
            {
                transform.Rotate(0, 0, degrees);
            }


            transform.Translate(Vector3.up * moveSpeed1);
            //rb.AddForce(-transform.up * moveforce);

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
        if (serial != null && serial.IsOpen)
        {
            try
            {
                latest = null;
                while (serial.BytesToRead > 0)
                    latest = serial.ReadLine().Trim();
                    
                if (latest != null)
                {
                    Debug.Log("Serial: " + latest);   
                    
                    if (latest.Contains('a'))
                    {
                        movePlayer1LeftCoverLight = true;
                    }
                    else 
                    {
                        movePlayer1LeftCoverLight = false;
                    }
                    if (latest.Contains('d'))
                    {
                        movePlayer1RightCoverLight = true;
                    }
                    else
                    {
                        movePlayer1RightCoverLight = false;
                    }
                    if (latest.Contains('w'))
                    {
                        shootPlayer1CoverLight = true;
                    }
                    else
                    {
                        shootPlayer1CoverLight = false;
                    }


                    //Player 2 Vars
                    if (latest.Contains('l'))
                    {
                        movePlayer2Left = true;
                    }
                    else
                    {
                        movePlayer2Left = false;
                    }
                    if (latest.Contains('r'))
                    {
                        movePlayer2Right = true;
                    }
                    else
                    {
                        movePlayer2Right = false;
                    }
                    if (latest.Contains('s'))
                    {
                        shootPlayer2 = true;
                    }
                    else
                    {
                        shootPlayer2 = false;
                    }

                }
            }
            catch (System.TimeoutException) { }
        }

        //HHHHHHHHAAAAAAAAHAHAHAHAHAH
        if (5 == 0)
        {
            //do nothing
        }

        //Change w not bool so thingy 

        if (shootPlayer1CoverLight==true || Keyboard.current.wKey.isPressed)
        {
            fireMissile();
        }
        }
        
    private void OnCollisionEnter2D(Collision2D collision)
    {
       // Debug.Log("Hit: " + collision.gameObject.name + " tag: " + collision.gameObject.tag);
        if (collision.gameObject.CompareTag("player2Shooter"))
        {
            Debug.Log("Hit: with player shoot " + collision.gameObject.name + " tag: " + collision.gameObject.tag);
            //damage = false;
            gameObject.SetActive(false);
        }

    }
   
  
    private void OnApplicationQuit()
    {
        serial.Close();
    }

}
