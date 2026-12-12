using System.Diagnostics;
using UnityEngine;
public class Collect : MonoBehaviour
{
    public int score;
    public int noOfLocations;
    void Start()
    {
        
    }

    // Update is called once per frame
    void OnCollisionEnter2D(Collision2D collision)
    {
        score+=1;
        int value;
        value = Random.Range(0, noOfLocations);
        UnityEngine.Debug.Log(value);
    }
}