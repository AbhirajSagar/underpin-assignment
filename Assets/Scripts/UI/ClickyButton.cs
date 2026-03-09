using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Shadow))]
public class ClickyButton : Button
{
    private Shadow ShadowCmp;
    private Vector2 OriginalPos;
    private Vector2 OriginalShadowDistance;

    protected override void Awake()
    {
        base.Awake();

        TryGetComponent(out ShadowCmp);

        OriginalPos = (transform as RectTransform).anchoredPosition;
        OriginalShadowDistance = ShadowCmp.effectDistance;
    }

    public override void OnPointerDown(PointerEventData eventData)
    {
        if(!IsInteractable()) return;
        base.OnPointerDown(eventData);

        (transform as RectTransform).DOAnchorPos(OriginalPos + OriginalShadowDistance, 0.08f);
        ShadowCmp.effectDistance = Vector2.zero;
    }

    public override void OnPointerUp(PointerEventData eventData)
    {
        base.OnPointerUp(eventData);

        (transform as RectTransform).DOAnchorPos(OriginalPos, 0.08f);
        ShadowCmp.effectDistance = OriginalShadowDistance;
    }
}