using UnityEngine;
using TMPro;

public class PlayerInteractor : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float interactRange = 2.5f;
    [SerializeField] private LayerMask interactableMask;
    [SerializeField] private KeyCode interactKey = KeyCode.E;

    [Header("References")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private TextMeshProUGUI promptText;   // UI label, e.g. "Press E to pick up"
    [SerializeField] private Transform itemHoldPoint;      // Empty child of camera to hold items

    // The item currently being held (null if hands are empty)
    public PickupItem HeldItem { get; private set; }

    private IInteractable _currentTarget;

    private void Update()
    {
        DetectInteractable();

        if (_currentTarget != null && Input.GetKeyDown(interactKey))
            _currentTarget.OnInteract(this);
    }

    private void DetectInteractable()
    {
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, interactRange, interactableMask))
        {
            IInteractable interactable = hit.collider.GetComponent<IInteractable>();

            if (interactable != null)
            {
                _currentTarget = interactable;
                ShowPrompt(_currentTarget.GetPrompt());
                return;
            }
        }

        // Nothing found - clear
        _currentTarget = null;
        HidePrompt();
    }

    // Called by PickupItem when it's picked up
    public void HoldItem(PickupItem item)
    {
        // Drop whatever we're already holding first
        if (HeldItem != null)
            HeldItem.Drop();

        HeldItem = item;
        item.AttachToHand(itemHoldPoint);
    }

    // Called by PickupItem or other systems to release the held item
    public void DropHeldItem()
    {
        if (HeldItem == null) return;
        HeldItem.Drop();
        HeldItem = null;
    }

    private void ShowPrompt(string text)
    {
        if (promptText == null) return;
        promptText.text = text;
        promptText.gameObject.SetActive(true);
    }

    private void HidePrompt()
    {
        if (promptText == null) return;
        promptText.gameObject.SetActive(false);
    }
}