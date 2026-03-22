using System.Collections;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField]
    GameObject[] animalPrefab;
    const float xRange = 15f;
    const float zRange=20f;
    void Start()
    {
        StartCoroutine(SpwanRandomAnimal());
        
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    IEnumerator SpwanRandomAnimal() {

        
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(0, 5));
            Instantiate(animalPrefab[Random.Range(0, animalPrefab.Length)], new Vector3(Random.Range(-xRange, xRange), 0, zRange), animalPrefab[0].transform.rotation);
        }
    }
}
