using UnityEngine;
using UnityEngine.InputSystem;

public class AnimatedChest : MonoBehaviour
{
    [SerializeField] private Animator lidAnimator;
    [SerializeField] private SphereCollider playerZone;
    [SerializeField, Range(0, 100)] private int breakChance = 30;
    [SerializeField] private ChestScore score;
    [SerializeField] private GameObject interactionHint;

    private static readonly int IsOpen = Animator.StringToHash("IsOpen");
    private static readonly int IsBroken = Animator.StringToHash("IsBroken");

    private bool playerNearby;
    private bool rewarded;

    private void OnTriggerEnter(Collider other)
    {
        if (other == playerZone)
        {
            playerNearby = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other == playerZone)
        {
            playerNearby = false;
        }
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (!playerNearby || keyboard == null || !keyboard.eKey.wasPressedThisFrame)
        {
            return;
        }

        if (lidAnimator == null)
        {
            Debug.LogError("Assign the LidHinge Animator in the Lid Animator field.", this);
            return;
        }

        if (lidAnimator.GetBool(IsBroken))
        {
            return;
        }

        if (Random.Range(0, 100) < breakChance)
        {
            lidAnimator.SetBool(IsBroken, true);
            ChangeScore(-1);
            return;
        }

        bool opening = !lidAnimator.GetBool(IsOpen);
        lidAnimator.SetBool(IsOpen, opening);

        if (opening && !rewarded)
        {
            rewarded = true;
            ChangeScore(1);
        }
    }

    private void LateUpdate()
    {
        if (interactionHint == null)
        {
            return;
        }

        bool showHint = playerNearby && lidAnimator != null && !lidAnimator.GetBool(IsBroken);

        if (interactionHint.activeSelf != showHint)
        {
            interactionHint.SetActive(showHint);
        }
    }

    private void ChangeScore(int sign)
    {
        if (score != null && TryGetComponent<Chest>(out var chest) && chest.Item != null)
        {
            LootItem item = chest.Item;
            score.ChangeScore(sign * item.Value);

            string message = sign > 0
                ? $"Найден предмет: {item.name} (+{item.Value})"
                : $"Сундук сломался (−{item.Value})";

            score.ShowMessage(message);
        }
    }
}
