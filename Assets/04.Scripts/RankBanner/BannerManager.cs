using UnityEngine;

public class BannerManager : MonoBehaviour
{
    public static BannerManager instance = null;

    public GameObject balloonAirship;

    // 게임 시작 후 1분 뒤에 풍선 등장
    // 이후 4분마다 풍선 등장

    float timer = 5f;
    public static BannerManager Instance
    {
        get
        {
            if(instance == null)
            {
                return null;
            }

            return instance;
        }
    }

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(this);

    }

    void Start()
    {
        
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if(timer < 0)
        {
            timer = 240;
            GenerateBanner();
        }
    }

    void GenerateBanner()
    {
        Instantiate(balloonAirship, new Vector2(-6f, 5), Quaternion.identity);
    }
}
