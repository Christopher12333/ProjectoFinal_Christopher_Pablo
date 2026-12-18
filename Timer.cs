using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    public TMP_Text time;
    public TMP_Text score;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        int minutes = Mathf.FloorToInt(GameMode.instance.time / 60f);
        int seconds = Mathf.FloorToInt(GameMode.instance.time % 60f);
        time.text = $"Time: {minutes:00}:{seconds:00}";
        score.text = $"Score: {GameMode.instance.score}";
    }
}
