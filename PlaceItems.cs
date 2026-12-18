using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class PlaceItems : MonoBehaviour
{
    public GameObject item;
    public int quantityOfItems;
    private List<Transform> locations = new List<Transform>();

    void Awake()
    {
        foreach (Transform child in transform)
        {
            locations.Add(child);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Place();
    }

    public List<Transform> RandomSelect(List<Transform> list, int count)
    {
        List<Transform> pickFrom = new List<Transform>(list);
        List<Transform> picked = new List<Transform>();

        count = Math.Min(count, pickFrom.Count);

        for (int i = 0; i < count; i++)
        {
            int index = UnityEngine.Random.Range(0, pickFrom.Count);
            picked.Add(pickFrom[index]);
            pickFrom.RemoveAt(index);
        }

        return picked;
    }

    void Place()
    {
        List<Transform> locationsPicked = new List<Transform>(RandomSelect(locations, quantityOfItems));

        foreach (Transform location in locationsPicked)
        {
            Debug.Log("Placing items");
            Instantiate(item, location.position,location.rotation);
        }
    }
}
