using UnityEngine;

public class Player : MonoBehaviour
{

    private Rigidbody2D rb;

    [Header("Flap Strength")]
    [SerializeField]
    private float flapStrength = 2f;



    bool isAlive = true;

    [SerializeField]
    bool isPaused = false;

    bool isFirstTap = true;

    public bool Pause
    {
        get { return isPaused; }
        set { isPaused = value; }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
    }
    private void OnEnable()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    // Update is called once per frame
    void Update()
    {
        if (isPaused || isFirstTap)
        {
            rb.simulated = false;
        }
        else
        {
            rb.simulated = true;
        }

        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)) && isAlive && !isPaused)
        {
            rb.linearVelocity = Vector2.up * 10;
            AudioManager.instance.PlayFlap();
            if (isFirstTap)
            {
                isFirstTap = false;
                GameManager.instance.TappedStatus = true;
                GameManager.instance.OnFirstTap();
                
            }
            

        }
        // Bird rotation
        float angle = rb.linearVelocity.y * 3f;
        angle = Mathf.Clamp(angle, -90f, 35f);
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(isAlive)
            AudioManager.instance.PlayHit();
        isAlive = false;
        if (GameManager.instance && !GameManager.instance.IsGameOver )
            GameManager.instance.GameOver();

        
        
        
    }
}
