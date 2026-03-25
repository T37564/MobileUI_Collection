using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// ゲーム全体を管理するクラス
/// UIToolkitで作ったUIを取得して操作する
/// </summary>
public class GameController : MonoBehaviour
{
    private const int HAND_COUNT = 3;

    private const float CLICK_BACKGROUND_COLOR_DURATION = 0.1f;
    private const float REMOVEPOP_EXECUTION_WAIT_TIME = 0.08f;

    private const float RESULT_WAIT = 0.1f;
    private const float NEXT_HAND_WAIT = 0.2f;

    private const float GAMEEND_WAIT = 0.3f;

    [Header("TitleControllerがついているオブジェクト")]
    [SerializeField] private TitleController titleController = null;
    [Header("ResultControllerがついているオブジェクト")]
    [SerializeField] private ResultController resultController = null;


    // ゲーム画面
    private VisualElement gameScreen = null;

    // 相手の手
    private VisualElement opponentPicture = null;

    // プレイヤーのボタン
    private Button rock = null;       // グー
    private Button scissors = null;   // チョキ
    private Button paper = null;      // パー

    // プレイヤーに選択されたボタン
    private Button currentSelected = null;

    // 連敗数を表示するテキスト
    private Label loseCount = null;

    // 相手の手の画像
    private Texture2D rockTexture = null;       // グー
    private Texture2D scissorsTexture = null;   // チョキ
    private Texture2D paperTexture = null;      // パー


    // 「Pop」多重呼び出し防止フラグ
    private bool isPopping = false;

    // プレイヤー操作の有効(true)/無効(false)を管理するフラグ
    private bool isGameActive = false;

    // 連敗数カウント
    private int numberOfConsecutiveLosses = 0;



    // 現在の敵の手
    private HandType enemy;

    /// <summary>
    /// じゃんけんの手の種類を表す列挙型
    /// </summary>
    private enum HandType
    {
        Rock,      // グー
        Scissors,  // チョキ
        Paper      // パー
    }


    /// <summary>
    /// UI取得、イベント登録など
    /// </summary>
    private void Start()
    {
        // このスクリプトが付いてるオブジェクトから取得する
        UIDocument uiDocument = GetComponent<UIDocument>();
        // nullチェック
        if (uiDocument == null)
        {
            Debug.LogError("UIDocumentが見つかりません");
            return;
        }

        // UIDocumentの中にあるUIのルートを取得
        gameScreen = uiDocument.rootVisualElement;


        // UI要素を名前で取得
        // 相手の手
        opponentPicture = gameScreen.Q<VisualElement>("HandPicture");

        // プレイヤーのボタン取得
        rock = gameScreen.Q<Button>("Rock");
        scissors = gameScreen.Q<Button>("Scissors");
        paper = gameScreen.Q<Button>("Paper");

        // 連敗数UI取得
        loseCount = gameScreen.Q<Label>("LoseCount");

        // Resourcesフォルダ基準でパス指定
        rockTexture = Resources.Load<Texture2D>("UI/EnemyHand/janken_gu");         //グー
        scissorsTexture = Resources.Load<Texture2D>("UI/EnemyHand/janken_choki");  //チョキ
        paperTexture = Resources.Load<Texture2D>("UI/EnemyHand/janken_pa");        //パー

        // nullチェック
        if (opponentPicture == null)
        {
            Debug.LogError("opponentPictureが見つからない");
            return;
        }
        if (rock == null || scissors == null || paper == null)
        {
            Debug.LogError("プレイヤーのボタンのどれかが見つからない");
            return;
        }
        if (loseCount == null)
        {
            Debug.LogError("loseCountが見つからない");
            return;
        }
        if (rockTexture == null || scissorsTexture == null || paperTexture == null)
        {
            Debug.LogError("じゃんけんの画像のどれかが見つからない");
            return;
        }
        if (titleController == null || resultController == null)
        {
            Debug.LogError("Controllerが設定されていない");
            return;
        }

        // イベントの重複登録を防ぐため、一度解除してから再登録する
        // ゲームスタートイベント
        titleController.OnStartGame -= StartGame;
        titleController.OnStartGame += StartGame;

        // リトライイベント
        resultController.OnRetry -= StartGame;
        resultController.OnRetry += StartGame;

        // タイトル遷移イベント
        resultController.OnBackToTitle -= ShowTitle;
        resultController.OnBackToTitle += ShowTitle;

        // ボタンイベント登録
        rock.clicked += () => StartCoroutine(OnPlayerChoiceRoutine(HandType.Rock, rock));                // グー
        scissors.clicked += () => StartCoroutine(OnPlayerChoiceRoutine(HandType.Scissors, scissors));    // チョキ
        paper.clicked += () => StartCoroutine(OnPlayerChoiceRoutine(HandType.Paper, paper));             // パー

        // ゲーム画面非表示
        HideGame();

        // プレイヤー操作を有効化
        isGameActive = true;
    }




