using UnityEngine;

public class test : MonoBehaviour
{
    [Header("Movement")]
    public int speed;
    public int jumpPower;



    private Vector3 movement;
    private Rigidbody rb;
    private double tests;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {

        movement.x = Input.GetAxis("Horizontal");
        movement.z = Input.GetAxis("Vertical");

        if (Input.GetKey(KeyCode.Space)){
            tests = jumpPower;
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector3(movement.x * speed,(float) tests, movement.z * speed);
        if(tests > -20 ) 
        {
            tests = tests - 5;
        }

        
    }
}



