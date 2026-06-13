using UnityEngine;

public class TriggerEnter : MonoBehaviour
{

    [SerializeField]
    BoxCollider2D collider;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    private void OnEnable()
    {
        collider = GetComponent<BoxCollider2D>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            GameManager.instance.AddScore(1);
            AudioManager.instance.PlayScore();
        }
    }
}