    /// <summary>
    /// ゲーム開始時の初期化と画面遷移を行う
    /// </summary>
    private void StartGame()
    {
        // プレイヤー操作を有効化
        isGameActive = true;

        // タイトル非表示
        titleController.Hide();
        // リザルト画面非表示
        resultController.Hide();
        // リトライ＆タイトルに戻るボタン有効化
        resultController.ResetButton();

        // 初期化
        InitializeGame();

        // ゲーム画面表示
        ShowGame();

        // 相手の手表示
        SetHandPicture();

        // 演出
        Pop();
    }

    /// <summary>
    /// ゲーム終了処理（入力停止・リザルト表示）
    /// </summary>
    private IEnumerator EndGame()
    {
        // プレイヤー操作無効化
        isGameActive = false;

        // 入力禁止
        rock.SetEnabled(false);
        scissors.SetEnabled(false);
        paper.SetEnabled(false);

        yield return new WaitForSeconds(GAMEEND_WAIT);

        // ゲーム画面非表示
        HideGame();

        // リザルト画面表示
        resultController.Show(numberOfConsecutiveLosses);
    }




    /// <summary>
    /// ゲーム開始時の状態初期化（連敗数・UI・入力状態など）
    /// </summary>
    private void InitializeGame()
    {
        // 連敗数リセット
        numberOfConsecutiveLosses = 0;

        // プレイヤー用のボタンを押せるようにする
        rock.SetEnabled(true);      // グー
        scissors.SetEnabled(true);  // チョキ
        paper.SetEnabled(true);     // パー

        // 連敗数UI更新
        UpdateLoseCountUI();

        // 相手の手表示
        SetHandPicture();

        // 演出
        Pop();
    }




    /// <summary>
    /// hand-popクラスを付与して拡大アニメーションを再生する
    /// </summary>
    private void Pop()
    {
        // アニメーション中かどうかの確認
        if (isPopping) return;

        // アニメーション中
        isPopping = true;

        // RemoveFromClassList＝クラス外す（元に戻る）
        opponentPicture.RemoveFromClassList("hand-pop");

        // AddToClassList＝クラスつける
        opponentPicture.AddToClassList("hand-pop");

        // SE流す
        GameAudioManager.Instance.PlayEnemyRevealSE();

        // 0.05秒後にRemovePopを処理する
        Invoke(nameof(RemovePop), REMOVEPOP_EXECUTION_WAIT_TIME);
    }

    /// <summary>
    /// ポップ状態を解除する
    /// </summary>
    private void RemovePop()
    {
        // RemoveFromClassList＝クラス外す（元に戻る）
        opponentPicture.RemoveFromClassList("hand-pop");

        // アニメーション中フラグを元に戻す
        isPopping = false;
    }





