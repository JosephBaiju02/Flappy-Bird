using UnityEngine;

public class BirdProximityCheck : MonoBehaviour
{
    [SerializeField] private float checkRadius = 1f;
    [SerializeField] private LayerMask detectionLayer;

    [SerializeField] private GameObject objectToDisable;
    [SerializeField] private GameObject objectToEnable;

    void Update()
    {
        Collider2D hit = Physics2D.OverlapCircle(transform.position, checkRadius, detectionLayer);

        if (hit != null)
        {
            objectToDisable.SetActive(false);
            objectToEnable.SetActive(true);
        }
        else
        {
            objectToDisable.SetActive(true);
            objectToEnable.SetActive(false);
        }
    }

    // Draw the detection radius in Scene view
    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, checkRadius);
    }
}