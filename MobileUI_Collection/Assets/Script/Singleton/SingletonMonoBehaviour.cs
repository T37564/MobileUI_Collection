using System;
using UnityEngine;

/// <summary>
///  MonoBehaviour を継承したシングルトン用の汎用クラス。
/// </summary>
public class SingletonMonoBehaviour<T> : MonoBehaviour where T : MonoBehaviour
{
    // シングルトンインスタンスを保持する静的フィールド
    private static T instance;

    // static＝クラス依存のメソッド変数
    // public＝インスタンス依存
    // this　＝自分のインスタンスのこと
    // as    ＝型変換に使われる演算子

    /// <summary>
    /// シーン上に存在するインスタンスを返すプロパティ。ゲッターを設定する。
    /// </summary>
    public static T Instance
    {
        // ゲッター
        // get＝外部からプロパティの値を読み取る時に実行されるコード
        get
        {
            // インスタンスがないとき
            if (instance == null)
            {
                // typeof＝型そのもの（Typeオブジェクト）を取得する演算子
                Type t = typeof(T);

                // FindFirstObjectByType
                // 指定された型の中で最初に見つかったアクティブなロード済みオブジェクトを返す
                instance = (T)FindFirstObjectByType(t);

                // それでも見つからないとき
                if (instance == null)
                {
                    // エラー表示をする
                    Debug.LogError(t + "をアタッチしているGameObjectはありません");
                }
            }

            // インスタンスを返す
            return instance;
        }
    }


    /// <summary>
    /// 生成されてすぐに呼ばれる
    /// </summary>
    virtual protected void Awake()
    {
        // インスタンスの重複チェック
        CheckInstance();
    }


    /// <summary>
    /// インスタンスの重複チェックと余分なインスタンスの自動削除メソッド
    /// </summary>
    protected bool CheckInstance()
    {
        // インスタンスがないとき
        if (instance == null)
        {
            // インスタンスを入れる
            instance = this as T;
            return true;
        }
        else if (Instance == this)// Instanceに入っているインスタンスが自分自身だった場合
        {
            return true;
        }

        // 別のインスタンスがあったとき
        // この書き方だとComponentだけ削除される
        Destroy(this);

        return false;
    }
}