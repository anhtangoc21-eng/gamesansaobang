using UnityEngine;
using UnityEngine.UI;

public class sansaobang : MonoBehaviour
{
    private GameObject player;
    private GameObject[] stars = new GameObject[5];
    private Text storyText;
    private int score = 0;
    private bool won = false;

    void Start()
    {
        // Đảm bảo luôn có Camera để hiển thị game
        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject camObj = new GameObject("Main Camera");
            cam = camObj.AddComponent<Camera>();
            cam.tag = "MainCamera";
        }
        cam.transform.position = new Vector3(0, 14, -12);
        cam.transform.rotation = Quaternion.Euler(45, 0, 0);

        // 1. Tạo mặt đất
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.transform.localScale = new Vector3(3, 1, 3);
        ground.GetComponent<Renderer>().material.color = new Color(0.15f, 0.25f, 0.35f);

        // 2. Tạo nhân vật (Quả cầu vàng)
        player = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        player.transform.position = new Vector3(0, 0.5f, 0);
        player.GetComponent<Renderer>().material.color = Color.yellow;

        // 3. Tạo ngẫu nhiên 5 ngôi sao rơi quanh bản đồ
        for (int i = 0; i < 5; i++)
        {
            stars[i] = GameObject.CreatePrimitive(PrimitiveType.Cube);
            stars[i].transform.position = new Vector3(Random.Range(-10f, 10f), 0.5f, Random.Range(-10f, 10f));
            stars[i].transform.rotation = Quaternion.Euler(45, 45, 0);
            stars[i].transform.localScale = new Vector3(0.7f, 0.7f, 0.7f);
            stars[i].GetComponent<Renderer>().material.color = Color.cyan;
        }

        // 4. Tạo dòng chữ cốt truyện trên màn hình
        GameObject canvasObj = new GameObject("Canvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObj.AddComponent<CanvasScaler>();

        GameObject textObj = new GameObject("StoryText");
        textObj.transform.SetParent(canvasObj.transform);
        storyText = textObj.AddComponent<Text>();
        storyText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        storyText.fontSize = 26;
        storyText.alignment = TextAnchor.MiddleCenter;
        storyText.color = Color.white;

        RectTransform rect = storyText.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.1f, 0.8f);
        rect.anchorMax = new Vector2(0.9f, 0.95f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        storyText.text = "Mưa sao băng vừa rơi! Hãy điều khiển quả cầu vàng nhặt đủ 5 mảnh sao xanh (0/5)";
    }

    void Update()
    {
        if (won) return;

        float moveX = Input.GetAxis("Horizontal") * 8f * Time.deltaTime;
        float moveZ = Input.GetAxis("Vertical") * 8f * Time.deltaTime;
        player.transform.Translate(moveX, 0, moveZ);

        for (int i = 0; i < stars.Length; i++)
        {
            if (stars[i] != null)
            {
                stars[i].transform.Rotate(0, 90 * Time.deltaTime, 0);
                if (Vector3.Distance(player.transform.position, stars[i].transform.position) < 1.2f)
                {
                    Destroy(stars[i]);
                    score++;
                    UpdateStory();
                }
            }
        }
    }

    void UpdateStory()
    {
        if (score == 1)
            storyText.text = "Nhặt được 1/5 sao: 'Ánh sáng đầu tiên đã thức tỉnh!'";
        else if (score == 2)
            storyText.text = "Nhặt được 2/5 sao: 'Khu rừng bắt đầu ấm trở lại...'";
        else if (score == 3)
            storyText.text = "Nhặt được 3/5 sao: 'Chỉ còn 2 mảnh nữa thôi!'";
        else if (score == 4)
            storyText.text = "Nhặt được 4/5 sao: 'Mảnh cuối cùng đang ở ngay kia!'";
        else if (score >= 5)
        {
            won = true;
            player.transform.localScale = new Vector3(2, 2, 2);
            storyText.text = "CHIẾN THẮNG! Bạn đã gom đủ 5 sao băng và cứu sống cả khu rừng!";
        }
    }
}