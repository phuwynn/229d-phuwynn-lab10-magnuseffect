using UnityEngine;

public class TorqueRotate : MonoBehaviour
{
    public float torquePower = 5f;
    private Rigidbody rb;

    void Start() { rb = GetComponent<Rigidbody>(); }

    void FixedUpdate()
    {
        
        if (Input.GetKey(KeyCode.D)) {
            rb.AddTorque(0, 0, torquePower); 
        }
    }
}