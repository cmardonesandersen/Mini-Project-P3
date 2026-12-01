using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Slicer : MonoBehaviour
{

    public static int score = 0;
    public static bool gameOver = false;
    static Mesh halfMesh;

    void Awake()
    {
        // reset everything when the scene (re)starts
        score = 0;
        gameOver = false;
        Time.timeScale = 1f;
    }

    void Update()
    {
        if (gameOver || !Input.GetMouseButton(0)) return;

        Vector3 world = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 10f));
        world.z = 0f;

        foreach (Collider c in Physics.OverlapSphere(world, 0.6f))
        {
            Fruit f = c.GetComponent<Fruit>();
            if (f == null) continue;

            if (f.isBomb)
            {
                Destroy(c.gameObject);
                gameOver = true;
                Time.timeScale = 0f; // freeze the game
                return;
            }

            Split(c.gameObject);
            score++;
        }
    }

    void Split(GameObject fruit)
    {
        if (halfMesh == null) halfMesh = BuildHalfSphere();

        Rigidbody fruitRb = fruit.GetComponent<Rigidbody>();
        Vector3 velocity = fruitRb.GetPointVelocity(fruitRb.position);

        Material skin = fruit.GetComponent<Renderer>().sharedMaterial;
        Material flesh = new Material(skin);
        flesh.color = Color.Lerp(skin.color, Color.white, 0.6f);
        Destroy(flesh, 2.5f);

        for (int i = 0; i < 2; i++)
        {
            float side = (i == 0) ? -1f : 1f;

            GameObject half = new GameObject("Half");
            half.transform.position = fruit.transform.position;
            half.transform.rotation = Quaternion.Euler(0f, 0f, -side * 90f);
            half.transform.localScale = fruit.transform.localScale;

            half.AddComponent<MeshFilter>().sharedMesh = halfMesh;
            half.AddComponent<MeshRenderer>().sharedMaterials = new Material[] { skin, flesh };

            Rigidbody rb = half.AddComponent<Rigidbody>();
            rb.constraints = RigidbodyConstraints.FreezePositionZ;
            rb.AddForce(velocity + new Vector3(side * 2f, 1f, 0f), ForceMode.VelocityChange);
            rb.AddTorque(new Vector3(0f, 0f, -side * 2f), ForceMode.VelocityChange);

            Destroy(half, 2f);
        }

        Destroy(fruit);
    }

    static Mesh BuildHalfSphere()
    {
        int rings = 8, segs = 16;
        float r = 0.5f;

        List<Vector3> verts = new List<Vector3>();
        List<Vector3> norms = new List<Vector3>();
        List<int> dome = new List<int>();
        List<int> cap = new List<int>();

        for (int i = 0; i <= rings; i++)
        {
            float theta = (i / (float)rings) * Mathf.PI * 0.5f;
            for (int j = 0; j <= segs; j++)
            {
                float phi = (j / (float)segs) * Mathf.PI * 2f;
                Vector3 n = new Vector3(Mathf.Sin(theta) * Mathf.Cos(phi), Mathf.Cos(theta), Mathf.Sin(theta) * Mathf.Sin(phi));
                verts.Add(n * r);
                norms.Add(n);
            }
        }

        for (int i = 0; i < rings; i++)
        {
            for (int j = 0; j < segs; j++)
            {
                int a = i * (segs + 1) + j;
                int b = a + 1;
                int c = a + segs + 1;
                int d = c + 1;
                dome.Add(a); dome.Add(b); dome.Add(c);
                dome.Add(b); dome.Add(d); dome.Add(c);
            }
        }

        int center = verts.Count;
        verts.Add(Vector3.zero);
        norms.Add(Vector3.down);
        int ringStart = verts.Count;
        for (int j = 0; j <= segs; j++)
        {
            float phi = (j / (float)segs) * Mathf.PI * 2f;
            verts.Add(new Vector3(Mathf.Cos(phi) * r, 0f, Mathf.Sin(phi) * r));
            norms.Add(Vector3.down);
        }
        for (int j = 0; j < segs; j++)
        {
            cap.Add(center); cap.Add(ringStart + j); cap.Add(ringStart + j + 1);
        }

        Mesh mesh = new Mesh();
        mesh.SetVertices(verts);
        mesh.SetNormals(norms);
        mesh.subMeshCount = 2;
        mesh.SetTriangles(dome, 0);
        mesh.SetTriangles(cap, 1);
        return mesh;
    }

    void OnGUI()
    {
        GUIStyle big = new GUIStyle(GUI.skin.label);
        big.fontSize = 28;
        big.normal.textColor = Color.white;
        GUI.Label(new Rect(15, 10, 400, 50), "Score: " + score, big);

        if (gameOver)
        {
            big.fontSize = 60;
            big.alignment = TextAnchor.MiddleCenter;
            big.normal.textColor = Color.red;
            GUI.Label(new Rect(0, Screen.height / 2f - 100, Screen.width, 100), "GAME OVER", big);

            if (GUI.Button(new Rect(Screen.width / 2f - 100, Screen.height / 2f + 20, 200, 60), "Restart"))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }
    }
}