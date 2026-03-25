using UnityEngine;

/// <summary>
/// ゲーム内で使用する効果音を管理・保持するクラス
/// </summary>
public class GameAudioManager : SingletonMonoBehaviour<GameAudioManager>
{
    [Header("SE再生用のAudioSource")]
    [Header("正解＆不正解SE用")]
    [SerializeField] private AudioSource answerAudioSource = null;
    [Header("プレイヤーのボタン＆表示音用")]
    [SerializeField] private AudioSource gameAudioSource = null;
    [Header("ゲームスタート＆リトライ時のUIボタン用")]
    [SerializeField] private AudioSource buttonUIAudioSource = null;

    [Header("ゲーム結果用SE")]
    [SerializeField] private AudioClip correctAnswerSound = null;// 正解音
    [SerializeField] private AudioClip incorrectAnswerSound = null;// 不正解音

    [Header("クリック・表示音")]
    [SerializeField] private AudioClip playerClickSE = null;// ボタンクリック音
    [SerializeField] private AudioClip enemyHandSE = null;// 相手の手表示音

    [Header("スタート・リトライSE")]
    [SerializeField] private AudioClip titleSE = null;// ボタンクリック音
    [SerializeField] private AudioClip retryGameSE = null;// 相手の手表示音

    /// <summary>
    /// 正解時のSEを再生
    /// </summary>
    public void PlayCorrectAnswerSE()
    {
        answerAudioSource.PlayOneShot(correctAnswerSound);
    }

    /// <summary>
    /// 不正解時のSEを再生
    /// </summary>
    public void PlayIncorrectAnswerSE()
    {
        answerAudioSource.PlayOneShot(incorrectAnswerSound);
    }



    /// <summary>
    /// プレイヤーが選択したときのSE
    /// </summary>
    public void PlayPlayerSelectSE()
    {
        gameAudioSource.PlayOneShot(playerClickSE);
    }

    /// <summary>
    /// 相手の手が表示されたときのSE
    /// </summary>
    public void PlayEnemyRevealSE()
    {
        gameAudioSource.PlayOneShot(enemyHandSE);
    }



    /// <summary>
    /// ゲーム開始時のSE
    /// </summary>
    public void PlayTitleSE()
    {
        buttonUIAudioSource.PlayOneShot(titleSE);
    }

    /// <summary>
    /// リトライ時のSE
    /// </summary>
    public void PlayRetrySE()
    {
        buttonUIAudioSource.PlayOneShot(retryGameSE);
    }
}