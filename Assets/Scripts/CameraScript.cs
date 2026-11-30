using UnityEngine;

public class CameraScript : MonoBehaviour
{

    [Header("Player Stuff")]

    [SerializeField] private Transform playerTransform;
    [SerializeField] private Vector3 offset;

    [SerializeField] private float speed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.position = offset + playerTransform.position;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        transform.position = Vector3.Lerp(transform.position, offset + playerTransform.position, speed * Time.deltaTime);
    }
}
