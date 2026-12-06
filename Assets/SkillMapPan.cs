using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class SkillMapPan : MonoBehaviour, IDragHandler
{
    public RectTransform mapRect;
    public bool limitPan = false;
    public Vector2 minBounds = new Vector2(-500f, -500f);
    public Vector2 maxBounds = new Vector2(500f, 500f);
    private Canvas canvas;
    // Start is called before the first frame update
    void Start()
    {
        canvas = GetComponentInParent<Canvas>();
    }

    // Update is called once per frame
    public void OnDrag(PointerEventData eventData)
    {
        if(eventData.button != PointerEventData.InputButton.Left)
        {
            return;
        }
        float scaleFactor = canvas.scaleFactor;
        mapRect.anchoredPosition += eventData.delta / scaleFactor;
        if (limitPan)
        {
            Vector2 clampedPos = mapRect.anchoredPosition;
            clampedPos.x = Mathf.Clamp(clampedPos.x, minBounds.x, maxBounds.x);
            clampedPos.y = Mathf.Clamp(clampedPos.y, minBounds.y, maxBounds.y);
            mapRect.anchoredPosition = clampedPos;
        }
    }
}
