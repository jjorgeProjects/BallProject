using UnityEngine;

public class MovingPlatform : MonoBehaviour
{

    [Header("Parameters")]
    [SerializeField] private float threshold = 5f;
    [SerializeField] private float speed;

    public bool active = false;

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
        if (active) { 
            if (!goingDown)
            {
                transform.position += Vector3.up * speed * Time.deltaTime;
            }
            else
            {
                transform.position -= Vector3.up * speed * Time.deltaTime;
            }

            if(transform.position.y > threshold)
            {
                goingDown = true;
            }

            if(transform.position.y < 0f)
            {
                    goingDown = false;
            }

        }

    }
}
