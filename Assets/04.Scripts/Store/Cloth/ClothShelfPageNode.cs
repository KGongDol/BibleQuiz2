using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using TMPro;
using UnityEngine.UI;

public class ClothShelfPageNode : MonoBehaviour
{
    public GameObject clothProduct;
    public Item[] products;
    public Transform productGroupTr;

    public void InitProduct()
    {
        for(int i = 0; i < products.Length; i++)
        {
            ClothProduct product = Instantiate(clothProduct, productGroupTr).GetComponent<ClothProduct>();
            product.item = products[i];

            foreach(UserItem userItem in GlobalValue.userItemList)
            {
                if (userItem.itemId == products[i].no)
                { 
                    product.soldOutObj.SetActive(true);
                    product.productBtn.Interactable = false;
                }
            }

            string typePath = "";

            if (products[i].itemType == ItemType.hair)
                typePath = "Hair/S_H_";
            else if (products[i].itemType == ItemType.shirt || products[i].itemType == ItemType.tightShirt)
                typePath = "Shirt/S_S_";
            else if (products[i].itemType == ItemType.pants)
                typePath = "Pants/S_P_";
            else if (products[i].itemType == ItemType.shoes)
                typePath = "Shoes/S_O_";
            else if (products[i].itemType == ItemType.glasses)
                typePath = "Accessory/S_G_";
            else if (products[i].itemType == ItemType.earing)
                typePath = "Accessory/S_E_";
            else if (products[i].itemType == ItemType.painting)
                typePath = "Accessory/S_A_";
            else if (products[i].itemType == ItemType.eye)
                typePath = "Eye/";
            else if (products[i].itemType == ItemType.lip)
                typePath = "Lip/";

            string path = GlobalValue.charStandPath + typePath + products[i].path + ".png";

            if (products[i].itemType == ItemType.eye)
                path = GlobalValue.charStandPath + typePath + products[i].path + "/" + products[i].path + "_" + GlobalValue.userData.eyeColor + ".png";
            else if(products[i].itemType == ItemType.lip)
                path = GlobalValue.charStandPath + typePath + products[i].path + "/" + products[i].path + "_" + GlobalValue.userData.lipColor + ".png";
            
            if(products[i].itemType != ItemType.effect)
            {
                Addressables.LoadAssetAsync<Sprite>(path).Completed += (spr) =>
                {
                    product.clothImg.sprite = spr.Result;
                };
            }
            else if(products[i].itemType == ItemType.effect)
            {
                product.clothImg.gameObject.SetActive(false); // 기존 이미지 끄기
                product.headImg.SetActive(false);
                product.bodyImg.SetActive(false);
                product.legImg.SetActive(false);

                // 이펙트일 경우
                GlobalValue globalValue = FindObjectOfType<GlobalValue>();
                string itemPath = products[i].path;

                foreach (AssetReferenceGameObject effect in globalValue.effectUI_Front_Prefabs_Ref)
                {
                    Addressables.LoadResourceLocationsAsync(effect).Completed += (handle) =>
                    {
                        for(int k =0; k < handle.Result.Count; k++)
                        {
                            string key = handle.Result[k].PrimaryKey;
                            if(key.Contains(itemPath + "_Front"))
                            {
                                Addressables.InstantiateAsync(key, product.productTr).Completed += (obj) =>
                                {
                                    GameObject effectImg = obj.Result;
                                    RectTransform imgRect = effectImg.GetComponent<RectTransform>();

                                    imgRect.anchorMin = new Vector2(0.5f, 0.5f);
                                    imgRect.anchorMax = new Vector2(0.5f, 0.5f);
                                    imgRect.sizeDelta = new Vector2(256.0f, 256.0f);
                                    imgRect.localScale = Vector2.one;
                                    imgRect.anchoredPosition = new Vector2(3, -1);
                                    product.effectList.Add(effectImg);
                                    #region 이전
                                    //int childCount = obj.Result.transform.childCount;

                                    //// 오브젝트가 자식 둘 이상으로 이루어져 있는 경우(자식 하나만 띡 붙어있는 경우는 없음)
                                    //for (int j = 0; j < childCount; j++)
                                    //{
                                    //    GameObject effectImg = new GameObject("EffectImg");
                                    //    effectImg.transform.parent = product.productTr;
                                    //    effectImg.transform.localPosition = Vector2.zero;
                                    //    Image img = effectImg.AddComponent<Image>();
                                    //    RectTransform rect = effectImg.GetComponent<RectTransform>();
                                    //    rect.sizeDelta = product.productTr.GetComponent<RectTransform>().sizeDelta;
                                    //    rect.localScale = Vector2.one;
                                    //    Sprite sprite = obj.Result.transform.GetChild(j).GetComponentInChildren<SpriteRenderer>().sprite;
                                    //    Debug.LogWarning(sprite.name);

                                    //    img.sprite = sprite;
                                    //    if (obj.Result.transform.GetChild(j).name.Contains("_Back"))
                                    //    {
                                    //        effectImg.transform.SetAsFirstSibling();
                                    //    }
                                    //}

                                    // 오브젝트가 본체 하나로 이루어져 있는 경우
                                    //if (childCount == 0)
                                    //{
                                    //    GameObject effectImg = new GameObject("EffectImg");
                                    //    effectImg.transform.parent = product.productTr;
                                    //    effectImg.transform.localPosition = Vector2.zero;
                                    //    Image img = effectImg.AddComponent<Image>();
                                    //    RectTransform rect = effectImg.GetComponent<RectTransform>();
                                    //    rect.sizeDelta = product.productTr.GetComponent<RectTransform>().sizeDelta;
                                    //    rect.localScale = Vector2.one;
                                    //    Sprite sprite = obj.Result.transform.GetComponent<SpriteRenderer>().sprite;
                                    //    img.sprite = sprite;
                                    //    if (obj.Result.transform.name.Contains("_Back"))
                                    //    {
                                    //        effectImg.transform.SetAsFirstSibling();
                                    //    }
                                    //}

                                    //Addressables.ReleaseInstance(obj);
                                    //Destroy(obj.Result);
                                    #endregion
                                };
                                break;
                            }
                        }
                        Addressables.Release(handle);
                    };
                }

                foreach (AssetReferenceGameObject effect in globalValue.effectUI_Back_Prefabs_Ref)
                {
                    Addressables.LoadResourceLocationsAsync(effect).Completed += (handle) =>
                    {
                        for (int i = 0; i < handle.Result.Count; i++)
                        {
                            string key = handle.Result[i].PrimaryKey;

                            if (key.Contains(itemPath + "_Back"))
                            {
                                Addressables.InstantiateAsync(key, product.productTr).Completed += (obj) =>
                                {
                                    GameObject effectImg = obj.Result;
                                    RectTransform imgRect = effectImg.GetComponent<RectTransform>();
                                    imgRect.SetAsFirstSibling();

                                    imgRect.anchorMin = new Vector2(0.5f, 0.5f);
                                    imgRect.anchorMax = new Vector2(0.5f, 0.5f);
                                    imgRect.sizeDelta = new Vector2(256.0f, 256.0f);
                                    imgRect.localScale = Vector2.one;
                                    imgRect.anchoredPosition = new Vector2(3, -1);
                                    product.effectList.Add(effectImg);
                                };
                                break;
                            }
                        }
                        Addressables.Release(handle);
                    };
                }
            }
        }
    }
}
