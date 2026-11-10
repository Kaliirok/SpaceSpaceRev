using UnityEngine;
using UnityEngine.InputSystem;

public class Player1Movement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
        public float moveSpeed1 = 5f;
        private Rigidbody2D rb1;
        private Vector2 moveInpu1t;
        public float degrees = 10f;
        public float xbound;
        public float ybound;
        public GameObject missliePre;
        void Start()
        {
            rb1 = GetComponent<Rigidbody2D>();
        }

        // Update is called once per frame
        void FixedUpdate()
        {
            rb1.linearVelocity = moveInpu1t * moveSpeed1;
            if (Keyboard.current.dKey.isPressed)
            {
                transform.Rotate(0, 0, -degrees);
            }
            if (Keyboard.current.aKey.isPressed)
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
            if (Keyboard.current.wKey.wasPressedThisFrame)
            {
                fireMissile();
            }
        }
        public void fireMissile()
        {
            GameObject missle = Instantiate(missliePre, transform.position + transform.up, transform.rotation);
            missle.GetComponent<Rigidbody2D>().linearVelocity = transform.up * 20;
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

}
