using UnityEngine;

public class RotatingPlatform : MonoBehaviour
{

    [Header("Parameters")]
    [SerializeField] private float threshold = 5f;
    [SerializeField] private float speed;

    private Vector3 initialPos;
    private Vector3 finalPos;

    private bool goingDown = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        initialPos = transform.position;

    }

    // Update is called once per frame
    void Update()
    {
        transform.rotation = Quaternion.Euler(transform.rotation.eulerAngles + Vector3.up * speed * Time.deltaTime);
    }
}
