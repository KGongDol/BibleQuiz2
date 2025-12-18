using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Doozy.Engine.UI;
using UnityEngine.AddressableAssets;

public class FriendCardNode : MonoBehaviour
{
    public AnimationCurve animCurve;

    public Image characterImg;
    public TextMeshProUGUI nameText;
    public GameObject selectBorder;
    UIButton myBtn;

    public ClosetFriend closetFriend;
    internal UserFriend userFriend;

    private void OnEnable()
    {
        StartCoroutine(IPlayAnimOn());
    }

    private void OnDestroy()
    {
        Addressables.Release<Sprite>(characterImg.sprite);
    }

    void Start()
    {
        myBtn = GetComponent<UIButton>(); 
        if(myBtn != null)
        {
            myBtn.OnClick.OnTrigger.Event.AddListener(() =>
            {
                closetFriend = FindObjectOfType<ClosetFriend>();
                if (closetFriend != null)
                {
                    // 이미 띄워져있는 친구를 다시 누른것이라면 새로 띄우지 않고 지우기만 함.
                    if (closetFriend.infoView != null)
                    {
                        if (closetFriend.infoView.GetComponent<FriendInfo>().nameText.text == nameText.text)
                        {
                            // 이미 infoView가 띄워져 있는 상태라면
                            closetFriend.infoView.Hide(); // 숨기기 ( 숨기면 자동파괴 됨 )
                            closetFriend.infoView = null;
                            return;
                        }
                        else
                        {
                            // 이미 infoView가 띄워져 있는 상태라면
                            closetFriend.infoView.Hide(); // 숨기기 ( 숨기면 자동파괴 됨 )
                            closetFriend.infoView = null;
                        }
                    }
                    
                    UIPopup popup = UIPopup.GetPopup("FriendInfo");
                    if (popup != null)
                    {
                        popup.Show();

                        FriendInfo info = popup.GetComponent<FriendInfo>();
                        closetFriend.infoView = info.GetComponent<UIView>();
                        info.nameText.text = userFriend.friend.name;
                        info.level.text = "Lv " + userFriend.level;
                        info.friendImage.sprite = characterImg.sprite;
                        info.characType = userFriend.friend.characType;
                        if (userFriend.friend.specialAbility != SpecialAbility.None)
                        {
                            //info.specialAbilityGroup.SetActive(true);
                            info.sa = userFriend.friend.specialAbility;
                            info.specialAbility.text = ((SpecialAbilityKor)userFriend.friend.specialAbility).ToString();
                        }
                        else
                        {
                            info.specialAbility.text = "없음";
                            //info.specialAbilityGroup.SetActive(false);
                        }

                        info.userFriend = userFriend;
                        if (userFriend.friend.characType == CharacType.Careful)
                            info.typeText.text = "신중한";
                        else if (userFriend.friend.characType == CharacType.Bold)
                            info.typeText.text = "대담한";
                        else if (userFriend.friend.characType == CharacType.Detailed)
                            info.typeText.text = "꼼꼼한";
                        else if (userFriend.friend.characType == CharacType.Fast)
                            info.typeText.text = "성급한";
                        else if (userFriend.friend.characType == CharacType.Impromptu)
                            info.typeText.text = "즉흥적인";
                        else if (userFriend.friend.characType == CharacType.Irresolution)
                            info.typeText.text = "우유부단";
                    }
                }

                GlobalValue.HapticVibration();
            });
        }
    }

    IEnumerator IPlayAnimOn()
    {
        float timer = 0.0f;
        while (true)
        {
            float scale = animCurve.Evaluate(timer);
            transform.localScale = new Vector2(scale, scale);

            if (timer > 1.0f)
            {
                yield break;
            }

            timer += Time.deltaTime * 5.0f;
            yield return null;
        }
    }
}
