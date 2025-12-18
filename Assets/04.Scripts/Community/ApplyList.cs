using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Doozy.Engine.UI;

public class ApplyList : MonoBehaviour
{
    public Transform contentTr;
    public GameObject applyPrefab;
    public UIButton closeBtn;

    internal List<Apply> myApplyList = new List<Apply>();
    public RectTransform containerTr;

    private void OnEnable()
    {
        GlobalValue.ResizeRect(containerTr, 0.8f);
    }
    void Start()
    {
        InitApplyList();

        closeBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            GetComponent<UIPopup>().Hide();
        });
    }

    void InitApplyList()
    {
        for(int i =0; i<myApplyList.Count; i++)
        {
            ApplyNode node = Instantiate(applyPrefab, contentTr).GetComponent<ApplyNode>();
            node.no = myApplyList[i].no;
            node.noText.text = (i + 1).ToString();

            for(int j = 0; j < GlobalValue.communityList.Count; j++)
            {
                if(GlobalValue.communityList[j].no == myApplyList[i].no)
                {
                    node.commuNameText.text = GlobalValue.communityList[j].name;
                }
            }
        }
    }
}