    /// <summary>
    /// 相手の手をランダムで決定し、対応する画像をUIに反映する
    /// </summary>
    private void SetHandPicture()
    {
        // 0〜HAND_COUNT未満のランダム値から相手の手を決定
        enemy = (HandType)UnityEngine.Random.Range(0, HAND_COUNT);

        Texture2D opponentTexture = null;

        // 敵の手に応じて表示する画像を選択
        switch (enemy)
        {
            case HandType.Rock:     // グー
                opponentTexture = rockTexture;
                break;
            case HandType.Scissors: // チョキ
                opponentTexture = scissorsTexture;

                break;
            case HandType.Paper:    // パー
                opponentTexture = paperTexture;
                break;
        }

        // 選択した画像を相手の手としてUIに反映
        opponentPicture.style.backgroundImage = new StyleBackground(opponentTexture);
    }




    /// <summary>
    /// プレイヤーの入力を受け取り、勝敗判定とUI更新を行う
    /// </summary>
    private IEnumerator OnPlayerChoiceRoutine(HandType player, Button selectedButton)
    {
        if (!isGameActive) yield break;

        // プレイヤー操作無効化
        isGameActive = false;

        // SE再生
        GameAudioManager.Instance.PlayPlayerSelectSE();

        // ボタン色変更
        UpdateButtonColor(selectedButton);


        yield return new WaitForSeconds(RESULT_WAIT);


        if (IsWin(player, enemy))// 勝ち
        {
            // SE再生（このゲームは「負け続けるゲーム」のため、勝ち＝不正解音）
            GameAudioManager.Instance.PlayIncorrectAnswerSE();

            yield return StartCoroutine(EndGame());
        }
        else if (player == enemy)// あいこ
        {
            // SE再生（このゲームは「負け続けるゲーム」のため、あいこ＝不正解音）
            GameAudioManager.Instance.PlayIncorrectAnswerSE();

            yield return StartCoroutine(EndGame());
        }
        else// 負け
        {
            // SE再生（このゲームは「負け続けるゲーム」のため、負け＝正解音）
            GameAudioManager.Instance.PlayCorrectAnswerSE();

            //連敗数追加
            numberOfConsecutiveLosses++;

            // カウントUIを更新する
            UpdateLoseCountUI();

            yield return new WaitForSeconds(NEXT_HAND_WAIT);

            // 次の手
            SetHandPicture();

            // 演出
            Pop();

            // プレイヤー操作有効化
            isGameActive = true;
        }
    }


    /// <summary>
    /// プレイヤーが勝利しているか判定する（true:勝ち）
    /// </summary>
    private bool IsWin(HandType player, HandType enemy)
    {
        return (player == HandType.Rock && enemy == HandType.Scissors) ||
               (player == HandType.Scissors && enemy == HandType.Paper) ||
               (player == HandType.Paper && enemy == HandType.Rock);
    }



    /// <summary>
    /// 負けた時のカウントUIを更新
    /// </summary>
    private void UpdateLoseCountUI()
    {
        loseCount.text = numberOfConsecutiveLosses.ToString();
    }




    /// <summary>
    /// クリックした画像の色変更
    /// </summary>
    private void UpdateButtonColor(Button selected)
    {
        currentSelected = selected;

        // 背景を灰色に
        selected.style.backgroundColor = Color.gray;

        // 0.1秒後に元に戻す
        Invoke(nameof(InitializationPlayerButtonColor), CLICK_BACKGROUND_COLOR_DURATION);
    }

    /// <summary>
    /// 色変更した画像を元に戻す
    /// </summary>
    private void InitializationPlayerButtonColor()
    {
        // nullチェック
        if (currentSelected != null)
        {
            //背景を白色にする
            currentSelected.style.backgroundColor = Color.white;
        }
    }




    /// <summary>
    /// ゲーム画面表示
    /// </summary>
    public void ShowGame()
    {
        gameScreen.style.display = DisplayStyle.Flex;
    }

    /// <summary>
    /// ゲーム画面非表示
    /// </summary>
    public void HideGame()
    {
        gameScreen.style.display = DisplayStyle.None;
    }


    /// <summary>
    /// タイトル画面表示処理
    /// </summary>
    private void ShowTitle()
    {
        // プレイヤー操作無効化
        isGameActive = false;

        // ゲーム画面非表示
        HideGame();

        // リザルト非表示
        resultController.Hide();
        // タイトル表示
        titleController.Show();
    }
}