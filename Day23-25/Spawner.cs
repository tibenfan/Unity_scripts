using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject staffPrefab; //生み出す医局員の金型

    public float spawnInterval = 2f; //発生させる間隔。今回は2秒

    private float timer = 0f; //時間を測るためのストップウォッチ

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if(timer >= spawnInterval)
        {
            spawnStaff();
        }
    }

    void spawnStaff()
    {
        Instantiate(staffPrefab, transform.position, Quaternion.identity);
        timer = 0f; // Reset the timer after spawning
                   
    }
}
