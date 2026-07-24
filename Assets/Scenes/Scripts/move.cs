using UnityEngine;

public class move : MonoBehaviour
{
    void Start()
    {
        Destroy(gameObject, 16);
    }
    public float speed;

    void FixedUpdate()
    {
        transform.position+= Vector3.left *speed *Time.deltaTime;
    }
}
