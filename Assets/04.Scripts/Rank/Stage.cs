using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.UI;
using Doozy.Engine.UI;

public class Stage : MonoBehaviour
{
    public GameObject[] rankerRoot;
    public Image[] headSkinImg;
    public Image[] bodySkinImg;
    public Image[] legSkinImg;
    public Image[] hairClothImg;
    public Image[] shirtClothImg;
    public Image[] pantsClothImg;
    public Image[] shoesClothImg;
    public Image[] glassesImg;
    public Image[] earingImg;
    public Image[] paintingImg;
    public Image[] eyeImg;
    public Image[] lipImg;

    public Transform[] effectFrontTr;
    public Transform[] effectBackTr;

    public GameObject[] lights;
    public Transform rankersTr;

    internal List<GameObject> effectList = new List<GameObject>();

    float timer = 1.0f;
    bool isTurnOff = true;

    internal int rankerLength = 0; // 할당 안된 순위는 아예 사진 꺼놓게
    private void Start()
    {
        timer = 1.0f;

        if (rankerLength < 3)
        {
            for (int i = rankerLength; i < rankerRoot.Length; i++)
            {
                rankerRoot[i].SetActive(false);
            }
        }

        Image[] allImgs = rankersTr.GetComponentsInChildren<Image>();
        for(int i = 0; i < allImgs.Length; i++)
        {
            allImgs[i].color = Color.black;

            if (allImgs[i].sprite != null)
            {
                allImgs[i].gameObject.SetActive(true);
            }
            //else
            //{
            //    allImgs[i].color = new Color(255.0f, 255.0f, 255.0f, 0.0f);
            //}
        }
    }

    private void OnDisable()
    {
        for(int i =0; i<lights.Length; i++)
        {
            lights[i].gameObject.SetActive(false);
        }

        for(int i =0; i < effectList.Count; i++)
        {
            Addressables.ReleaseInstance(effectList[i]);
        }

        for(int i =0; i < headSkinImg.Length; i++)
        {
            if (headSkinImg[i].sprite != null)
                Addressables.Release(headSkinImg[i].sprite);
        }

        for (int i = 0; i < bodySkinImg.Length; i++)
        {
            if (bodySkinImg[i].sprite != null)
                Addressables.Release(bodySkinImg[i].sprite);
        }
        for (int i = 0; i < legSkinImg.Length; i++)
        {
            if (legSkinImg[i].sprite != null)
                Addressables.Release(legSkinImg[i].sprite);
        }

        for (int i = 0; i < hairClothImg.Length; i++)
        {
            if (hairClothImg[i].sprite != null)
                Addressables.Release(hairClothImg[i].sprite);
        }
        for (int i = 0; i < shirtClothImg.Length; i++)
        {
            if (shirtClothImg[i].sprite != null)
                Addressables.Release(shirtClothImg[i].sprite);
        }
        for (int i = 0; i < pantsClothImg.Length; i++)
        {
            if (pantsClothImg[i].sprite != null)
                Addressables.Release(pantsClothImg[i].sprite);
        }
        for (int i = 0; i < shoesClothImg.Length; i++)
        {
            if (shoesClothImg[i].sprite != null)
                Addressables.Release(shoesClothImg[i].sprite);
        }
        for (int i = 0; i < glassesImg.Length; i++)
        {
            if (glassesImg[i].sprite != null)
                Addressables.Release(glassesImg[i].sprite);
        }
        for (int i = 0; i < earingImg.Length; i++)
        {
            if (earingImg[i].sprite != null)
                Addressables.Release(earingImg[i].sprite);
        }
        for (int i = 0; i < paintingImg.Length; i++)
        {
            if (paintingImg[i].sprite != null)
                Addressables.Release(paintingImg[i].sprite);
        }

        for (int i = 0; i < eyeImg.Length; i++)
        {
            if (eyeImg[i].sprite != null)
                Addressables.Release(eyeImg[i].sprite);
        }
        for (int i = 0; i < lipImg.Length; i++)
        {
            if (lipImg[i].sprite != null)
                Addressables.Release(lipImg[i].sprite);
        }
    }

    private void Update()
    {
        if (timer > 0)
            timer -= Time.deltaTime;
        else
        { 
            if(isTurnOff == true)
            {
                isTurnOff = false;
                SoundManager.instance.PlaySFXSound(SFX.spotlight);

                int lightOn = lights.Length;
                if(rankerLength < 3)
                {
                    lightOn = rankerLength;
                }
                for (int i = 0; i < lightOn; i++)
                {
                    lights[i].gameObject.SetActive(true);
                }

                Image[] allImgs = rankersTr.GetComponentsInChildren<Image>();
                for (int i = 0; i < allImgs.Length; i++)
                {
                    if (allImgs[i].sprite != null)
                    {
                        allImgs[i].gameObject.SetActive(true);
                        allImgs[i].color = new Color(255.0f, 255.0f, 255.0f, 1.0f);
                    }
                    else if(allImgs[i].sprite == null)
                    {
                        allImgs[i].color = new Color(255.0f, 255.0f, 255.0f, 0.0f);
                    }
                }
            }
        }
    }

    public void DestroyThis()
    {
        Destroy(gameObject);
    }
}
