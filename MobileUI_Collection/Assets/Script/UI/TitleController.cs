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

    // タイトル画面全体
    private VisualElement titleScreen = null;

    /// <summary>
    /// UI要素の取得とボタンイベントの登録を行う
    /// </summary>
    private void Start()
    {
        // UIDocumentからVisualElementを取得
        UIDocument uiDocument = GetComponent<UIDocument>();
        // nullチェック
        if (uiDocument == null)
        {
            Debug.LogError("UIDocumentが見つかりません");
            return;
        }

        titleScreen = uiDocument.rootVisualElement;


        // 名前でボタンを取得
        startButton = titleScreen.Q<Button>("StartButton");

        // nullチェック
        if (startButton == null)
        {
            Debug.LogError("StartButtonが見つからない");
            return;
        }

        // クリックイベント登録
        startButton.clicked += OnClickStart;

        // タイトル画面表示
        Show();
    }

    /// <summary>
    /// スタートボタン押下時
    /// </summary>
    private void OnClickStart()
    {
        // タイトル画面非表示
        Hide();

        // ゲームスタート処理を外部に通知
        OnStartGame?.Invoke();
    }

    /// <summary>
    /// タイトル画面表示
    /// </summary>
    public void Show()
    {
        // SEを流す
        GameAudioManager.Instance.PlayTitleSE();

        // 画面表示
        titleScreen.style.display = DisplayStyle.Flex;
    }

    /// <summary>
    /// タイトル画面非表示
    /// </summary>
    public void Hide()
    {
        // 画面非表示
        titleScreen.style.display = DisplayStyle.None;
    }
}