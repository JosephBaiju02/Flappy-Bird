using UnityEngine;

public class PipeSpawner : MonoBehaviour
{

    [Header("Pipe Prefab To Spawn ")]
    [SerializeField]
    private GameObject prefabRed;
    
    [SerializeField]
    private GameObject prefabGreen;
    [SerializeField]
    private float spawnRate = 2f;

    [SerializeField]
    private float heightOffSet = 10f;

    [SerializeField]
    bool isPaused = false;
     float timer = 0;


    public bool Pause
    {
        get { return isPaused; }
        set { isPaused = value; }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (GameManager.instance.TappedStatus == true)
        {
            spawnPipe();
        }
        
    }
   
    // Update is called once per frame
    void Update()
    {
        if (isPaused || !GameManager.instance.TappedStatus)
            return;
        if(timer< spawnRate)
        {
            
            timer += Time.deltaTime;
        }
        else
        {
            spawnPipe();
            timer = 0;
        }
        

        
    }

   public void spawnPipe()
    {
        if (!isPaused )
        {

            float lowestPoint = transform.position.y - heightOffSet;
            float highestPoint = transform.position.y + heightOffSet;
            int color = Random.Range(0,2);
            if (color == 0)
            {
                Instantiate(prefabRed, new Vector3(transform.position.x, Random.Range(lowestPoint, heightOffSet), 0), transform.rotation);
            }
            else
            {
                Instantiate(prefabGreen, new Vector3(transform.position.x, Random.Range(lowestPoint, heightOffSet), 0), transform.rotation);
            }

            

        }
    }
}
