
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.UI;
using UnityEditor.SceneManagement;

public class BalatroCard : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler, IPointerEnterHandler, IPointerExitHandler, IPointerUpHandler, IPointerDownHandler
{
    private Canvas canvas;
    private CanvasGroup CanvasGroup;
    private Image imageComponent;
    [SerializeField] private bool instantiateVisual = true;
    private BalatroVisualCardsHandler visualHandler;
    private Vector3 offset;

    [Header("Movement")]
    [SerializeField] private float moveSpeedLimit = (float)(2560 * 0.5 / 0.16 * 0.8);// pixels per sec  

    [Header("Selection")]
    public bool Selected;
    public float SelectionOffset = 50;
    private float pointerDownTime;
    private float pointerUpTime;

    [Header("Visual")]
    [SerializeField] private GameObject cardVisualPrefab;
    [HideInInspector] public BalatroCardVisual CardVisual;

    [Header("States")]
    public bool IsHovering;
    public bool IsDragging;
    [HideInInspector] public bool WasDragged;

    [Header("Events")]
    [HideInInspector] public UnityEvent<BalatroCard> PointerEnterEvent;
    [HideInInspector] public UnityEvent<BalatroCard> PointerExitEvent;
    [HideInInspector] public UnityEvent<BalatroCard, bool> PointerUpEvent;
    [HideInInspector] public UnityEvent<BalatroCard> PointerDownEvent;
    [HideInInspector] public UnityEvent<BalatroCard> BeginDragEvent;
    [HideInInspector] public UnityEvent<BalatroCard> EndDragEvent;
    [HideInInspector] public UnityEvent<BalatroCard, bool> SelectEvent;
    [HideInInspector] public UnityEvent<BalatroCard, bool> CardPlayEvent;
	void Awake()
	{
		CanvasGroup = GetComponent<CanvasGroup>();
        if (CanvasGroup == null)
            CanvasGroup = gameObject.AddComponent<CanvasGroup>();
	}
	void Start()
    {
        canvas = GetComponentInParent<Canvas>();
        imageComponent = GetComponent<Image>();
        if (!instantiateVisual)
            return;
        visualHandler = FindAnyObjectByType<BalatroVisualCardsHandler>();
        CardVisual = Instantiate(cardVisualPrefab, visualHandler ? visualHandler.transform : canvas.transform).GetComponent<BalatroCardVisual>();
        
        CardVisual.Initialize(this);
    }

    void Update()
    {
        //TODO 改到drag中
        ClampPosition();
        if (IsDragging)
        {
            Vector2 targetPosition = Input.mousePosition - offset;
            Vector2 direction = (targetPosition - (Vector2)transform.position).normalized;
            Vector2 velocity = direction * Mathf.Min(moveSpeedLimit, Vector2.Distance(transform.position, targetPosition) / Time.deltaTime);
            // Vector2 velocity = direction * Vector2.Distance(transform.position, targetPosition) / Time.deltaTime;
            transform.Translate(velocity * Time.deltaTime);
        }
    }

    void ClampPosition()
    {
        float screenWidth = Screen.width;
        float screenHeight = Screen.height;
        
        Vector2 clampedPosition = transform.position;
        clampedPosition.x = Mathf.Clamp(transform.position.x, 0, Screen.width);
        clampedPosition.y = Mathf.Clamp(transform.position.y, 0, Screen.height);
        transform.position = new Vector3(clampedPosition.x, clampedPosition.y, 0);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        BeginDragEvent.Invoke(this);
        // Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 mousePosition = Input.mousePosition;
        offset = mousePosition - (Vector2)transform.position;
        IsDragging = true;
        // canvas.GetComponent<GraphicRaycaster>().enabled = false;
        CanvasGroup.blocksRaycasts = false;
        imageComponent.raycastTarget = false;

        WasDragged = true;
    }

    public void OnDrag(PointerEventData eventData)
    {
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        EndDragEvent.Invoke(this);
        IsDragging = false;
        // canvas.GetComponent<GraphicRaycaster>().enabled = true;
        imageComponent.raycastTarget = true;
        CanvasGroup.blocksRaycasts = true;
        // CheckDropZones();

        StartCoroutine(FrameWait());

        IEnumerator FrameWait()
        {
            yield return new WaitForEndOfFrame();
            WasDragged = false;
        }
    }
    // private void CheckDropZones()
    // {
    //     // 查找所有实现了 ICardDropZone 接口的对象
    //     var dropZones = FindObjectsOfType<ICardDropZone>();
        
    //     foreach (var obj in dropZones)
    //     {
    //         if (obj is ICardDropZone dropZone)
    //         {
    //             // 使用世界坐标转换以适配Overlay Canvas
    //             Vector2 worldPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
    //             if (dropZone.IsPointInside(Input.mousePosition) && dropZone.CanAcceptCard(this))
    //             {
    //                 dropZone.OnCardDropped(this);
    //                 CardPlayEvent?.Invoke(this, true); // 触发卡牌播放事件
    //                 break; // 找到一个区域后就停止检查
    //             }
    //         }
    //     }
    // }
    public void OnPointerEnter(PointerEventData eventData)
    {
        PointerEnterEvent.Invoke(this);
        IsHovering = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        PointerExitEvent.Invoke(this);
        IsHovering = false;
    }


    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left)
            return;

        PointerDownEvent.Invoke(this);
        pointerDownTime = Time.time;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left)
            return;

        pointerUpTime = Time.time;

        PointerUpEvent.Invoke(this, pointerUpTime - pointerDownTime > .2f);

        if (pointerUpTime - pointerDownTime > .2f)
            return;

        if (WasDragged)
            return;

        Selected = !Selected;
        SelectEvent.Invoke(this, Selected);

        if (Selected)
            transform.localPosition += (CardVisual.transform.up * SelectionOffset);
        else
            transform.localPosition = Vector3.zero;
    }

    public void Deselect()
    {
        if (Selected)
        {
            Selected = false;
            if (Selected)
                transform.localPosition += (CardVisual.transform.up * 50);
            else
                transform.localPosition = Vector3.zero;
        }
    }


    public int SiblingAmount()
    {
        return transform.parent.CompareTag("Slot") ? transform.parent.parent.childCount - 1 : 0;
    }

    public int ParentIndex()
    {
        return transform.parent.CompareTag("Slot") ? transform.parent.GetSiblingIndex() : 0;
    }

    public float NormalizedPosition()
    {
        return transform.parent.CompareTag("Slot") ? ExtensionMethods.Remap((float)ParentIndex(), 0, (float)(transform.parent.parent.childCount - 1), 0, 1) : 0;
    }

    private void OnDestroy()
    {
        if(CardVisual != null)
        Destroy(CardVisual.gameObject);
    }
}
