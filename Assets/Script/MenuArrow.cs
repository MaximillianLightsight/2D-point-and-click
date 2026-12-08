using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuArrow : MonoBehaviour
{
    public RectTransform arrow;

    public void MoveTo(RectTransform target)
    {
        arrow.position = new Vector3(
            arrow.position.x,
            target.position.y,
            arrow.position.z
        );
    }
}
