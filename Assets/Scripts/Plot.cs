using UnityEngine;

public class Plot : MonoBehaviour
{

    [SerializeField] string crop;
    [SerializeField] float growthTime = 10f;
    [SerializeField] float timeCounter = 0f;
    bool mature = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Crop : " + crop + "\nGrowth Time : " + growthTime); 
    }

    // Update is called once per frame
    void Update()
    {
        if (timeCounter < growthTime && !mature){
            timeCounter += Time.deltaTime;
            }
        else if(!mature)
        {
            mature = true;
            Debug.Log(crop + " is ready!");
            timeCounter = 0;
        }

    }
    
}
