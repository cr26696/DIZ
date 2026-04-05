using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class BalatroCardVisual : MonoBehaviour
{
    private bool initialized = false;

    [Header("Card")]
    public BalatroCard ParentCard;
    private Transform cardTransform;
    [SerializeField] private Vector3 rotationDelta;
    private int savedIndex;
    [SerializeField] private Vector3 movementDelta;
    private Canvas canvas;

    [Header("References")]
    public Transform VisualShadow;
    private float shadowOffset = 20;
    private Vector2 shadowDistance;
    private Canvas shadowCanvas;
    [SerializeField] private Transform shakeParent;
    [SerializeField] private Transform tiltParent;
    [SerializeField] private Image cardImage;

    [Header("Follow Parameters")]
    [SerializeField] private float followSpeed = 30;

    [Header("Rotation Parameters")]
    [SerializeField] private float rotationAmount = 20;
    [SerializeField] private float rotationSpeed = 20;
    [SerializeField] private float autoTiltAmount = 30;
    [SerializeField] private float manualTiltAmount = 20;
    [SerializeField] private float tiltSpeed = 20;

    [Header("Scale Parameters")]
    [SerializeField] private bool scaleAnimations = true;
    [SerializeField] private float scaleOnHover = 1.15f;
    [SerializeField] private float scaleOnSelect = 1.25f;
    [SerializeField] private float scaleTransition = .15f;
    [SerializeField] private Ease scaleEase = Ease.OutBack;

    [Header("Select Parameters")]
    [SerializeField] private float selectPunchAmount = 20;

    [Header("Hober Parameters")]
    [SerializeField] private float hoverPunchAngle = 5;
    [SerializeField] private float hoverTransition = .15f;

    [Header("Swap Parameters")]
    [SerializeField] private bool swapAnimations = true;
    [SerializeField] private float swapRotationAngle = 30;
    [SerializeField] private float swapTransition = .15f;
    [SerializeField] private int swapVibrato = 5;

    [Header("Curve")]
    [SerializeField] private CurveParameters curve;

    private float curveYOffset;
    private float curveRotationOffset;
    private Coroutine pressCoroutine;

    private void Start()
    {
        shadowDistance = VisualShadow.localPosition;
    }

    public void Initialize(BalatroCard target, int index = 0)
    {
        //Declarations
        ParentCard = target;
        cardTransform = target.transform;
        canvas = GetComponent<Canvas>();
        shadowCanvas = VisualShadow.GetComponent<Canvas>();

        //Event Listening
        ParentCard.PointerEnterEvent.AddListener(PointerEnter);
        ParentCard.PointerExitEvent.AddListener(PointerExit);
        ParentCard.BeginDragEvent.AddListener(BeginDrag);
        ParentCard.EndDragEvent.AddListener(EndDrag);
        ParentCard.PointerDownEvent.AddListener(PointerDown);
        ParentCard.PointerUpEvent.AddListener(PointerUp);
        ParentCard.SelectEvent.AddListener(Select);

        //Initialization
        initialized = true;
    }

    public void UpdateIndex(int length)
    {
        transform.SetSiblingIndex(ParentCard.transform.parent.GetSiblingIndex());
    }

    void Update()
    {
        if (!initialized || ParentCard == null) return;

        HandPositioning();
        SmoothFollow();
        FollowRotation();
        CardTilt();

    }

    private void HandPositioning()
    {
        curveYOffset = (curve.Positioning.Evaluate(ParentCard.NormalizedPosition()) * curve.PositioningInfluence) * ParentCard.SiblingAmount();
        curveYOffset = ParentCard.SiblingAmount() < 5 ? 0 : curveYOffset;
        curveRotationOffset = curve.Rotation.Evaluate(ParentCard.NormalizedPosition());
    }

    private void SmoothFollow()
    {
        Vector3 verticalOffset = (Vector3.up * (ParentCard.IsDragging ? 0 : curveYOffset));
        transform.position = Vector3.Lerp(transform.position, cardTransform.position + verticalOffset, followSpeed * Time.deltaTime);
    }

    private void FollowRotation()
    {
        RectTransform currentRect = GetComponent<RectTransform>();
        RectTransform targetRect = cardTransform.GetComponent<RectTransform>();
        Vector2 targetScreenPos = RectTransformUtility.WorldToScreenPoint(null, targetRect.position);
        // Debug.Log("current visual screen Pos: " + currentRect.position);
        // Debug.Log("target card screen Pos: " + targetScreenPos);
        Vector3 movement = currentRect.position - (Vector3)targetScreenPos;
        // Debug.Log("movement: " + movement);
        movementDelta = Vector3.Lerp(movementDelta, movement,  followSpeed * Time.deltaTime);
        Vector3 movementRotation = (ParentCard.IsDragging ? movementDelta : movement) * rotationAmount;
        rotationDelta = Vector3.Lerp(rotationDelta, movementRotation, rotationSpeed * Time.deltaTime);
        // Debug.Log("movement: " + movement + " movementDelta: " + movementDelta + " rotationDelta: " + rotationDelta);
        transform.eulerAngles = new Vector3(transform.eulerAngles.x, transform.eulerAngles.y, Mathf.Clamp(rotationDelta.x, -60, 60));
        

    }

    private void CardTilt()
    {
        savedIndex = ParentCard.IsDragging ? savedIndex : ParentCard.ParentIndex();
        float sine = Mathf.Sin(Time.time + savedIndex) * (ParentCard.IsHovering ? .2f : 1);
        float cosine = Mathf.Cos(Time.time + savedIndex) * (ParentCard.IsHovering ? .2f : 1);
        Vector3 offset = transform.position - Input.mousePosition;
        float tiltX = ParentCard.IsHovering ? ((offset.y * -1) * manualTiltAmount) : 0;
        float tiltY = ParentCard.IsHovering ? ((offset.x) * manualTiltAmount) : 0;
        float tiltZ = ParentCard.IsDragging ? tiltParent.eulerAngles.z : (curveRotationOffset * (curve.RotationInfluence * ParentCard.SiblingAmount()));

        float lerpX = Mathf.LerpAngle(tiltParent.eulerAngles.x, tiltX + (sine * autoTiltAmount), tiltSpeed * Time.deltaTime);
        float lerpY = Mathf.LerpAngle(tiltParent.eulerAngles.y, tiltY + (cosine * autoTiltAmount), tiltSpeed * Time.deltaTime);
        float lerpZ = Mathf.LerpAngle(tiltParent.eulerAngles.z, tiltZ, tiltSpeed / 2 * Time.deltaTime);

        tiltParent.eulerAngles = new Vector3(lerpX, lerpY, lerpZ);
    }

    private void Select(BalatroCard card, bool state)
    {
        DOTween.Kill(2, true);
        float dir = state ? 1 : 0;
        shakeParent.DOPunchPosition(shakeParent.up * selectPunchAmount * dir, scaleTransition, 10, 1);
        shakeParent.DOPunchRotation(Vector3.forward * (hoverPunchAngle/2), hoverTransition, 20, 1).SetId(2);

        if(scaleAnimations)
            transform.DOScale(scaleOnHover, scaleTransition).SetEase(scaleEase);

    }

    public void Swap(float dir = 1)
    {
        if (!swapAnimations)
            return;

        DOTween.Kill(2, true);
        shakeParent.DOPunchRotation((Vector3.forward * swapRotationAngle) * dir, swapTransition, swapVibrato, 1).SetId(3);
    }

    private void BeginDrag(BalatroCard card)
    {
        if(scaleAnimations)
            transform.DOScale(scaleOnSelect, scaleTransition).SetEase(scaleEase);

        canvas.overrideSorting = true;
    }

    private void EndDrag(BalatroCard card)
    {
        canvas.overrideSorting = false;
        transform.DOScale(1, scaleTransition).SetEase(scaleEase);
    }

    private void PointerEnter(BalatroCard card)
    {
        if(scaleAnimations)
            transform.DOScale(scaleOnHover, scaleTransition).SetEase(scaleEase);

        DOTween.Kill(2, true);
        shakeParent.DOPunchRotation(Vector3.forward * hoverPunchAngle, hoverTransition, 20, 1).SetId(2);
    }

    private void PointerExit(BalatroCard card)
    {
        if (!ParentCard.WasDragged)
            transform.DOScale(1, scaleTransition).SetEase(scaleEase);
    }

    private void PointerUp(BalatroCard card, bool longPress)
    {
        if(scaleAnimations)
            transform.DOScale(longPress ? scaleOnHover : scaleOnSelect, scaleTransition).SetEase(scaleEase);
        canvas.overrideSorting = false;

        VisualShadow.localPosition = shadowDistance;
        shadowCanvas.overrideSorting = true;
    }

    private void PointerDown(BalatroCard card)
    {
        if(scaleAnimations)
            transform.DOScale(scaleOnSelect, scaleTransition).SetEase(scaleEase);
            
        VisualShadow.localPosition += (-Vector3.up * shadowOffset);
        shadowCanvas.overrideSorting = false;
    }

}
