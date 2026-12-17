using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameMenu : MonoBehaviour
{
    [SerializeField] private CanvasGroup menuGroup;
    [SerializeField] private CanvasGroup gameHudGroup;
    [SerializeField] private TMP_Text recordText;
    [SerializeField] private FigureControls player;
    [SerializeField] private MerchantCart cart;
    [SerializeField, Min(0.05f)] private float transitionDuration = 0.35f;

    private static bool startAfterRestart;

    private ChestInteractor interactor;
    private bool starting;

    private void Awake()
    {
        if (menuGroup == null || gameHudGroup == null || recordText == null ||
            player == null || cart == null || !player.TryGetComponent(out interactor))
        {
            Debug.LogError("Заполни поля Game Menu и проверь Chest Interactor на игроке.", this);
            enabled = false;
            return;
        }

        player.enabled = false;
        interactor.enabled = false;

        menuGroup.alpha = 1f;
        menuGroup.interactable = true;
        menuGroup.blocksRaycasts = true;

        gameHudGroup.alpha = 0f;
        gameHudGroup.interactable = false;
        gameHudGroup.blocksRaycasts = false;
    }

    private void Start()
    {
        float bestTime = MerchantCart.BestTime;
        recordText.text = bestTime < 0f
            ? "Рекорда пока нет"
            : $"Лучшее время: {bestTime:F1} с";

        if (startAfterRestart)
        {
            startAfterRestart = false;
            StartGame();
        }
    }

    public void StartGame()
    {
        if (!enabled || starting)
        {
            return;
        }

        starting = true;
        menuGroup.interactable = false;

        Sequence transition = DOTween.Sequence();
        transition.SetLink(gameObject);
        transition.Append(menuGroup.DOFade(0f, transitionDuration));
        transition.Join(gameHudGroup.DOFade(1f, transitionDuration));
        transition.OnComplete(BeginGameplay);
    }

    private void BeginGameplay()
    {
        menuGroup.gameObject.SetActive(false);
        gameHudGroup.interactable = true;
        gameHudGroup.blocksRaycasts = true;

        player.enabled = true;
        interactor.enabled = true;
        cart.BeginRound();
    }

    public void Quit()
    {
        if (starting)
        {
            return;
        }

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public static void RestartRound()
    {
        int sceneIndex = SceneManager.GetActiveScene().buildIndex;

        if (sceneIndex < 0)
        {
            Debug.LogError("Добавь CabbageCart в Scene List.");
            return;
        }

        startAfterRestart = true;
        SceneManager.LoadScene(sceneIndex);
    }
}
