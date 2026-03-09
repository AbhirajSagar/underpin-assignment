using DG.Tweening;
using UnityEngine;

public class MarkerManager : MonoBehaviour
{
    private static MarkerManager Instance;

    [SerializeField] private Transform Player;
    [SerializeField] private RectTransform MarkerUI;
    [SerializeField] private Camera Cam;
    [SerializeField] private float EdgePadding = 50f;
    [SerializeField] private float ClearDistance = 1.5f;

    private Vector3 targetPos;
    private bool hasMarker;

    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(this);
    }

    public static void SetMarker(Vector3 Pos)
    {
        Instance.targetPos = Pos;
        Instance.hasMarker = true;
        Instance.MarkerUI.transform.DOComplete();
        Instance.MarkerUI.transform.localScale = Vector3.zero;
        Instance.MarkerUI.gameObject.SetActive(true);
        Instance.MarkerUI.DOScale(Vector3.one, 0.1f).SetEase(Ease.InOutBack);
    }
    private void Update()
    {
        if(!hasMarker) return;

        if(Vector3.Distance(Player.position, targetPos) <= ClearDistance)
        {
            hasMarker = false;
            Instance.MarkerUI.transform.DOComplete();
            Instance.MarkerUI.DOScale(Vector3.zero, 0.1f).SetEase(Ease.InOutBack).onComplete += () => 
            {
                Instance.MarkerUI.gameObject.SetActive(false);
            };        
            MarkerUI.gameObject.SetActive(false);
            return;
        }

        Vector3 screenPos = Cam.WorldToScreenPoint(targetPos);

        bool offScreen = screenPos.x < 0 || screenPos.x > Screen.width || screenPos.y < 0 || screenPos.y > Screen.height;

        if(offScreen)
        {
            screenPos.x = Mathf.Clamp(screenPos.x, EdgePadding, Screen.width - EdgePadding);
            screenPos.y = Mathf.Clamp(screenPos.y, EdgePadding, Screen.height - EdgePadding);
        }

        MarkerUI.position = screenPos;

        Vector2 dir = (targetPos - Player.position).normalized;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        MarkerUI.rotation = Quaternion.Euler(0, 0, angle);
    }
}