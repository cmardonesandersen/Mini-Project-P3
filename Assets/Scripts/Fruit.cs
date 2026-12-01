using UnityEngine;

public class Fruit: MonoBehaviour
{
    public bool isBomb;

    void Start()
    {
        Destroy(gameObject, 6f); // cleanup if it's never sliced
    }
}