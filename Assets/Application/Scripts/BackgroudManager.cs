using UnityEngine;
using System.Collections;

public class BackgroundManager : MonoBehaviour
{
    [SerializeField] private SpriteRenderer[] daySprites;
    [SerializeField] private SpriteRenderer[] nightSprites;

    [SerializeField] private float transitionTime = 3f;
    


    [SerializeField]
    bool day = false;
    [SerializeField]
    bool night = false;

    float timer;
    bool isNight = false;

    private void Start()
    {
        int theme = Random.Range(0,2);

        if (theme == 0)
        {
            StartDayTransition();
            isNight = false;
        }
        else {

            StartNightTransition();
            isNight = true;
        }
    }
    private void Update()
    {

        timer += Time.deltaTime;

        

        if (day)
        {
            StartDayTransition();
            day = false;
        }else
            if (night)
        {
            StartNightTransition();
            night = false;
        }

        if (timer > 20f)
        {
            if (isNight)
            {
                StartDayTransition();
            }
            else
            {
                StartNightTransition();
            }

            isNight = !isNight;
            timer = 0;
        }
    }
    [ContextMenu("Transition To Night")]
    public void StartNightTransition()
    {
        StartCoroutine(TransitionToNight());
    }
    
    public void StartDayTransition()
    {
        StartCoroutine(TransitionToMorning());
    }

    IEnumerator TransitionToNight()
    {
        float t = 0;

        while (t < transitionTime)
        {
            t += Time.deltaTime;
            float alpha = t / transitionTime;

            for (int i = 0; i < daySprites.Length; i++)
            {
                Color dayColor = daySprites[i].color;
                dayColor.a = 1 - alpha;
                daySprites[i].color = dayColor;

                Color nightColor = nightSprites[i].color;
                nightColor.a = alpha;
                nightSprites[i].color = nightColor;
            }

            yield return null;
        }
    }
    
    IEnumerator TransitionToMorning()
    {
       
            float t = 0;

            while (t < transitionTime)
            {
                t += Time.deltaTime;
                float alpha = t / transitionTime;

                for (int i = 0; i < daySprites.Length; i++)
                {
                    Color dayColor = daySprites[i].color;
                    dayColor.a = alpha;
                    daySprites[i].color = dayColor;

                    Color nightColor = nightSprites[i].color;
                    nightColor.a = 1 - alpha;
                    nightSprites[i].color = nightColor;
                }

                yield return null;
            }
        
    }
}