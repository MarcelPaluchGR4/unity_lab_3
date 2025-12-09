using UnityEngine;

public class cubes_spawner : MonoBehaviour
{
    public GameObject cube_prefab;   // Assign a Cube prefab in Inspector
    public int cube_count = 10;
    public float plane_size = 10f;   // 10x10 plane

    void Start()
    {
        SpawnCubes();
    }

    void SpawnCubes()
    {
        for (int i = 0; i < cube_count; i++)
        {
            float half_size = plane_size / 2f;

            float random_x = Random.Range(-half_size, half_size);
            float random_z = Random.Range(-half_size, half_size);

            Vector3 random_pos = new Vector3(random_x, 0.5f, random_z);

            Instantiate(cube_prefab, random_pos, Quaternion.identity);
        }
    }
}
