using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeSpawnScript : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] GameObject gameObject;
    Vector2 spawnPosition;
    private int randomValue;
    [SerializeField] private int minHeight;
    [SerializeField] private int maxHeight;
    void Start()
    {
        StartCoroutine(Spawn());
    }

    IEnumerator Spawn()
    {
        while (true)
        {
            yield return new WaitForSeconds(2f);
            randomValue = Random.Range(minHeight, maxHeight);
            spawnPosition = new Vector2(4, randomValue);
            GameObject newPipe = Instantiate(gameObject, spawnPosition, Quaternion.identity);
            Destroy(newPipe, 5f);

        }
        
    }

}
