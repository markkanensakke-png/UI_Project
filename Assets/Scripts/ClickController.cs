using UnityEngine;

using UnityEngine.InputSystem;


public class ClickController : MonoBehaviour

{

[Header("UI Setup")]

[SerializeField] private InputActionAsset inputActions;

[SerializeField] private GameObject collectedIconPrefab;

[SerializeField] private Transform collectedItemsContainer;

[Header("Game Logic")]

private int itemsCollected = 0;

private const int totalItems = 4;

private InputAction cancelAction;


// 1. INPUT SYSTEM LIFECYCLE

// Enabloidaan ja Disabloidaan Input Actionit

private void OnEnable()

{

// Etsitään "Cancel" action ja liitetään siihen

// tapahtumankuuntelija. Painaako käyttäjä Esc- tai Back-näppäintä?

var uiActionMap = inputActions.FindActionMap("UI");

cancelAction = uiActionMap.FindAction("Cancel");


// Subscribe to the cancel action's performed event

// ctx = Context contains information about the input event,

// such as which button was pressed

cancelAction.performed += ctx => OnCancelPressed();

cancelAction.Enable();

}


// 2. BUTTON LOGIC

public void CollectItem(GameObject clickedButton)

{

// A. Update logic

itemsCollected++;
Debug.Log($"Item collected! Total: {itemsCollected}/{totalItems}");

// B.
Instantiate(collectedIconPrefab, collectedItemsContainer);

// C. Hide the referenced button after clicked

clickedButton.SetActive(false);

}


// 3. INPUT SYSTEM EVENT

private void OnCancelPressed()

{

Debug.Log("App has been shut down");

}

}