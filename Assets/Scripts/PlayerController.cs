using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    float horizontalInput;
    const float speed= 10f;
    const float  xRange = 15f;

    [SerializeField]
    GameObject food;


    float timePassed = 0f;
    const float timeLimit = 0.5f;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timePassed += Time.deltaTime;
        horizontalInput = Input.GetAxis("Horizontal");

        
        if(!(transform.position.x > xRange && horizontalInput > 0) && !(transform.position.x < -xRange && horizontalInput < 0))
        {
        transform.Translate(new Vector3(horizontalInput, 0f, 0f) * Time.deltaTime * speed);
        }

        if (Input.GetKeyDown(KeyCode.Space) && timePassed>timeLimit) {
            Instantiate(food, transform.position, Quaternion.identity);
            timePassed = 0f;
        }
    }
}
