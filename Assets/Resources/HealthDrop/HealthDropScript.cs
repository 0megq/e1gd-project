using System.Collections;
using UnityEngine;

public class HealthDropScript : MonoBehaviour
{
    public float healing = 10f;
    public float dropChance = 0.33f;
    [SerializeField] Material mat;

    float animDelay = 0.1f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mat.color = Color.red;
        transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);
        StartCoroutine(updateColor());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator updateColor()
    {
        while(true){
            for(float i = 0; i <= 1; i+=0.1f)
            {
                mat.color = new Color(1.0f, i, i);
                transform.localScale = new Vector3(1f + (i/4.0f), 1f + (i/4.0f), 1f + (i/4.0f));
                
                yield return new WaitForSeconds(animDelay);
            }

            for(float i = 1; i >= 0; i-=0.1f)
            {
                mat.color = new Color(1.0f, i, i);
                transform.localScale = new Vector3(1f + (i/4.0f), 1f + (i/4.0f), 1f + (i/4.0f));
                
                yield return new WaitForSeconds(animDelay);
            }
        }
    }
}
