using UnityEngine;

public class move_forward : MonoBehaviour
{
    public float speed = 3f;

    private Vector3 starting_position;
    private Vector3 end_position;
    private bool is_going_forward = true;

    void Start()
    {
        starting_position = transform.position;
        end_position = starting_position + transform.forward * 10f;
    }

    void Update()
    {
        Vector3 destination = is_going_forward ? end_position : starting_position;

        transform.position = Vector3.MoveTowards(
            transform.position,
            destination,
            speed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, destination) < 0.01f)
        {
            is_going_forward = !is_going_forward;
        }
    }
}