using UnityEngine;

public class move_square : MonoBehaviour
{
    public float move_speed = 3f;
    public float turn_speed = 180f;

    private Vector3 start_pos;
    private Vector3 target_pos;

    private bool is_moving = true;
    private bool is_turning = false;
    private float turned_amount = 0f;

    void Start()
    {
        start_pos = transform.position;
        target_pos = start_pos + transform.forward * 10f;
    }

    void Update()
    {
        if (is_moving)
        {
            MoveForward();
        }
        else if (is_turning)
        {
            Turn90Degrees();
        }
    }

    void MoveForward()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            target_pos,
            move_speed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, target_pos) < 0.01f)
        {
            is_moving = false;
            is_turning = true;
        }
    }

    void Turn90Degrees()
    {
        float rotate_step = turn_speed * Time.deltaTime;
        transform.Rotate(0, rotate_step, 0);

        turned_amount += rotate_step;

        if (turned_amount >= 90f)
        {
            // Snap to exact 90-degree increments
            transform.rotation = Quaternion.Euler(
                0,
                Mathf.Round(transform.eulerAngles.y / 90f) * 90f,
                0
            );

            turned_amount = 0f;
            is_turning = false;
            is_moving = true;

            start_pos = transform.position;
            target_pos = start_pos + transform.forward * 10f;
        }
    }
}
