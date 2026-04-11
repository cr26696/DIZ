using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using DG.Tweening;
using System.Linq;
using UnityEngine.InputSystem;

public class BalatroHorizontalCardHolder : MonoBehaviour
{

    [SerializeField] private BalatroCard selectedCard;
    [SerializeReference] private BalatroCard hoveredCard;

    [SerializeField] private GameObject slotPrefab;
    private RectTransform rect;

    [Header("Spawn Settings")]
    [SerializeField] private int cardsToSpawn = 8;
    public List<BalatroCard> Cards;

    bool isCrossing = false;
    [SerializeField] private bool tweenCardReturn = true;

    // private PlayerInput playerInput;
    // private InputAction deleteAction;
    // private InputAction leftClickAction;

    void Start()
    {
        // for (int i = 0; i < cardsToSpawn; i++)
        // {
        //     Instantiate(slotPrefab, transform);
        // }

        rect = GetComponent<RectTransform>();
        Cards = GetComponentsInChildren<BalatroCard>().ToList();

        int cardCount = 0;

        foreach (BalatroCard card in Cards)
        {
            card.PointerEnterEvent.AddListener(CardPointerEnter);
            card.PointerExitEvent.AddListener(CardPointerExit);
            card.BeginDragEvent.AddListener(BeginDrag);
            card.EndDragEvent.AddListener(EndDrag);
            card.name = "Card" + cardCount.ToString();
            cardCount++;
        }

        StartCoroutine(Frame());

        IEnumerator Frame()
        {
            yield return new WaitForSecondsRealtime(.1f);
            for (int i = 0; i < Cards.Count; i++)
            {
                if (Cards[i].CardVisual != null)
                    Cards[i].CardVisual.UpdateIndex(transform.childCount);
            }
        }
    }

    // private void SetupInput()
    // {
    //     playerInput = GetComponent<PlayerInput>();
    //     if (playerInput == null)
    //     {
    //         playerInput = gameObject.AddComponent<PlayerInput>();
    //     }
        
    //     deleteAction = playerInput.actions["Delete"];
    //     if (deleteAction == null)
    //     {
    //         Debug.LogWarning("Delete action not found in Input Actions. Please create an Input Action Asset with a 'Delete' action.");
    //         return;
    //     }
    //     else
    //     {
    //         deleteAction.performed += ctx => OnDeletePerformed();
    //     }

    //     leftClickAction = playerInput.actions["LeftClick"];
    //     if (leftClickAction == null)
    //     {
    //         Debug.LogWarning("LeftClick action not found in Input Actions. Please create an Input Action Asset with a 'LeftClick' action.");
    //     }
    //     else
    //     {
    //         leftClickAction.performed += ctx => OnLeftClickPerformed();
    //     }
    // }

    // private void OnDeletePerformed()
    // {
    //     if (hoveredCard != null)
    //     {
    //         Destroy(hoveredCard.transform.parent.gameObject);
    //         cards.Remove(hoveredCard);
    //     }
    // }

    // private void OnLeftClickPerformed()
    // {
    //     foreach (Card card in cards)
    //     {
    //         card.Deselect();
    //     }
    // }

    private void BeginDrag(BalatroCard card)
    {
        selectedCard = card;
    }


    void EndDrag(BalatroCard card)
    {
        if (selectedCard == null)
            return;

        selectedCard.transform.DOLocalMove(selectedCard.Selected ? new Vector3(0,selectedCard.SelectionOffset,0) : Vector3.zero, tweenCardReturn ? .15f : 0).SetEase(Ease.OutBack);

        rect.sizeDelta += Vector2.right;
        rect.sizeDelta -= Vector2.right;

        selectedCard = null;

    }

    void CardPointerEnter(BalatroCard card)
    {
        hoveredCard = card;
    }

    void CardPointerExit(BalatroCard card)
    {
        hoveredCard = null;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Delete))
        {
            if (hoveredCard != null)
            {
                Destroy(hoveredCard.transform.parent.gameObject);
                Cards.Remove(hoveredCard);

            }
        }

        if (Input.GetMouseButtonDown(1))
        {
            foreach (BalatroCard card in Cards)
            {
                card.Deselect();
            }
        }

        if (selectedCard == null)
            return;

        if (isCrossing)
            return;

        for (int i = 0; i < Cards.Count; i++)
        {

            if (selectedCard.transform.position.x > Cards[i].transform.position.x)
            {
                if (selectedCard.ParentIndex() < Cards[i].ParentIndex())
                {
                    Swap(i);
                    break;
                }
            }

            if (selectedCard.transform.position.x < Cards[i].transform.position.x)
            {
                if (selectedCard.ParentIndex() > Cards[i].ParentIndex())
                {
                    Swap(i);
                    break;
                }
            }
        }
    }

    void Swap(int index)
    {
        isCrossing = true;

        Transform focusedParent = selectedCard.transform.parent;
        Transform crossedParent = Cards[index].transform.parent;

        Cards[index].transform.SetParent(focusedParent);
        Cards[index].transform.localPosition = Cards[index].Selected ? new Vector3(0, Cards[index].SelectionOffset, 0) : Vector3.zero;
        selectedCard.transform.SetParent(crossedParent);

        isCrossing = false;

        if (Cards[index].CardVisual == null)
            return;

        bool swapIsRight = Cards[index].ParentIndex() > selectedCard.ParentIndex();
        Cards[index].CardVisual.Swap(swapIsRight ? -1 : 1);

        //Updated Visual Indexes
        foreach (BalatroCard card in Cards)
        {
            card.CardVisual.UpdateIndex(transform.childCount);
        }
    }

}
