using UnityEngine;

public class CollectItem : MonoBehaviour
{
    public float pointValue;

    void OnTriggerEnter(Collider other)
    {
        GameMode.instance.AddScore(pointValue);
        Destroy(gameObject);
    }
}
