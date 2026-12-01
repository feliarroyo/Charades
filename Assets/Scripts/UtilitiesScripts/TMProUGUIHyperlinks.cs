using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Makes the &lt;link&gt; tags of a TextMeshPro text clickable, opening the link ID as a URL.
/// </summary>
[DisallowMultipleComponent()]
[RequireComponent(typeof(TextMeshProUGUI))]
public class TMProUGUIHyperlinks : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    private TextMeshProUGUI textMeshPro;
    private int pressedLinkIndex = -1;
    private Camera mainCamera;

    void Awake()
    {
        textMeshPro = GetComponent<TextMeshProUGUI>();

        mainCamera = Camera.main;
        if (textMeshPro.canvas.renderMode == RenderMode.ScreenSpaceOverlay) mainCamera = null;
        else if (textMeshPro.canvas.worldCamera != null) mainCamera = textMeshPro.canvas.worldCamera;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        pressedLinkIndex = GetLinkIndex(); // -1 if the pointer is not on a link
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        int linkIndex = GetLinkIndex();
        if (linkIndex != -1 && linkIndex == pressedLinkIndex) // Was pointer intersecting the same link as OnPointerDown?
        {
            TMP_LinkInfo linkInfo = textMeshPro.textInfo.linkInfo[linkIndex];
            Application.OpenURL(linkInfo.GetLinkID());
        }
        pressedLinkIndex = -1;
    }

    private int GetLinkIndex()
    {
        return TMP_TextUtilities.FindIntersectingLink(textMeshPro, Input.mousePosition, mainCamera);
    }
}
