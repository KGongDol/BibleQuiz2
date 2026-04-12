#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using TMPro;
using Doozy.Engine.UI;

/// <summary>
/// Unity 메뉴 Tools > BibleQuiz > Add Restore Purchases Button 을 실행하면
/// HeartStore의 Section_2에 '구매 복원' 버튼을 자동으로 추가하고 연결합니다.
/// 03.Game 씬이 열려 있는 상태에서 실행하세요.
/// </summary>
public static class AddRestoreButtonEditor
{
    [MenuItem("Tools/BibleQuiz/Add Restore Purchases Button")]
    static void AddRestoreButton()
    {
        HeartStore heartStore = Object.FindObjectOfType<HeartStore>();
        if (heartStore == null)
        {
            EditorUtility.DisplayDialog("오류", "HeartStore를 씬에서 찾을 수 없습니다.\n03.Game 씬을 열고 다시 실행하세요.", "확인");
            return;
        }

        if (heartStore.restoreBtn != null)
        {
            EditorUtility.DisplayDialog("알림", "구매 복원 버튼이 이미 연결되어 있습니다.", "확인");
            return;
        }

        // changeNickBtn을 복제해 동일한 비주얼로 버튼 생성
        UIButton sourceBtn = heartStore.changeNickBtn;
        if (sourceBtn == null)
        {
            EditorUtility.DisplayDialog("오류", "changeNickBtn이 연결되어 있지 않습니다.", "확인");
            return;
        }

        Transform section2 = sourceBtn.transform.parent;

        GameObject restoreBtnObj = Object.Instantiate(sourceBtn.gameObject, section2);
        restoreBtnObj.name = "UIButton - RestorePurchases";

        // 기존 버튼의 이벤트 리스너 초기화 (복제 시 그대로 복사되므로)
        UIButton newUIBtn = restoreBtnObj.GetComponent<UIButton>();
        newUIBtn.OnClick.OnTrigger.Event.RemoveAllListeners();

        // 버튼 텍스트를 '구매 복원'으로 변경
        TextMeshProUGUI[] texts = restoreBtnObj.GetComponentsInChildren<TextMeshProUGUI>(true);
        foreach (var t in texts)
        {
            // 아이콘 텍스트(1글자)는 건드리지 않고 레이블 텍스트만 변경
            if (t.text.Length > 1)
                t.text = "구매 복원";
        }

        // HeartStore.restoreBtn 슬롯에 연결
        SerializedObject so = new SerializedObject(heartStore);
        so.FindProperty("restoreBtn").objectReferenceValue = newUIBtn;
        so.ApplyModifiedProperties();

        EditorUtility.SetDirty(heartStore.gameObject);
        EditorSceneManager.MarkSceneDirty(heartStore.gameObject.scene);

        Debug.Log("[BibleQuiz] 구매 복원 버튼이 Section_2에 추가되었습니다. Ctrl+S로 씬을 저장하세요.");
        EditorUtility.DisplayDialog("완료", "구매 복원 버튼이 추가되었습니다.\nCtrl+S로 씬을 저장하세요.", "확인");
    }
}
#endif
