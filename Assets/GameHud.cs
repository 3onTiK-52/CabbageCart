using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameHud : MonoBehaviour
{
    [SerializeField] private MerchantCart cart;
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private TMP_Text resultText;

    private void Start()
    {
        resultPanel.SetActive(false);
    }

    private void LateUpdate()
    {
        statusText.text =
            $"Прочность: {cart.Durability}/{cart.MaxDurability}\n" +
            $"Капуста в сумке: {inventory.CountItems(LootType.Cabbage)}\n" +
            $"Ремкомплекты: {inventory.CountItems(LootType.RepairMaterial)}\n" +
            $"Доставлено капусты: {cart.DeliveredCabbage}/{cart.CabbageGoal}";

        if (cart.IsFinished && !resultPanel.activeSelf)
        {
            resultText.text = cart.HasWon
                ? $"Победа!\nВремя: {cart.CompletionTime:F1} с\nРекорд: {MerchantCart.BestTime:F1} с"
                : "Тележка разрушена";

            resultPanel.SetActive(true);
        }
    }

    public void Restart()
    {
        GameMenu.RestartRound();
    }
}
