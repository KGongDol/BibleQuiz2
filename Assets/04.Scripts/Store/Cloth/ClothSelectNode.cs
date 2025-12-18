using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Doozy.Engine.UI;
using UnityEngine.UI;

public class ClothSelectNode : MonoBehaviour
{
    public TextMeshProUGUI productNameText;
    public TextMeshProUGUI priceText;
    public Image paymentImg;
    public UIButton cartNodeBtn;
    public AnimationCurve animCurve;
    Vector3 originScale = new Vector3(1.0f, 1.0f, 1.0f);

    internal Item item;

    void Start()
    {
        cartNodeBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            ShelfView view = GameObject.Find("View - Cloth").GetComponent<ShelfView>();

            for(int i =0; i<view.clothCart.Count; i++)
            {
                if(view.clothCart[i] == item)
                {
                    view.DeleteCartList(view.clothCart[i]);
                    view.clothCart.RemoveAt(i);
                    view.CalculationCartTotal();
                }
            }

            //if (view.clothCart.Count <= 0)
            //    StartCoroutine(view.payGroup.IPlayAnimOff());

            // 프리뷰&파트노드 새로고침
            //if (item.itemType == ItemType.hair)
            //{
            //    PartNode partNode = view.hairNodeObj.GetComponent<PartNode>();
            //    partNode.PlayAnimCo();

            //}
            //else if (item.itemType == ItemType.shirt || item.itemType == ItemType.tightShirt)
            //{
            //    PartNode partNode = view.shirtNodeObj.GetComponent<PartNode>();
            //    partNode.PlayAnimCo();

            //}
            //else if (item.itemType == ItemType.pants)
            //{
            //    PartNode partNode = view.pantsNodeObj.GetComponent<PartNode>();
            //    partNode.PlayAnimCo();

            //}
            //else if (item.itemType == ItemType.shoes)
            //{
            //    PartNode partNode = view.shoesNodeObj.GetComponent<PartNode>();
            //    partNode.PlayAnimCo();

            //}
            //else if (item.itemType == ItemType.glasses)
            //{
            //    PartNode partNode = view.glassesNodeObj.GetComponent<PartNode>();
            //    partNode.PlayAnimCo();

            //}
            //else if (item.itemType == ItemType.earing)
            //{
            //    PartNode partNode = view.earingNodeObj.GetComponent<PartNode>();
            //    partNode.PlayAnimCo();

            //}
            //else if (item.itemType == ItemType.painting)
            //{
            //    PartNode partNode = view.paintingNodeObj.GetComponent<PartNode>();
            //    partNode.PlayAnimCo();

            //}
            //else if (item.itemType == ItemType.effect)
            //{
            //    PartNode partNode = view.effectNodeObj.GetComponent<PartNode>();
            //    partNode.PlayAnimCo();
            //}
            //else if(item.itemType == ItemType.eye)
            //{
            //    PartNode partNode = view.eyeNodeObj.GetComponent<PartNode>();
            //    partNode.PlayAnimCo();
            //}
            //else if(item.itemType == ItemType.lip)
            //{
            //    PartNode partNode = view.lipNodeObj.GetComponent<PartNode>();
            //    partNode.PlayAnimCo();
            //}

            view.RefreshClothPreviewImage();
        });

        StartCoroutine(IPlayAnim());
    }

    public IEnumerator IPlayAnim()
    {
        float timer = 0.0f;
        while(true)
        {
            float scale = animCurve.Evaluate(timer);
            transform.localScale = new Vector2(scale, scale);

            if(timer > 1.0f)
            {
                yield break;
            }

            timer += Time.deltaTime * 5.0f;
            yield return null;
        }
    }

    public IEnumerator IPlayAnimOff()
    {
        float timer = 1.0f;
        while (true)
        {
            float scale = animCurve.Evaluate(timer);
            transform.localScale = new Vector2(scale, scale);

            if (timer < 0.0f)
            {
                Destroy(gameObject);
                yield break;
            }

            timer -= Time.deltaTime * 5.0f;
            yield return null;
        }
    }
}
