using UnityEngine;

public class DestroyAnimal : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger Entered");
        if (other.CompareTag("Animal")) { 
        
            Destroy(other.gameObject);
            Destroy(this.gameObject);
        }
    }
}
