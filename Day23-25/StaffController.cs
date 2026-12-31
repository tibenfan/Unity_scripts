using UnityEngine;

public class StaffController : MonoBehaviour
{
    public float speed = 5f; // Speed of the staff movement

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += new Vector3(-speed * Time.deltaTime, 0, 0);
            //‹t•ûŒü‚Ìê‡‚Í-speed * Time.deltaTime
    }
}
