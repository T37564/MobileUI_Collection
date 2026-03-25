using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// リザルト画面の制御クラス
/// UIの取得・表示切替・ボタンイベントの管理を行う
/// </summary>
public class ResultController : MonoBehaviour
{
    private const float RETRY_WAIT_TIME = 0.5f;
    // UI
    // 連敗数表示ラベル
    private Label scoreText = null;

    // ボタン
    // リトライボタン
    private Button retryButton = null;
    // タイトルに戻るボタン
    private Button titleButton = null;

    // イベント
    // リトライボタン押したとき呼ばれる
    public Action OnRetry = null;
    // タイトルに戻るを押したとき呼ばれる
    public Action OnBackToTitle = null;

    // リザルト画面（全体）
    private VisualElement resultScreen = null;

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

        resultScreen = uiDocument.rootVisualElement;

        // それぞれのUIを名前で取得
        scoreText = resultScreen.Q<Label>("LoseCount");
        retryButton = resultScreen.Q<Button>("RetryButton");
        titleButton = resultScreen.Q<Button>("ReturnTitleButton");

        // nullチェック
        if (scoreText == null)
        {
            Debug.LogError("scoreTextが見つからない");
            return;
        }
        if (retryButton == null)
        {
            Debug.LogError("retryButtonが見つからない");
            return;
        }
        if (titleButton == null)
        {
            Debug.LogError("titleButtonが見つからない");
            return;
        }

        // イベント登録
        retryButton.clicked += OnClickRetry;
        titleButton.clicked += OnClickTitle;

        // リザルト画面非表示
        Hide();
    }

    /// <summary>
    /// もう一度ゲームが遊べるようにする処理
    /// </summary>
    private void OnClickRetry()
    {
        // ボタンを連打できないように一時的に無効化
        retryButton.SetEnabled(false);
        titleButton.SetEnabled(false);

        // SE再生
        GameAudioManager.Instance.PlayRetrySE();

        // リトライ処理を外部に通知
        StartCoroutine(DelayRetry());
    }

    /// <summary>
    /// タイトルに戻る処理
    /// </summary>
    private void OnClickTitle()
    {
        // ボタンの入力を無効化
        retryButton.SetEnabled(false);
        titleButton.SetEnabled(false);

        // タイトル遷移処理を外部に通知
        OnBackToTitle?.Invoke();
    }

    /// <summary>
    /// リトライ時にSEの再生が被らないよう、一定時間待ってから処理を実行する
    /// </summary>
    private IEnumerator DelayRetry()
    {
        yield return new WaitForSeconds(RETRY_WAIT_TIME);

        // 外部に通知
        OnRetry?.Invoke();
    }


    /// <summary>
    /// ボタンの入力を有効化
    /// </summary>
    public void ResetButton()
    {
        // ボタンを押せるようにする
        retryButton.SetEnabled(true);
        titleButton.SetEnabled(true);
    }




    /// <summary>
    /// リザルト画面表示＆連敗数を更新
    /// </summary>
    public void Show(int loseCount)
    {
        // スコアを更新
        scoreText.text = loseCount.ToString();

        // 画面表示
        resultScreen.style.display = DisplayStyle.Flex;
    }

    /// <summary>
    /// リザルト画面非表示
    /// </summary>
    public void Hide()
    {
        // 画面非表示
        resultScreen.style.display = DisplayStyle.None;
    }
}