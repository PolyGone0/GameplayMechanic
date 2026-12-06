using UnityEngine;

public class Target : MonoBehaviour
{
    [SerializeField] private bool isMoving = false;
    [SerializeField] private float speed = 5f;
    [SerializeField] private Transform leftPoint;
    [SerializeField] private Transform rightPoint;

    [SerializeField] private TargetCounter counter;

    private bool movingToRight = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (leftPoint != null)
        {
            transform.position = leftPoint.position;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (isMoving && leftPoint != null && rightPoint != null)
        {
            // 1. Determine the current target position
            Vector3 targetPosition;
            if (movingToRight)
                targetPosition = rightPoint.position;
            else
                targetPosition = leftPoint.position;

            // 2. Move towards the target position
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);

            // 3. Switch direction when the target is reached
            if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
            {
                movingToRight = !movingToRight;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Attack"))
        {
            counter.decrementTargetCount();
            Destroy(gameObject);
        }
    }
}
