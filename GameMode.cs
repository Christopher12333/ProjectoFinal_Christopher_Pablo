using UnityEngine;
using UnityEngine.SceneManagement;

public class GameMode : MonoBehaviour
{
    public static GameMode instance;
    public float score;
    public PlaceItems ItemPlacer;
    public CollectItem Item;
    public float timeLimit;
    public float time;
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void AddScore(float value)
    {
        score += value;
    }

    void Update()
    {
        time += Time.deltaTime;
        if (score == ItemPlacer.quantityOfItems*Item.pointValue)
        {
            Debug.Log("win");
            SceneManager.LoadScene("WinScene");
        } else if (timeLimit < time)
        {
            Debug.Log("lose");
            SceneManager.LoadScene("LoseScene");
        }
    }
}
