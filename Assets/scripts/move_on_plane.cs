using UnityEngine;

public class PhysicsPlaneMover : MonoBehaviour
{
    public float move_force = 10f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 force = new Vector3(x, 0, z) * move_force;
        rb.AddForce(force);
    }
}
