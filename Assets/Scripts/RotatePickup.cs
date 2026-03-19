using UnityEngine;

public class RotatePickup : MonoBehaviour
{
    public float rotateSpeed = 180f; // degrees per second

    void Update()
    {
        transform.Rotate(0f, rotateSpeed * Time.deltaTime, 0f, Space.World);
    }
}