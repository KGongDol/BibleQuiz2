using UnityEngine;

public class CancelDeleteAccount : MonoBehaviour
{
    public RectTransform containerRect;
    private void OnEnable()
    {
        GlobalValue.ResizeRect(containerRect, 0.9f);
    }
}
