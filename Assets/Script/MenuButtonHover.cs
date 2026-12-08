using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class MenuButtonHover : MonoBehaviour, IPointerEnterHandler
{
    public MenuArrow menuArrow;

    public void OnPointerEnter(PointerEventData eventData)
    {
        menuArrow.MoveTo(GetComponent<RectTransform>());
    }
}
