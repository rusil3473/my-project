using UnityEngine;

public class MoveForward : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    //Rigidbody rb;
    [SerializeField]
    float speed=40f;
    void Start()
    {
        //rb=GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        //rb.linearVelocity=new Vector3(0f,0f,speed);
        transform.Translate(Vector3.forward * Time.deltaTime * speed);


    }

  
}
