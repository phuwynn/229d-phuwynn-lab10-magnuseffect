using UnityEngine;

public class MagnusEffectKick : MonoBehaviour
{
    public float kickForce = 10f; 
    public float spinAmount = 25f; 
    public float magnusStrength = 0.5f; 

    private Rigidbody rb;
    private bool hasKicked = false;

    void Start() { rb = GetComponent<Rigidbody>(); }

    void Update()
    {
        
        if (Input.GetKeyDown(KeyCode.Space) && !hasKicked)
        {
            
            rb.AddForce(Vector3.forward * kickForce, ForceMode.Impulse);
            
            rb.angularVelocity = new Vector3(0, spinAmount, 0);
            hasKicked = true;
        }
    }

    void FixedUpdate()
    {
        if (hasKicked)
        {
        
            Vector3 magnusForce = Vector3.Cross(rb.angularVelocity, rb.velocity) * magnusStrength;
            rb.AddForce(magnusForce);
        }
    }
}