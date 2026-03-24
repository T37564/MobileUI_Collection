using System;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// リザルト画面の制御クラス
/// </summary>
public class ResultController : MonoBehaviour
{
    // UI
    private Label scoreText = null;

    private Button retryButton = null;
    private Button titleButton = null;

    // 外部通知
    public Action OnRetry = null;
    public Action OnBackToTitle = null;

    private VisualElement root = null;

    private void Start()
    {
        var uiDocument = GetComponent<UIDocument>();
        root = uiDocument.rootVisualElement;

        // UI取得
        scoreText = root.Q<Label>("LoseCount");

        retryButton = root.Q<Button>("RetryButton");
        titleButton = root.Q<Button>("ReturnTitleButton");

        // ボタン登録
        retryButton.clicked += () =>
        {
            OnClickRetry();
        };

        titleButton.clicked += () =>
        {
            OnClickTitle();
        };

        Hide();
    }

    private void OnClickRetry()
    {
        retryButton.SetEnabled(false);
        titleButton.SetEnabled(false);

        GameAudioManager.Instance.PlayPlayerSelectSE();
        OnRetry?.Invoke();
    }

    private void OnClickTitle()
    {
        retryButton.SetEnabled(false);
        titleButton.SetEnabled(false);

        GameAudioManager.Instance.PlayPlayerSelectSE();
        OnBackToTitle?.Invoke();
    }

    public void ResetButton()
    {
        retryButton.SetEnabled(true);
        titleButton.SetEnabled(true);
    }

    /// <summary>
    /// リザルト表示
    /// </summary>
    public void Show(int loseCount)
    {
        scoreText.text = loseCount.ToString();

        root.style.display = DisplayStyle.Flex;
    }

    /// <summary>
    /// リザルト非表示
    /// </summary>
    public void Hide()
    {
        root.style.display = DisplayStyle.None;
    }
}