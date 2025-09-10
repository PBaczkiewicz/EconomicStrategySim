using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UICityPanel : MonoBehaviour
{
    [Header("Main City Info")]
    public TextMeshProUGUI cityNameText;
    [SerializeField] private float expandAnimationTime = 0.25f;   // czas animacji w sekundach

    [Header("Left panel")]
    [SerializeField] private RectTransform leftExpandablePanel; // panel do rozwijania
    [SerializeField] private Button leftExpandablePanelButton;           // przycisk do otwierania/zamykania
    [SerializeField] private float leftPanelStandardWidth = 200f;   // standardowa szerokoœæ w px
    [SerializeField] private float leftPanelExpandedWidth = 300f;    // docelowa szerokoœæ w px
    private bool leftPanelIsExpanded = false;
    private Coroutine leftPanelAnimRoutine;
    //public Transform arrow; // strza³ka do wskazania stanu


    public void HideCityPanel()
    {
        if(leftPanelIsExpanded)LeftPanelToggle();
        gameObject.SetActive(false);
    }
    private void Awake()
    {
        if (leftExpandablePanelButton != null)
            leftExpandablePanelButton.onClick.AddListener(LeftPanelToggle);
        if (leftExpandablePanel != null)
            leftExpandablePanel.pivot = new Vector2(1f, 0.5f);
        // startowo zwiniêty
        if (leftExpandablePanel != null)
            leftExpandablePanel.sizeDelta = new Vector2(leftPanelStandardWidth, leftExpandablePanel.sizeDelta.y);
    }

    private void LeftPanelToggle()
    {
        leftPanelIsExpanded = !leftPanelIsExpanded;

        if (leftPanelAnimRoutine != null)
            StopCoroutine(leftPanelAnimRoutine);

        leftPanelAnimRoutine = StartCoroutine(LeftPanelAnimateWidth(leftPanelIsExpanded));

        if (leftExpandablePanelButton != null)
        {
            // prosta animacja obrotu strza³ki
            leftExpandablePanelButton.transform.rotation = Quaternion.Euler(0, 0, leftPanelIsExpanded ? 180 : 0);
        }
    }

    private IEnumerator LeftPanelAnimateWidth(bool expand)
    {
        float start = leftExpandablePanel.sizeDelta.x;
        float end = expand ? leftPanelExpandedWidth + leftPanelStandardWidth : leftPanelStandardWidth;
        float elapsed = 0f;

        while (elapsed < expandAnimationTime)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / expandAnimationTime));
            float newWidth = Mathf.Lerp(start, end, t);
            leftExpandablePanel.sizeDelta = new Vector2(newWidth, leftExpandablePanel.sizeDelta.y);
            yield return null;
        }

        leftExpandablePanel.sizeDelta = new Vector2(end, leftExpandablePanel.sizeDelta.y);
        leftPanelAnimRoutine = null;
    }
}