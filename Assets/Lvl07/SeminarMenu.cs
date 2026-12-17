using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed class SeminarMenu : MonoBehaviour
{
    [SerializeField] private CanvasGroup overlay;
    [SerializeField] private CanvasGroup mainMenu;
    [SerializeField] private CanvasGroup settingsMenu;
    [SerializeField] private CanvasGroup quitDialog;
    [SerializeField] private Button startButton;
    [SerializeField] private Button backButton;
    [SerializeField] private Button cancelButton;
    [SerializeField] private Behaviour[] gameplayControls;
    [SerializeField, Min(0.05f)] private float fadeDuration = 0.25f;

    private Sequence transition;

    private void Awake()
    {
        SetGameplay(false);
        SetPanel(mainMenu, true);
        SetPanel(settingsMenu, false);
        SetPanel(quitDialog, false);
        overlay.alpha = 0f;
    }

    private void Start()
    {
        Animate(DOTween.Sequence().Append(Fade(overlay, 1f)), () => Focus(mainMenu, startButton));
    }

    public void StartGame()
    {
        if (!CanInteract(mainMenu))
        {
            return;
        }

        SetInteractable(mainMenu, false);
        Animate(DOTween.Sequence().Append(Fade(overlay, 0f)), () =>
        {
            overlay.gameObject.SetActive(false);
            SetGameplay(true);
        });
    }

    public void OpenSettings()
    {
        SwitchPanel(mainMenu, settingsMenu, backButton);
    }

    public void CloseSettings()
    {
        SwitchPanel(settingsMenu, mainMenu, startButton);
    }

    public void ShowQuitDialog()
    {
        if (!CanInteract(mainMenu))
        {
            return;
        }

        SetInteractable(mainMenu, false);
        SetPanel(quitDialog, true);
        quitDialog.alpha = 0f;
        Animate(DOTween.Sequence().Append(Fade(quitDialog, 1f)), () => Focus(quitDialog, cancelButton));
    }

    public void CancelQuit()
    {
        if (!CanInteract(quitDialog))
        {
            return;
        }

        SetInteractable(quitDialog, false);
        Animate(DOTween.Sequence().Append(Fade(quitDialog, 0f)), () =>
        {
            quitDialog.gameObject.SetActive(false);
            Focus(mainMenu, startButton);
        });
    }

    public void ConfirmQuit()
    {
        if (!CanInteract(quitDialog))
        {
            return;
        }

        SetInteractable(quitDialog, false);
        Animate(DOTween.Sequence().Append(Fade(overlay, 0f)), QuitGame);
    }

    private void SwitchPanel(CanvasGroup outgoing, CanvasGroup incoming, Button firstButton)
    {
        if (!CanInteract(outgoing))
        {
            return;
        }

        SetInteractable(outgoing, false);
        SetPanel(incoming, true);
        incoming.alpha = 0f;

        Sequence swap = DOTween.Sequence()
            .Append(Fade(outgoing, 0f))
            .Join(Fade(incoming, 1f));

        Animate(swap, () =>
        {
            outgoing.gameObject.SetActive(false);
            Focus(incoming, firstButton);
        });
    }

    private bool CanInteract(CanvasGroup panel)
    {
        return transition == null && overlay.gameObject.activeInHierarchy &&
            panel.gameObject.activeInHierarchy && panel.interactable;
    }

    private void Animate(Sequence sequence, Action complete)
    {
        transition = sequence.SetUpdate(true).OnComplete(() =>
        {
            transition = null;
            complete();
        });
    }

    private Tween Fade(CanvasGroup group, float target)
    {
        return DOTween.To(() => group.alpha, value => group.alpha = value, target, fadeDuration)
            .SetEase(Ease.InOutSine);
    }

    private static void SetPanel(CanvasGroup group, bool visible)
    {
        group.alpha = visible ? 1f : 0f;
        group.gameObject.SetActive(visible);
        SetInteractable(group, false);
    }

    private static void SetInteractable(CanvasGroup group, bool enabled)
    {
        group.interactable = enabled;
        group.blocksRaycasts = enabled;
    }

    private static void Focus(CanvasGroup group, Button button)
    {
        SetInteractable(group, true);
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(button.gameObject);
        }
    }

    private void SetGameplay(bool enabled)
    {
        foreach (Behaviour control in gameplayControls)
        {
            control.enabled = enabled;
        }
    }

    private static void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private void OnDestroy()
    {
        transition?.Kill();
    }
}
