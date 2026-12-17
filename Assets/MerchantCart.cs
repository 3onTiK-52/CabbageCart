using UnityEngine;

public class MerchantCart : MonoBehaviour
{
    [SerializeField] private FigureControls player;
    [SerializeField, Min(1)] private int maxDurability = 100;
    [SerializeField, Min(1)] private int damagePerTick = 1;
    [SerializeField, Min(0.1f)] private float tickInterval = 1f;
    [SerializeField, Min(1)] private int cabbageGoal = 2;

    public int Durability { get; private set; }
    public int MaxDurability => maxDurability;
    public int DeliveredCabbage { get; private set; }
    public int CabbageGoal => cabbageGoal;
    public bool IsFinished { get; private set; }
    public bool HasWon { get; private set; }

    private void Awake()
    {
        Durability = maxDurability;
    }

    private const string BestTimeKey = "CabbageCart.BestTime.RandomArena";

    private bool roundStarted;
    private float roundStartTime;

    public float CompletionTime { get; private set; }
    public static float BestTime => PlayerPrefs.GetFloat(BestTimeKey, -1f);

    public void BeginRound()
    {
        if (roundStarted || IsFinished)
        {
            return;
        }

        roundStarted = true;
        roundStartTime = Time.time;

        InvokeRepeating(nameof(LoseDurability), tickInterval, tickInterval);
    }

    public void Deliver(PlayerInventory inventory)
    {
        if (!roundStarted || IsFinished || inventory == null || inventory.Count == 0)
        {
            return;
        }

        inventory.Unload(out int cabbage, out int repair);
        DeliveredCabbage += cabbage;
        Durability += Mathf.Min(repair, maxDurability - Durability);

        Debug.Log(
            $"Капуста: {DeliveredCabbage}/{cabbageGoal}. " +
            $"Прочность: {Durability}/{maxDurability}.",
            this);

        if (DeliveredCabbage >= cabbageGoal)
        {
            FinishGame(true);
        }
    }

    private void LoseDurability()
    {
        Durability = Mathf.Max(0, Durability - damagePerTick);

        if (Durability == 0)
        {
            FinishGame(false);
        }
    }

    private void FinishGame(bool won)
    {
        IsFinished = true;
        HasWon = won;
        CancelInvoke(nameof(LoseDurability));

        if (won)
        {
            CompletionTime = Time.time - roundStartTime;
            float previousBest = BestTime;

            if (previousBest < 0f || CompletionTime < previousBest)
            {
                PlayerPrefs.SetFloat(BestTimeKey, CompletionTime);
                PlayerPrefs.Save();
            }
        }

        if (player != null)
        {
            player.enabled = false;

            if (player.TryGetComponent<ChestInteractor>(out var interactor))
            {
                interactor.enabled = false;
            }
        }

        Debug.Log(won ? "Победа! Капуста доставлена." : "Поражение. Тележка разрушена.", this);
    }
}
