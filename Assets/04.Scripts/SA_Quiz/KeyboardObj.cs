using UnityEngine;

public class KeyboardObj : MonoBehaviour
{
    public GameObject[] keyboardSkinList;
    public Sprite[] selectIcon;
    public Sprite[] paymentSpr;
    const string prefsKey = "EquipKeyboard";

    public void InitKeySkins()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            KeySkin keySkin = transform.GetChild(i).GetComponent<KeySkin>();
            keySkin.keyboardObj = this;
            keySkin.skinId = i;
            keySkin.InitKeySkin(); // 각 키보드마다 버튼 세팅
            keySkin.isLock = true;

            // 유저 정보 비교해서 키보드 구매했는지 검사
            for(int j =0; j < GlobalValue.userKeySkins.Length; j ++)
            {
                if(i == GlobalValue.userKeySkins[j])
                {
                    keySkin.isLock = false;
                }
            }

            if (i == 0)
                keySkin.isLock = false;

            keySkin.RefreshLockPanel();
        }

        if (PlayerPrefs.HasKey(prefsKey))
        {
            ChangeKeySkin(PlayerPrefs.GetInt(prefsKey));
        }
        else
        {
            // 기존에 장착한 키보드가 없다면...
            PlayerPrefs.SetInt(prefsKey, 0);
            ChangeKeySkin(0);
        }
    }

    public void ChangeKeySkin(int idx)
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            if(i == idx)
            {
                transform.GetChild(i).gameObject.SetActive(true);
                PlayerPrefs.SetInt(prefsKey, idx);
            }
            else
                transform.GetChild(i).gameObject.SetActive(false);
        }
    }
}
