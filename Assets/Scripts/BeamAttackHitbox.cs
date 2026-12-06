using UnityEngine;

public class BeamAttackHitbox : MonoBehaviour
{
    [SerializeField] private BeamAttack parent;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Wall"))
        {
            parent.inWall = true;
            Debug.Log("In Wall");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Wall"))
        {
            parent.inWall = false;
        }
    }
}
