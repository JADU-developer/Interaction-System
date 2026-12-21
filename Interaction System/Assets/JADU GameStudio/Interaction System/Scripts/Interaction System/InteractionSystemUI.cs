using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class InteractionSystemUI : MonoBehaviour
{
    [SerializeField] private InteractionSystem interactionSystem;
    [SerializeField] private GameObject InteractionContainer;
    [SerializeField] private TextMeshProUGUI InteractionText;
    [SerializeField] private float typingSpeed = 0.01f;

    void Awake()
    {
        Hide();
    }

    void OnEnable()
    {
        interactionSystem.OnCurrentInteractableChange += InteractionSystem_OnCurrentInteractableChange;
    }

    private void InteractionSystem_OnCurrentInteractableChange(IInteractable interactable)
    {
        if (interactable == null) Hide();
        else Show(interactable);
    }

    private void Show(IInteractable interactable)
    {
        InteractionContainer.SetActive(true);
        InteractionText.text = interactable.GetInteractionText();
        InteractionText.maxVisibleCharacters = 0;
        StartCoroutine(TypingEffect());
    }

    IEnumerator TypingEffect()
    {
        foreach (char c in InteractionText.text)
        {
            yield return new WaitForSeconds(typingSpeed);
            InteractionText.maxVisibleCharacters++;
        }
    }

    private void Hide()
    {
        InteractionContainer.SetActive(false);
        StopCoroutine(TypingEffect());
        InteractionText.text = default;
    }
}
