using System;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// タイトル画面の制御クラス
/// スタートボタンの入力を検知してゲーム開始を通知する
/// </summary>
public class TitleController : MonoBehaviour
{
    // スタートボタン
    private Button startButton = null;

    // 外部に通知するイベント
    public Action OnStartGame = null;

    private VisualElement root = null;

    private void Start()
    {
        // UIDocument取得
        root = GetComponent<UIDocument>().rootVisualElement;

        // ボタン取得（UXMLの name="StartButton" と一致させる）
        startButton = root.Q<Button>("StartButton");

        // nullチェック
        if (startButton == null)
        {
            Debug.LogError("StartButtonが見つからない");
            return;
        }

        // クリックイベント登録
        startButton.clicked += OnClickStart;

        Show();
    }

    /// <summary>
    /// スタートボタン押下時
    /// </summary>
    private void OnClickStart()
    {
        // 効果音
        GameAudioManager.Instance.PlayPlayerSelectSE();

        Hide();

        // 外部へ通知（GameControllerなどが受け取る）
        OnStartGame?.Invoke();
    }

    public void Show()
    {
        root.style.display = DisplayStyle.Flex;
    }

    public void Hide()
    {
        root.style.display = DisplayStyle.None;
    }

}