using UnityEngine;

/// <summary>
/// ゲーム内で使用する効果音を管理・保持するクラス
/// </summary>
public class GameAudioManager : SingletonMonoBehaviour<GameAudioManager>
{
    [Header("SE再生用のAudioSource")]
    [SerializeField] private AudioSource resultSE = null;
    [SerializeField] private AudioSource directionSE = null;

    [Header("ゲーム結果用SE")]
    [SerializeField] private AudioClip correctAnswerSound = null;
    [SerializeField] private AudioClip incorrectAnswerSound = null;

    [Header("操作・演出用SE")]
    [SerializeField] private AudioClip playerClickSE = null;
    [SerializeField] private AudioClip enemyHandSE = null;

    /// <summary>
    /// 正解時のSEを再生
    /// </summary>
    public void PlayCorrectAnswerSE()
    {
        resultSE.PlayOneShot(correctAnswerSound);
    }

    /// <summary>
    /// 不正解時のSEを再生
    /// </summary>
    public void PlayIncorrectAnswerSE()
    {
        resultSE.PlayOneShot(incorrectAnswerSound);
    }



    /// <summary>
    /// プレイヤーが選択したときのSE
    /// </summary>
    public void PlayPlayerSelectSE()
    {
        directionSE.PlayOneShot(playerClickSE);
    }

    /// <summary>
    /// 相手の手が表示されたときのSE
    /// </summary>
    public void PlayEnemyRevealSE()
    {
        directionSE.PlayOneShot(enemyHandSE);
    }
}
