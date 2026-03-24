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
    private const float CLICK_BACKGROUND_COLOR_DURATION = 0.1f;
    private const float REMOVEPOP_EXECUTION_WAIT_TIME = 0.08f;

    private const float RESULT_WAIT = 0.1f;
    private const float NEXT_HAND_WAIT = 0.2f;

    [SerializeField] private TitleController titleController = null;
    [SerializeField] private ResultController resultController = null;


    // UIの一番上（全体の親）
    private VisualElement root = null;

    // 相手の手（中央の大きいUI）
    private VisualElement opponentPicture = null;

    // UIDocument（UXMLを持ってる本体）
    private UIDocument uiDocument = null;

    // プレイヤーのボタン
    private Button rock = null;       // グー
    private Button scissors = null;   // チョキ
    private Button paper = null;      // パー

    //　連敗数を表記するテキスト
    private Label loseCount = null;


    // 相手の手の画像
    private Texture2D rockTex = null;       //グー
    private Texture2D scissorsTex = null;   //チョキ
    private Texture2D paperTex = null;      //パー

    // プレイヤーに選択されたボタン
    private Button currentSelected = null;

    // 「Pop」多重呼び出し防止フラグ
    private bool isPopping = false;

    private bool isGameActive = true;

    private int numberOfConsecutiveLosses = 0;

    private HandType enemy;

    private enum HandType
    {
        Rock,
        Scissors,
        Paper
    }

    /// <summary>
    /// 初期化処理（ゲーム開始時に1回だけ呼ばれる）
    /// </summary>
    private void Start()
    {
        // このスクリプトが付いてるオブジェクトから取得する
        uiDocument = GetComponent<UIDocument>();

        // UIDocumentの中にあるUIのルートを取得
        root = uiDocument.rootVisualElement;

        // UI要素を名前で取得
        // 相手の手（UXMLの name="Opponent" と一致させる）
        opponentPicture = root.Q<VisualElement>("HandPicture");

        // ボタン取得（UXMLのnameと一致必須）
        rock = root.Q<Button>("Rock");
        scissors = root.Q<Button>("Scissors");
        paper = root.Q<Button>("Paper");

        loseCount = root.Q<Label>("LoseCount");

        // Resourcesフォルダ基準でパス指定
        rockTex = Resources.Load<Texture2D>("BackGround/2DImage/janken_gu");
        scissorsTex = Resources.Load<Texture2D>("BackGround/2DImage/janken_choki");
        paperTex = Resources.Load<Texture2D>("BackGround/2DImage/janken_pa");


        if (opponentPicture == null)
            Debug.Log("Opponentが見つからない");

        if (rock == null || scissors == null || paper == null)
            Debug.Log("ボタンのどれかが見つからない");

        titleController.OnStartGame -= StartGame;
        titleController.OnStartGame += StartGame;

        resultController.OnRetry -= StartGame;
        resultController.OnRetry += StartGame;

        resultController.OnBackToTitle -= ShowTitle;
        resultController.OnBackToTitle += ShowTitle;

        // ボタンイベント登録
        rock.clicked += () => StartCoroutine(OnPlayerChoiceRoutine(HandType.Rock, rock));                // グー
        scissors.clicked += () => StartCoroutine(OnPlayerChoiceRoutine(HandType.Scissors, scissors));    // チョキ
        paper.clicked += () => StartCoroutine(OnPlayerChoiceRoutine(HandType.Paper, paper));             // パー

        SetHandPicture();

        // 初回演出（起動時に一度ポップ）
        Pop();

        HideGame();

        isGameActive = true;
    }

    private void StartGame()
    {
        isGameActive = true;

        titleController.Hide();
        resultController.Hide();

        resultController.ResetButton();

        InitializeGame();

        Pop();

        ShowGame();
    }

    private void ShowTitle()
    {
        isGameActive = false;

        HideGame();
        resultController.Hide();   // リザルト消す
        titleController.Show();    // タイトル表示
    }

    /// <summary>
    /// 各項目初期化
    /// </summary>
    private void InitializeGame()
    {
        numberOfConsecutiveLosses = 0;

        rock.SetEnabled(true);
        scissors.SetEnabled(true);
        paper.SetEnabled(true);

        LoseCountUI();
        SetHandPicture();
    }

    /// <summary>
    /// 相手の手を拡大させる処理
    /// USSのクラスを付け外ししてアニメーションさせる
    /// </summary>
    private void Pop()
    {
        // アニメーション中かどうかの確認
        if (isPopping) return;

        isPopping = true;

        // RemoveFromClassList＝クラス外す（元に戻る）
        opponentPicture.RemoveFromClassList("hand-pop");

        // AddToClassList＝クラスつける
        opponentPicture.AddToClassList("hand-pop");

        GameAudioManager.Instance.PlayEnemyRevealSE();

        // 0.05秒後にRemovePopを処理する
        Invoke(nameof(RemovePop), REMOVEPOP_EXECUTION_WAIT_TIME);
    }

    /// <summary>
    /// 相手の手をランダムで決定し、対応する画像を設定する
    /// </summary>
    private void SetHandPicture()
    {
        enemy = (HandType)UnityEngine.Random.Range(0, Enum.GetValues(typeof(HandType)).Length);

        Texture2D opponentTexture = null;

        switch (enemy)
        {
            case HandType.Rock:
                opponentTexture = rockTex;
                break;
            case HandType.Scissors:
                opponentTexture = scissorsTex;

                break;
            case HandType.Paper:
                opponentTexture = paperTex;
                break;
        }

        // 相手の手　画像切り替え
        opponentPicture.style.backgroundImage = new StyleBackground(opponentTexture);

    }

    /// <summary>
    /// ポップ状態を解除する
    /// </summary>
    private void RemovePop()
    {
        // RemoveFromClassList＝クラス外す（元に戻る）
        opponentPicture.RemoveFromClassList("hand-pop");

        // フラグを元に戻す
        isPopping = false;
    }

    /// <summary>
    /// プレイヤーの入力を受け取り、勝敗判定とUI更新を行う
    /// </summary>
    private IEnumerator OnPlayerChoiceRoutine(HandType player, Button selectedButton)
    {
        if (!isGameActive) yield break;

        isGameActive = false;

        GameAudioManager.Instance.PlayPlayerSelectSE();

        // ボタン色変更
        UpdateButtonColor(selectedButton);

        yield return new WaitForSeconds(RESULT_WAIT);


        if (IsWin(player, enemy))
        {
            Debug.Log("勝ち");
            GameAudioManager.Instance.PlayIncorrectAnswerSE();

            yield return StartCoroutine(EndGame());
        }
        else if (player == enemy)
        {
            Debug.Log("あいこ");
            GameAudioManager.Instance.PlayIncorrectAnswerSE();

            yield return StartCoroutine(EndGame());
        }
        else
        {
            Debug.Log("負け");
            GameAudioManager.Instance.PlayCorrectAnswerSE();

            numberOfConsecutiveLosses++;

            // カウントUIを更新する
            LoseCountUI();

            yield return new WaitForSeconds(NEXT_HAND_WAIT);

            // 次の手
            SetHandPicture();

            // 演出
            Pop();

            isGameActive = true;
        }
    }

    private IEnumerator EndGame()
    {
        isGameActive = false;

        // 入力禁止
        rock.SetEnabled(false);
        scissors.SetEnabled(false);
        paper.SetEnabled(false);

        yield return new WaitForSeconds(0.3f);

        HideGame();

        resultController.Show(numberOfConsecutiveLosses);
    }

    private bool IsWin(HandType player, HandType enemy)
    {
        return (player == HandType.Rock && enemy == HandType.Scissors) ||
               (player == HandType.Scissors && enemy == HandType.Paper) ||
               (player == HandType.Paper && enemy == HandType.Rock);
    }

    /// <summary>
    /// 負けた時のカウントUIを更新
    /// </summary>
    private void LoseCountUI()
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
        // 背景を白色に
        if (currentSelected != null)
        {
            currentSelected.style.backgroundColor = Color.white;
        }
    }

    public void ShowGame()
    {
        root.style.display = DisplayStyle.Flex;
    }

    public void HideGame()
    {
        root.style.display = DisplayStyle.None;
    }
}