using UnityEngine;

public class Factory : MonoBehaviour
{

    public float addInterval = 1f; // seconds between each drain

    private float timer;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= addInterval)
        {
            timer = 0f;
            EnergyManager.Instance.AddEnergy(6);
        }
    }
}
