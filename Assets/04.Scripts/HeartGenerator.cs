using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using SimpleJSON;
using AssetKits.ParticleImage;
using TMPro;
using Doozy.Engine.UI;

public class HeartGenerator : MonoBehaviour
{
    public TouchCamera touchCam;

    // 하트 풍선 프리팝
    public GameObject balloonPrefab;
    // 광고 풍선 프리팝
    public GameObject adBalloonPrefab;

    public GameObject heartEffectPrefab;
    public Transform  lobbyTargetTr;
    public Transform  quizTargetTr;
    public GameManager gameManager;

    public TextMeshProUGUI lobbyHeartText;
    public TextMeshProUGUI quizHeartText;

    float timer = 10.0f;

    // 광고 풍선은 3분마다 한 번씩 무조건 등장
    float adTimer = 180.0f;

    public Doozy.Engine.Nody.GraphController graphCtrl;
    public static bool isLobby = true;
    // 기능 1
    // 현재 로비창을 보고있지 않은 경우 => 풍선 터치가 아예 안되게

    // 기능 2
    // 일반 풍선 : 현재 로비창을 보고있지 않은 경우 && (하트 콜렉터가 있는 경우)
    // 광고 풍선 : 현재 로비창을 보고있지 않은 경우 && (하트 콜렉터가 있는 경우) && (광고제거를 구매한 경우)
    // 하트 콜렉터가 있으면 알아서 터뜨려주니까 여기서 고려할 필요는 없고 로비창을 보고 있지 않은 경우를 신경써주자.

    public TextMeshProUGUI adBalloonTimerText;

    void Update()
    {
        if(graphCtrl != null)
        { 
            if(graphCtrl.GraphModel != null && graphCtrl.GraphModel.ActiveNode != null)
            { 
                if (graphCtrl.GraphModel.ActiveNode.Name != "Lobby" && graphCtrl.GraphModel.ActiveNode.Name != "Main" && graphCtrl.GraphModel.ActiveNode.Name != "Quiz")
                    isLobby = false;
                else
                    isLobby = true;
            }
        }

        // 하트 풍선 터치 감지
        if (Input.GetMouseButtonDown(0))
        {
            // UI를 터치중이 아닐 때 가능
            if(!touchCam.IsPointerOverUIObject())
            { 
                Vector2 rayPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                RaycastHit2D hit = Physics2D.Raycast(rayPos, Vector2.zero, 15.0f);
                if(hit.transform != null)
                { 
                    if (hit.transform.tag == "HeartBalloon")
                    {
                        HeartBallon balloon = hit.transform.GetComponent<HeartBallon>();
                        if(balloon.isNetworking == false)
                        { 
                            StartCoroutine(IGetHeart(balloon));
                            SoundManager.instance.PlaySFXSound(SFX.pop);
                        }
                    }

                    if(hit.transform.tag == "AdBalloon")
                    {
                        AdBalloonCtrl adBalloon = hit.transform.GetComponent<AdBalloonCtrl>();
                        if(adBalloon.isNetworking == false)
                        {
                            if (GlobalValue.userData.removeAd)
                            {
                                StartCoroutine(IGetHeart(adBalloon));
                                SoundManager.instance.PlaySFXSound(SFX.pop);
                            }
                            else
                            { 
                                // 게임 일시정지(팝업에서 일시정지 시키자)
                                // 팝업 띄우기
                                UIPopup popup = UIPopup.GetPopup("AdConfirm");
                                
                                if(popup != null)
                                {
                                    popup.Show();
                                    AdPopup adPopup = popup.GetComponent<AdPopup>();
                                    adPopup.adBalloon = adBalloon;
                                }
                            }
                        }
                    }
                }
            }
        }

        if (timer > 0.0f)
            timer -= Time.deltaTime;
        if (adTimer > 0.0f)
            adTimer -= Time.deltaTime;

        adBalloonTimerText.text = "등장까지: " + adTimer.ToString("F0") +"초";
        if(adTimer <= 0)
        {
            adTimer = 180.0f;
            // 광고 풍선 등장
            GenerateAdBalloon();
        }

        if (timer <= 0)
        {
            timer = Random.Range(5.0f, 8.0f);
            GenerateBalloon();
        }
    }

    // 광고 풍선 생성
    public void GenerateAdBalloon()
    {
        GameObject balloonObj = Instantiate(adBalloonPrefab);
        float randY = Random.Range(-2.5f, 2.5f);
        balloonObj.transform.position = new Vector3(4.0f, randY, 0);
        balloonObj.GetComponent<AdBalloonCtrl>().heartValue = 10;
    }

