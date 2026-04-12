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

    // ��Ʈ ǳ�� ������
    public GameObject balloonPrefab;
    // ���� ǳ�� ������
    public GameObject adBalloonPrefab;

    public GameObject heartEffectPrefab;
    public Transform  lobbyTargetTr;
    public Transform  quizTargetTr;
    public GameManager gameManager;

    public TextMeshProUGUI lobbyHeartText;
    public TextMeshProUGUI quizHeartText;

    float timer = 10.0f;

    // ���� ǳ���� 3�и��� �� ���� ������ ����
    float adTimer = 180.0f;

    public Doozy.Engine.Nody.GraphController graphCtrl;
    public static bool isLobby = true;
    // ��� 1
    // ���� �κ�â�� �������� ���� ��� => ǳ�� ��ġ�� �ƿ� �ȵǰ�

    // ��� 2
    // �Ϲ� ǳ�� : ���� �κ�â�� �������� ���� ��� && (��Ʈ �ݷ��Ͱ� �ִ� ���)
    // ���� ǳ�� : ���� �κ�â�� �������� ���� ��� && (��Ʈ �ݷ��Ͱ� �ִ� ���) && (�������Ÿ� ������ ���)
    // ��Ʈ �ݷ��Ͱ� ������ �˾Ƽ� �Ͷ߷��ִϱ� ���⼭ ������ �ʿ�� ���� �κ�â�� ���� ���� ���� ��츦 �Ű������.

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

        // ��Ʈ ǳ�� ��ġ ����
        if (Input.GetMouseButtonDown(0))
        {
            // UI�� ��ġ���� �ƴ� �� ����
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
                                // ���� �Ͻ�����(�˾����� �Ͻ����� ��Ű��)
                                // �˾� ����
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

        adBalloonTimerText.text = "�������: " + adTimer.ToString("F0") +"��";
        if(adTimer <= 0)
        {
            adTimer = 180.0f;
            // ���� ǳ�� ����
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

    // ��Ʈ ǳ�� ����
    public void GenerateBalloon()
    {
        // </ ǳ�� ���� Ȯ�� ���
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
        // ǳ�� ���� Ȯ�� ��� />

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
                // ��Ʈ �Ͷ߸��� -> ������ Ÿ�ֿ̹� ���� ��Ʈ ����Ʈ ���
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
                // ��Ʈ �Ͷ߸��� -> ������ Ÿ�ֿ̹� ���� ��Ʈ ����Ʈ ���
                balloon.GetComponent<Animator>().SetTrigger("Explosion");
            }
        }
    }

    // ǳ�� �Ͷ߸��� �����ϴ� ��Ʈ �̺�Ʈ ( ���� ǳ���� ��� ������ ������ ȣ��, ���� �� �Ⱥ��� ǳ�� �׳� ����� )
    public void BalloonParticleEffect(HeartBallon balloon)
    {
        // �κ� ������ �ƴ� ��� ����Ʈ ���� ����.
        if (isLobby == false)
        {
            StartCoroutine(IGetUserData());
        }
        else
        {
            // ��Ʈ ����Ʈ ���� -> ����Ʈ ������ ���� ���� ��������
            ParticleImage particle = Instantiate(heartEffectPrefab, GameObject.Find("MasterCanvas").transform).GetComponent<ParticleImage>();
            particle.SetBurst(0, 0, balloon.heartValue);

            // Attract�� ���� ���ΰ� �׳� �κ��ΰ��� ���� �޶�������.
            particle.emitterConstraintTransform = balloon.transform;
            if (gameManager.gameState == GameState.Ready)
                particle.attractorTarget = lobbyTargetTr;
            else
                particle.attractorTarget = quizTargetTr;

            particle.Play();

            // ���� ��Ʈ Ŀ���� �۾����� �ϴ°� ����
            // ���� ��Ʈ ���� �ö󰡴� ����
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

            // ������ ��Ʈ Ŀ���� �۾����� �ϴ� ���� ����
            // ������ ���� ��Ʈ ���� ���� ������Ʈ
            particle.onLastParticleFinished.AddListener(() =>
            {
                // �� ���� ��������� ����Ʈ�� ��� ������...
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
        // �κ� ������ �ƴ� ��� ����Ʈ ���� ����.
        if (isLobby == false)
        {
            StartCoroutine(IGetUserData());
        }
        else
        { 
            // ��Ʈ ����Ʈ ���� -> ����Ʈ ������ ���� ���� ��������
            ParticleImage particle = Instantiate(heartEffectPrefab, GameObject.Find("MasterCanvas").transform).GetComponent<ParticleImage>();
            particle.SetBurst(0, 0, balloon.heartValue);

            // Attract�� ���� ���ΰ� �׳� �κ��ΰ��� ���� �޶�������.
            particle.emitterConstraintTransform = balloon.transform;
            if (gameManager.gameState == GameState.Ready)
                particle.attractorTarget = lobbyTargetTr;
            else
                particle.attractorTarget = quizTargetTr;

            particle.Play();

            // ���� ��Ʈ Ŀ���� �۾����� �ϴ°� ����
            // ���� ��Ʈ ���� �ö󰡴� ����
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

            // ������ ��Ʈ Ŀ���� �۾����� �ϴ� ���� ����
            // ������ ���� ��Ʈ ���� ���� ������Ʈ
            particle.onLastParticleFinished.AddListener(() =>
            {
                // �� ���� ��������� ����Ʈ�� ��� ������...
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