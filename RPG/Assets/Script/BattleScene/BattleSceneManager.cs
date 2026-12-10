
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;

public enum BattleState
{
    Start,
    SelectTurn,
    JudgementTurn,
    PlayerTurn,
    EnemyTurn,
    PlayerAttackTurn,
    EnemyAttackTurn,
    DrawTurn,
    BattleEnd
}

public class BattleSceneManager : MonoBehaviour
{
    [Header("各種マネージャー")]
    [SerializeField] private BattleEventManager battleEventManager;
    [SerializeField] private SkillManager skillManager;
    [SerializeField] private EnemySkillManager enemySkillManager;
    [SerializeField] private SkillCompatibility skillCompatibility;
    [SerializeField] private CardSpawner cardSpawner;

    [Header("キャラクター")]
    [SerializeField] private Enemy enemy;
    [SerializeField] private Player player;

    [Header("UI")]
    [SerializeField] private GameObject selectButton;

    public BattleState state;

    private void Start()
    {
        state = BattleState.Start;
        BattleProcess().Forget();
    }

    // バトル全体の進行管理
    private async UniTask BattleProcess()
    {
        var token = this.GetCancellationTokenOnDestroy();//オブジェクトが破棄されたときにキャンセルするためのトークンを取得

        try//ここでtry,catchを使うことで、オブジェクトが破棄されたときにキャンセルされるようにしている
        {
            while (state != BattleState.BattleEnd)
            {
                switch (state)
                {
                    case BattleState.Start:
                        await StartBattle();
                        break;

                    case BattleState.SelectTurn:
                        await SelectTurnProcess(token);
                        break;

                    case BattleState.JudgementTurn:
                        await JudgementTurnProcess();
                        break;

                    case BattleState.PlayerTurn:
                        await UsePlayerCards();
                        break;

                    case BattleState.EnemyTurn:
                        await UseEnemyCard();
                        break;

                    case BattleState.DrawTurn:
                        await DrawTurnProcess(token);
                        break;

                    default:
                        await UniTask.Yield(token);
                        break;
                }
            }
        }
        catch (System.OperationCanceledException)
        {
            // オブジェクト破棄時のキャンセル
        }

        selectButton.SetActive(false);
    }

    // バトル開始処理
    private async UniTask StartBattle()
    {
        skillManager.ResetSkill();

        // スキルを5枚引く
        for (int i = 0; i < 5; i++)
        {
            skillManager.DrawSkill();
        }

        cardSpawner.SpawnCards();

        // 敵の使用スキルを決定
        enemySkillManager.SelectSkill();

        state = BattleState.SelectTurn;

        await battleEventManager.ShowComment("技を選択してください");
    }

    // スキル選択処理
    private async UniTask SelectTurnProcess(
        System.Threading.CancellationToken token)
    {
        selectButton.SetActive(false);

        while (state == BattleState.SelectTurn)
        {
            // スキルが3枚選択されているか確認
            bool canSelect = skillManager.SelectedSkill.Count == 3;

            selectButton.SetActive(canSelect);

            await UniTask.Yield(token);
        }

        selectButton.SetActive(false);
    }

    // 勝敗判定処理
    private async UniTask JudgementTurnProcess()
    {
        await battleEventManager.ShowComment("判定中...");

        SkillData playerSkill = skillManager.SelectedSkill[0];
        EnemySkillData enemySkill = enemySkillManager.SelectedSkill;

        BattleResult result = skillCompatibility.CheckSkillType(
            playerSkill,
            enemySkill
        );

        if (result == BattleResult.Win)
        {
            await battleEventManager.ShowComment("プレイヤーの勝ち");
            state = BattleState.PlayerTurn;
        }
        else if (result == BattleResult.Lose)
        {
            await battleEventManager.ShowComment("敵の勝ち");
            state = BattleState.EnemyTurn;
        }
        else
        {
            await battleEventManager.ShowComment("引き分け");
            state = BattleState.DrawTurn;
        }
    }

    // プレイヤーのカード使用処理
    private async UniTask UsePlayerCards()
    {
        await skillManager.UseCard(enemy);

        await battleEventManager.ShowComment("カード使用終了");

        state = BattleState.Start;
    }

    // 敵のカード使用処理
    private async UniTask UseEnemyCard()
    {
        await enemySkillManager.EnemyUseCard(
            player,
            enemySkillManager.SelectedSkill
        );

        await battleEventManager.ShowComment("敵のカード使用終了");

        state = BattleState.Start;
    }

    // 引き分け処理
    private async UniTask DrawTurnProcess(
        System.Threading.CancellationToken token)
    {
        await UniTask.WaitUntil(
            () => Keyboard.current != null &&
                  Keyboard.current.spaceKey.wasPressedThisFrame,
            cancellationToken: token
        );

        state = BattleState.Start;
    }
}
