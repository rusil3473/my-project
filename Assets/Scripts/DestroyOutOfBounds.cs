using UnityEngine;

public class DestroyOutOfBounds : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    const float topBound = 20;
    const float lowerBound = -6f;

    void Start()
    {
        
    }

    // Update is called once per frame
    void LateUpdate()
    {

        if (transform.position.z > 20 )
        {
            Destroy(this.gameObject);
        }
        else if (transform.position.z < -6f)
        {
            Destroy(this.gameObject);
        }
    }

}
