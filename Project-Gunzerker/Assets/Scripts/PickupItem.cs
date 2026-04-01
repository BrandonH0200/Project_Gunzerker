using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class PickupItem : MonoBehaviour, IInteractable
{
    [Header("Item Info")]
    [SerializeField] private string itemName = "Game Cartridge";

    [Header("Hold Settings")]
    [SerializeField] private Vector3 holdPositionOffset = Vector3.zero;
    [SerializeField] private Vector3 holdRotationOffset = Vector3.zero;

    private Rigidbody _rb;
    private bool _isHeld = false;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    // --- IInteractable ---

    public string GetPrompt()
    {
        return $"[E]  Pick up {itemName}";
    }

    public void OnInteract(PlayerInteractor interactor)
    {
        interactor.HoldItem(this);
    }

    // --- Pickup / Drop ---

    public void AttachToHand(Transform holdPoint)
    {
        _isHeld = true;

        // Disable physics while held
        _rb.isKinematic = true;
        _rb.linearVelocity = Vector3.zero;
        _rb.angularVelocity = Vector3.zero;

        // Parent to the hold point and snap into position
        transform.SetParent(holdPoint);
        transform.localPosition = holdPositionOffset;
        transform.localRotation = Quaternion.Euler(holdRotationOffset);

        // Optionally disable the collider so it doesn't clip into shelves while held
        // GetComponent<Collider>().enabled = false;
    }

    public void Drop()
    {
        if (!_isHeld) return;
        _isHeld = false;

        // Unparent and re-enable physics
        transform.SetParent(null);
        _rb.isKinematic = false;

        // GetComponent<Collider>().enabled = true;

        // Give it a tiny forward toss so it doesn't drop through the floor
        _rb.AddForce(transform.forward * 1.5f + Vector3.up * 0.5f, ForceMode.VelocityChange);
    }

    public bool IsHeld => _isHeld;
}