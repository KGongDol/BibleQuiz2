using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.UI;
using Doozy.Engine.UI;
using TMPro;

public class ItemCardNode : MonoBehaviour
{
    public AnimationCurve animCurve;

    public UserItem         userItem;
    public Image            itemImage;
    public GameObject       selectedBorder;
    public TextMeshProUGUI  itemName;
    public TextMeshProUGUI  equipmentText;
    internal int index = -1;
    UIButton                myBtn;
    internal ItemType type;
    internal bool selected = false;
    internal string effectPath;
    public Transform productTr;

    public GameObject headImg;
    public GameObject bodyImg;
    public GameObject legImg;

    internal List<GameObject> effectList = new List<GameObject>();

    private void OnDestroy()
    {
        if(itemImage.sprite != null)
            Addressables.Release(itemImage.sprite);

        for(int i =0; i < effectList.Count; i++)
        {
            Addressables.ReleaseInstance(effectList[i]);
        }
    }

    private void OnEnable()
    {
        StartCoroutine(IPlayAnimOn());
    }

    void Start()
    {
        myBtn = GetComponent<UIButton>();
        if(myBtn != null)
        {
            myBtn.OnClick.OnTrigger.Event.AddListener(() => 
            {
                // 캐릭터 옷 미리보기
                Closet myCloset = FindObjectOfType<Closet>();

                // 악세서리 및 효과 오브젝트 켜기
                if (userItem.itemType == ItemType.glasses)
                {
                    myCloset.glassesImage.gameObject.SetActive(true);
                }
                else if (userItem.itemType == ItemType.earing)
                {
                    myCloset.earingImage.gameObject.SetActive(true);
                }
                else if (userItem.itemType == ItemType.painting)
                {
                    myCloset.paintingImage.gameObject.SetActive(true);
                }

                if (userItem.itemType != ItemType.effect)
                    myCloset.PutOnCloth(itemImage.sprite, type);

                if (!myCloset.ModifySelectedItemList(this))
                {
                    if (userItem.itemType == ItemType.effect)
                    {
                        myCloset.PutOnEffect(effectPath);
                    }
                }
                GlobalValue.HapticVibration();

                // 원래 켜져있던 테두리 끄기 & 현재 선택한 아이템 카드 테두리 켜기
                // 선택한 아이템 리스트 수정하기 (같은 타입별로 하나씩만 가능)

                // 장착한 아이템 리스트
                // 선택한 아이템 리스트
                // 둘이 비교해서 다르면 적용 버튼 켜기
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
