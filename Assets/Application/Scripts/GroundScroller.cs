using UnityEngine;

public class GroundScroller : MonoBehaviour
{
    public float speed = 2f;
    public float resetPositionX = -10f;
    public float startPositionX = 10f;

    void Update()
    {
        if (GameManager.instance.IsPaused)
            return;
        transform.Translate(Vector2.left * speed * Time.deltaTime);

        if (transform.position.x <= resetPositionX)
        {
            transform.position = new Vector3(startPositionX, transform.position.y, transform.position.z);
        }
    }
}
