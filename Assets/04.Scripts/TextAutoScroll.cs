using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(ScrollRect), typeof(Mask), typeof(Image))]
public class TextAutoScroll : MonoBehaviour
{
    
    private ScrollRect scrollRect;
    private Mask mask;
    private Image maskImage;
    private RectTransform rectTransform; // RectTransform cache

    enum ScrollMoveDirection
    {
        ToFront,
        ToEnd,
    }

    [Header("Text Component in child"), SerializeField]
    public TextMeshProUGUI scrollText;

    [Header("If true, Text will go back to front immediately")]
    public bool scrollToFrontImmediately; // true일 경우 end에서 front까지 부드럽게 이동하는 것이 아니라 한 번에 이동

    [Header("How much will text go back to front?"), Range(0.001f, 1f)]
    public float scrollToFrontSpeed = 0.01f; // startpoint로 향하는 슬라이드 속도

    [Header("How much will text move to end each update"), Range(0.001f, 1f)]
    public float scrollToEndSpeed = 0.01f; // endpoint로 향하는 슬라이드 속도

    [Header("How long to pause at the end of the text?")] // end 포인트에 도달 후 얼마나 멈춰있을 건지
    public float endStopTime = 0.5f;
    private float currentEndStopTime = 0.0f; // 멈춰있는 동안 타이머

    [Header("How long to pause at the front of the text?")] // start 포인트에 도달 후 얼마나 멈춰있을 건지
    public float frontStopTime = 0.5f;
    private float currentFrontStopTime = 0.0f; // 멈춰있는 동안 타이머

    private ScrollMoveDirection direction = ScrollMoveDirection.ToEnd; // 현재 방향
    private Color maskImageColor = new Color(1f, 1f, 1f, 0.01f);
    private float position = 0.0f;

    private void Awake()
    {
        if (!scrollRect)
        {
            scrollRect = GetComponent<ScrollRect>();
        }
        if (!mask)
        {
            mask = GetComponent<Mask>();
        }
        if (!maskImage)
        {
            maskImage = GetComponent<Image>();
        }
        if (!rectTransform)
        {
            rectTransform = GetComponent<RectTransform>();
        }

        maskImage.raycastTarget = false;
        mask.enabled = true;
        scrollText.maskable = true;
    }

    private void OnValidate() // Inspector에서 값을 수정할 때마다 호출
    {
        if (!scrollRect)
        {
            scrollRect = GetComponent<ScrollRect>();
        }
        if (!mask)
        {
            mask = GetComponent<Mask>();
        }
        if (!maskImage)
        {
            maskImage = GetComponent<Image>();
        }
        if (!rectTransform)
        {
            rectTransform = GetComponent<RectTransform>();
        }

        if (scrollRect && !(scrollRect.content))
        {
            scrollText = GetComponentInChildren<TextMeshProUGUI>();
            scrollText.text = "";
            scrollText.raycastTarget = false; // Set this true if need to raycast text.

            RectTransform textRectTransform = scrollText.rectTransform;
            textRectTransform.parent = transform;
            textRectTransform.sizeDelta = new Vector2(scrollText.preferredWidth, rectTransform.rect.height);
            textRectTransform.localPosition = Vector2.zero;

            scrollRect.content = textRectTransform;
        }

        // Turn off the mask so that you can see the text in the editor.
        if (mask)
        {
            //mask.showMaskGraphic = false;
        }
        if (scrollText)
        {
            scrollText.maskable = false;
        }
        if (maskImage)
        {
            //maskImage.color = maskImageColor;
        }
    }

    private void LateUpdate()
    {
        if (Mathf.Approximately(position, 1.0f))
        {
            // Reset the stop timer before text goes front
            currentFrontStopTime = 0f;
            direction = ScrollMoveDirection.ToFront;
        }
        else if (Mathf.Approximately(position, 0.0f))
        {
            // Reset the stop timer before text goes end
            currentEndStopTime = 0f;
            direction = ScrollMoveDirection.ToEnd;
        }

        switch (direction)
        {
            case ScrollMoveDirection.ToFront:
                ScrollTextToFront();
                break;
            case ScrollMoveDirection.ToEnd:
                ScrollTextToEnd();
                break;
        }

        scrollRect.horizontalNormalizedPosition = position;
    }

    private void ScrollTextToFront()
    {
        if (scrollToFrontImmediately)
        {
            position = 0;
            return;
        }

        if (currentEndStopTime < endStopTime)
        {
            currentEndStopTime += Time.deltaTime;
        }
        else
        {
            position = Mathf.Clamp(position - scrollToFrontSpeed, 0f, 1f);
        }
    }

    private void ScrollTextToEnd()
    {
        if (currentFrontStopTime < frontStopTime)
        {
            currentFrontStopTime += Time.deltaTime;
        }
        else
        {
            position = Mathf.Clamp(position + scrollToEndSpeed, 0f, 1f);
        }
    }
}
