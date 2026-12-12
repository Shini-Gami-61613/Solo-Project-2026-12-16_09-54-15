using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class Collect : MonoBehaviour
{
    public int score;
    public int noOfLocations;
    public int lastLocation;
    public int timer;
    public int secs;
    public TextMeshProUGUI scoreboard;
    void Start()
    {
        
    }

    // Update is called once per frame
    void OnTriggerEnter2D(Collider2D other)
    {
        score+=1;
        int value;
        do
        {
            value = Random.Range(0, noOfLocations);
        } while (value == lastLocation);
        lastLocation = value;
        scoreboard.text = "Score: " + score.ToString() + "\nTime: " + secs.ToString();
        randomLocation(value);
    }
    void FixedUpdate()
    {
        timer-=1;
        if (timer == 0)
        {
            secs-=1;
            scoreboard.text = "Score: " + score.ToString() + "\nTime: " + secs.ToString();
            timer = 50;
        }
    }
    void randomLocation(int i)
    {
        if (i == 0)
        {
            transform.position = new Vector2(-5, 2);
        }
        else if (i == 1)
        {
            transform.position = new Vector2(-9, 0);
        }
        else if (i == 2)
        {
            transform.position = new Vector2(9, -3);
        }
        else if (i == 3)
        {
            transform.position = new Vector2(0, 0);
        }
    }
}