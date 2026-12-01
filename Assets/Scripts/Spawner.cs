using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject fruitPrefab;
    public float startInterval = 1.2f;   // seconds between spawns at the start
    public float minInterval = 0.3f;     // fastest it will ever get
    public float speedUp = 0.02f;        // how much faster it gets each second
    public float bombChance = 0.15f;     // 0.15 = 15% of spawns are bombs

    float interval;
    float timer;

    Color[] colors = {
        new Color(0.9f, 0.1f, 0.1f),   // apple (red)
        new Color(0.6f, 0.9f, 0.1f),   // lime (green)
        new Color(1f, 0.9f, 0.1f),     // lemon (yellow)
        new Color(1f, 0.5f, 0f),       // orange
        new Color(0.1f, 0.5f, 0.15f),  // watermelon (dark green)
        new Color(0.5f, 0.1f, 0.6f)    // grape (purple)
    };

    Vector3[] sizes = {
        new Vector3(1f, 1f, 1f),
        new Vector3(0.8f, 0.8f, 0.8f),
        new Vector3(0.9f, 1.1f, 0.9f),
        new Vector3(1f, 1f, 1f),
        new Vector3(1.6f, 1.3f, 1.3f),
        new Vector3(0.6f, 0.6f, 0.6f)
    };

    void Start()
    {
        interval = startInterval;
    }

    void Update()
    {
        // spawn faster over time
        interval = Mathf.Max(minInterval, interval - speedUp * Time.deltaTime);

        timer += Time.deltaTime;
        if (timer >= interval)
        {
            timer = 0f;
            Spawn();
        }
    }

    void Spawn()
    {
        Vector3 pos = new Vector3(Random.Range(-4f, 4f), -6f, 0f);
        GameObject obj = Instantiate(fruitPrefab, pos, Quaternion.identity);

        // trigger = fruit pass through each other instead of bouncing
        obj.GetComponent<Collider>().isTrigger = true;

        Fruit fruit = obj.GetComponent<Fruit>();

        if (Random.value < bombChance)
        {
            fruit.isBomb = true;
            obj.transform.localScale = Vector3.one;
            obj.GetComponent<Renderer>().material.color = new Color(0.1f, 0.1f, 0.1f);
        }
        else
        {
            int type = Random.Range(0, colors.Length);
            obj.transform.localScale = sizes[type];
            obj.GetComponent<Renderer>().material.color = colors[type];
        }

        Rigidbody rb = obj.GetComponent<Rigidbody>();
        rb.AddForce(new Vector3(Random.Range(-2f, 2f), Random.Range(13f, 16f), 0f), ForceMode.Impulse);
    }
}