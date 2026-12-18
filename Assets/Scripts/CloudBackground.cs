using UnityEngine;

public class CloudBackground : MonoBehaviour
{
    public Camera cam;
    public Color skyColor = new Color(0.53f, 0.81f, 0.98f);
    public int cloudCount = 16;
    public float minHeight = -6.3f;
    public float maxHeight = -2.5f;
    public float width = 60f;
    public float parallax = 0.85f;
    public Transform surface;
    public Color undergroundColor = new Color(0.03f, 0.03f, 0.06f);
    public float fadeDepth = 12f;

    private Transform[] clouds;
    private float[] speeds;
    private float startCamX;

    void Start()
    {
        if (cam == null)
            cam = Camera.main;

        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = skyColor;
        startCamX = cam.transform.position.x;

        clouds = new Transform[cloudCount];
        speeds = new float[cloudCount];

        for (int i = 0; i < cloudCount; i++)
        {
            bool big = i % 2 == 0;
            float scale = big ? Random.Range(0.9f, 1.4f) : Random.Range(0.3f, 0.5f);

            GameObject cloud = new GameObject("Cloud " + i);
            cloud.transform.SetParent(transform, false);
            cloud.transform.localScale = Vector3.one * scale;
            cloud.transform.localPosition = new Vector3(Random.Range(-width / 2f, width / 2f), Random.Range(minHeight, maxHeight), 0f);

            SpriteRenderer sr = cloud.AddComponent<SpriteRenderer>();
            sr.sprite = MakeCloudSprite(Random.Range(0, 10000));
            sr.sortingOrder = big ? -90 : -100;
            sr.color = new Color(1f, 1f, 1f, big ? 0.95f : 0.75f);

            clouds[i] = cloud.transform;
            speeds[i] = (big ? 0.25f : 0.1f) * Random.Range(0.7f, 1.3f);
        }
    }

    void LateUpdate()
    {
        float surfaceY = surface != null ? surface.position.y : 0f;
        float t = Mathf.Clamp01((surfaceY - cam.transform.position.y) / fadeDepth);
        cam.backgroundColor = Color.Lerp(skyColor, undergroundColor, t);

        Vector3 pos = transform.position;
        pos.x = startCamX + (cam.transform.position.x - startCamX) * parallax;
        transform.position = pos;

        for (int i = 0; i < clouds.Length; i++)
        {
            Vector3 local = clouds[i].localPosition;
            local.x += speeds[i] * Time.deltaTime;

            if (local.x > width / 2f)
                local.x -= width;

            clouds[i].localPosition = local;
        }
    }

    Sprite MakeCloudSprite(int seed)
    {
        const int w = 48;
        const int h = 24;
        System.Random rng = new System.Random(seed);

        Texture2D tex = new Texture2D(w, h);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;

        Vector3[] puffs = new Vector3[5];
        for (int p = 0; p < puffs.Length; p++)
        {
            float x = 10 + p * 7 + rng.Next(-2, 3);
            float r = p == 0 || p == puffs.Length - 1 ? 5 + rng.Next(0, 2) : 7 + rng.Next(0, 3);
            puffs[p] = new Vector3(x, 8 + rng.Next(0, 3), r);
        }

        Color white = Color.white;
        Color shade = new Color(0.86f, 0.9f, 0.95f);
        Color clear = new Color(1f, 1f, 1f, 0f);

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                bool inside = false;
                foreach (Vector3 puff in puffs)
                {
                    float dx = x - puff.x;
                    float dy = y - puff.y;
                    if (dx * dx + dy * dy <= puff.z * puff.z)
                        inside = true;
                }

                if (y < 4)
                    inside = false;

                tex.SetPixel(x, y, inside ? (y < 7 ? shade : white) : clear);
            }
        }

        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 16f);
    }
}