    // 하트 풍선 생성
    public void GenerateBalloon()
    {
        // </ 풍성 등장 확률 계산
        float bonusValue = 0;

        for(int i =0; i< FriendManager.assignedList.Count; i++)
        {
            if(FriendManager.assignedList[i].friend.gameAbility != null)
            {
                foreach(GameAbility ga in FriendManager.assignedList[i].friend.gameAbility)
                {
                    if(ga.type == GameAbilityType.HeartBonus)
                    {
                        float curValue = ga.startValue + (((ga.endValue - ga.startValue) / 9) * (FriendManager.assignedList[i].userFriend.level - 1));
                        bonusValue += curValue;
                        //Debug.Log(FriendManager.assignedList[i].friend.name + " : " + curValue);
                    }
                }
            }
        }
        
        if(GlobalValue.userData.churchNo > 1)
        {
            //Community myCommu = GlobalValue.communityList[GlobalValue.userData.churchNo - 1];
            Community myCommu = new Community();
            for (int i = 0; i < GlobalValue.communityList.Count; i++)
            {
                if (GlobalValue.communityList[i].no == GlobalValue.userData.churchNo)
                {
                    myCommu = GlobalValue.communityList[i];
                }
            }
            for (int i =0; i < myCommu.gameAbility.Length; i++)
            {
                if(myCommu.gameAbility[i].type == GameAbilityType.HeartBonus)
                {
                    float addValue = myCommu.gameAbility[i].startValue;
                    bonusValue += addValue;
                }
            }
        }
        // 풍성 등장 확률 계산 />

        float rand = Random.Range(1, 101);
        //Debug.Log(bonusValue);
        if(rand <= bonusValue)
        {
            GameObject balloonObj = Instantiate(balloonPrefab);
            float randY = Random.Range(-2.5f, 2.5f);
            balloonObj.transform.position = new Vector3(10.0f, randY, 0);
            balloonObj.GetComponent<HeartBallon>().heartValue = Random.Range(1, 5);
        }
    }

    public void HeartIncreaseEffect(bool isQuiz)
    {
        if (isQuiz)
        {
            string temp = quizHeartText.text.Replace(",", "");
            int prevValue = int.Parse(temp);
            prevValue++;
            gameManager.earnHeart++;
            quizHeartText.text = prevValue.ToString("#,##0");
            GlobalValue.HapticVibration();
        }
        else
        {
            string temp = lobbyHeartText.text.Replace(",", "");
            int prevValue = int.Parse(temp);
            prevValue++;
            lobbyHeartText.text = prevValue.ToString("#,##0");
            GlobalValue.HapticVibration();
        }
        SoundManager.instance.PlaySFXSound(SFX.heart);
    }

    public void DelegateGetHeartCo(HeartBallon balloon)
    {
        StartCoroutine(IGetHeart(balloon));
    }

