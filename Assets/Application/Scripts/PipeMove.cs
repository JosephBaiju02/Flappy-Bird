using UnityEngine;

public class PipeMove : MonoBehaviour
{
    [SerializeField]
    private float movementSpeed = 0.5f;

    [SerializeField]
    float deadZone = -10f;
    float timer;
    private void Update()
    {

        
        if (GameManager.instance.IsPaused)
            return;

        transform.position = transform.position + (Vector3.left * movementSpeed) * Time.deltaTime;
        if (transform.position.x < deadZone)
        {
            Debug.Log("Pipe "+ gameObject.name +" Deleted");
            Destroy(gameObject);
        }
        
    }
}