    public void DelegateGetHeartCo(AdBalloonCtrl balloon)
    {
        StartCoroutine(IGetHeart(balloon));
    }
    IEnumerator IGetHeart(HeartBallon balloon)
    {
        balloon.isNetworking = true;

        WWWForm form = new WWWForm();
        form.AddField("Input_UserNo", GlobalValue.userData.no);
        form.AddField("Input_Balloon", balloon.heartValue);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.GetHeartUrl, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                var N = JSON.Parse(sz);
                GlobalValue.userData.heart = N["data"]["heart"].AsInt;
                GlobalValue.userData.dailyGetHeart = N["data"]["dailyGetHeart"].AsInt;
                // 하트 터뜨리기 -> 터지는 타이밍에 맞춰 하트 이펙트 재생
                balloon.GetComponent<Animator>().SetTrigger("Explosion");
            }
        }
    }

    public void GetHeartCoDelegate(AdBalloonCtrl balloon)
    {
        StartCoroutine(IGetHeart(balloon));
    }
    IEnumerator IGetHeart(AdBalloonCtrl balloon)
    {
        balloon.isNetworking = true;

        WWWForm form = new WWWForm();
        form.AddField("Input_UserNo", GlobalValue.userData.no);
        form.AddField("Input_Balloon", balloon.heartValue);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.GetHeartUrl, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                // 하트 터뜨리기 -> 터지는 타이밍에 맞춰 하트 이펙트 재생
                balloon.GetComponent<Animator>().SetTrigger("Explosion");
            }
        }
    }

    // 풍선 터뜨리면 등장하는 하트 이벤트 ( 광고 풍선의 경우 광고가 끝나면 호출, 광고 다 안볼시 풍선 그냥 사라짐 )
    public void BalloonParticleEffect(HeartBallon balloon)
    {
        // 로비나 메인이 아닌 경우 이펙트 생성 안함.
        if (isLobby == false)
        {
            StartCoroutine(IGetUserData());
        }
        else
        {
            // 하트 이펙트 먼저 -> 이펙트 끝나면 유저 정보 가져오기
            ParticleImage particle = Instantiate(heartEffectPrefab, GameObject.Find("MasterCanvas").transform).GetComponent<ParticleImage>();
            particle.SetBurst(0, 0, balloon.heartValue);

            // Attract는 퀴즈 중인가 그냥 로비인가에 따라 달라져야함.
            particle.emitterConstraintTransform = balloon.transform;
            if (gameManager.gameState == GameState.Ready)
                particle.attractorTarget = lobbyTargetTr;
            else
                particle.attractorTarget = quizTargetTr;

            particle.Play();

            // 유저 하트 커졌다 작아졌다 하는거 연출
            // 유저 하트 숫자 올라가는 연출
            particle.onFirstParticleFinished.AddListener(() =>
            {
                if (gameManager.gameState == GameState.Ready)
                {
                    lobbyTargetTr.GetComponent<ParticleReact>().DelegateGainEffectCo();
                }
                else
                {
                    quizTargetTr.GetComponent<ParticleReact>().DelegateGainEffectCo();
                }
            });

            particle.onAnyParticleFinished.AddListener(() =>
            {
                if (gameManager.gameState == GameState.Ready)
                {
                    HeartIncreaseEffect(false);
                }
                else
                {
                    HeartIncreaseEffect(true);
                }
            });

            // 끝나면 하트 커졌다 작아졌다 하는 연출 정지
            // 끝나면 유저 하트 숫자 최종 업데이트
            particle.onLastParticleFinished.AddListener(() =>
            {
                // 내 정보 가져오기는 이펙트가 모두 끝나면...
                StartCoroutine(IGetUserData());

                if (gameManager.gameState == GameState.Ready)
                {
                    lobbyTargetTr.GetComponent<ParticleReact>().DelegateStopGainEffectCo();
                }
                else
                {
                    quizTargetTr.GetComponent<ParticleReact>().DelegateStopGainEffectCo();
                }
            });

            particle.onParticleStop.AddListener(() =>
            {
                Destroy(particle.gameObject);
            });
        }
    }

    public void AdBalloonParticleEffect(AdBalloonCtrl balloon)
    {
        // 로비나 메인이 아닌 경우 이펙트 생성 안함.
        if (isLobby == false)
        {
            StartCoroutine(IGetUserData());
        }
        else
        { 
            // 하트 이펙트 먼저 -> 이펙트 끝나면 유저 정보 가져오기
            ParticleImage particle = Instantiate(heartEffectPrefab, GameObject.Find("MasterCanvas").transform).GetComponent<ParticleImage>();
            particle.SetBurst(0, 0, balloon.heartValue);

            // Attract는 퀴즈 중인가 그냥 로비인가에 따라 달라져야함.
            particle.emitterConstraintTransform = balloon.transform;
            if (gameManager.gameState == GameState.Ready)
                particle.attractorTarget = lobbyTargetTr;
            else
                particle.attractorTarget = quizTargetTr;

            particle.Play();

            // 유저 하트 커졌다 작아졌다 하는거 연출
            // 유저 하트 숫자 올라가는 연출
            particle.onFirstParticleFinished.AddListener(() =>
            {
                if (gameManager.gameState == GameState.Ready)
                {
                    lobbyTargetTr.GetComponent<ParticleReact>().DelegateGainEffectCo();
                }
                else
                {
                    quizTargetTr.GetComponent<ParticleReact>().DelegateGainEffectCo();
                }
            });

            particle.onAnyParticleFinished.AddListener(() =>
            {
                if (gameManager.gameState == GameState.Ready)
                {
                    HeartIncreaseEffect(false);
                }
                else
                {
                    HeartIncreaseEffect(true);
                }
            });

            // 끝나면 하트 커졌다 작아졌다 하는 연출 정지
            // 끝나면 유저 하트 숫자 최종 업데이트
            particle.onLastParticleFinished.AddListener(() =>
            {
                // 내 정보 가져오기는 이펙트가 모두 끝나면...
                StartCoroutine(IGetUserData());

                if (gameManager.gameState == GameState.Ready)
                {
                    lobbyTargetTr.GetComponent<ParticleReact>().DelegateStopGainEffectCo();
                }
                else
                {
                    quizTargetTr.GetComponent<ParticleReact>().DelegateStopGainEffectCo();
                }
            });

            particle.onParticleStop.AddListener(() =>
            {
                Destroy(particle.gameObject);
            });
        }
    }

    IEnumerator IGetUserData()
    {
        WWWForm form = new WWWForm();

        form.AddField("Input_id", GlobalValue.userData.id);
        form.AddField("Input_nickname", GlobalValue.userData.nickName);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.GetUserDataUrl, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;
            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                var N = JSON.Parse(sz);
                GlobalValue.userData.heart = N["data"]["heart"];
            }

            gameManager.UpdateUserMoney();
        }
    }
}