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
    [SerializeField] private BattleComent battleComent;
    [SerializeField] private BattleEventManager battleEventManager;
    [SerializeField] private SkillManager skillManager;
    [SerializeField] private Enemy enemy;
    [SerializeField] private Player player;
    [SerializeField] private EnemySkillManager enemySkillManager;
    [SerializeField] private SkillCompatibility skillCompatibility;
    [SerializeField] private CardSpawner cardSpawner;
    [SerializeField] private SkillCardUI skillcardUI;
    [SerializeField] private GameObject selectButton;
    private bool isUsingCards;
    private bool isJudging = false;

    public BattleState state;

    void Start()
    {
        state = BattleState.Start;
    }

    private void Update()
    {
        if (state == BattleState.Start)
        {
            skillManager.ResetSkill();
            skillManager.DrawSkill();
            skillManager.DrawSkill();
            skillManager.DrawSkill();
            skillManager.DrawSkill();
            skillManager.DrawSkill();
            cardSpawner.SpawnCards();

            enemySkillManager.SelectSkill();
            state = BattleState.SelectTurn;
            battleEventManager.CombatLog.OnNext("SelectTurnTurn");
            battleEventManager.CombatLog.OnNext("技を選択してください");
        }
        else if (state == BattleState.SelectTurn)
        {
            if (skillManager.SelectedSkill.Count == 3)
            {
                selectButton.SetActive(true);
            }
            else
            {
                selectButton.SetActive(false);
            }
        }
        else if (state == BattleState.JudgementTurn)
        {
            selectButton.SetActive(false);
            JudgementTurnProcess().Forget();
        }
        else if (state == BattleState.PlayerTurn)
        {
            // プレイヤーのターン
            if (!isUsingCards)
            {
                UsePlayerCards().Forget();
            }
        }
        else if (state == BattleState.EnemyTurn)
        {
            // 敵のターン
            if (!isUsingCards)
            {
                UseEnemyCard().Forget();
            }
        }
        else if (state == BattleState.DrawTurn)
        {
            // 引き分け
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                state = BattleState.Start;
                battleEventManager.CombatLog.OnNext("Reset");
            }
        }

        else if (state == BattleState.BattleEnd)
        {
            // バトル終了
        }
    }

    private async UniTask JudgementTurnProcess()
    {

        if (isJudging) return;

        isJudging = true;

        battleEventManager.CombatLog.OnNext("JudgementTurn");

        SkillData playerSkill = skillManager.SelectedSkill[0];
        EnemySkillData enemySkill = enemySkillManager.SelectedSkill;

        BattleResult result = skillCompatibility.CheckSkillType(playerSkill, enemySkill);

        await UniTask.Delay(500);

        if (result == BattleResult.Win)
        {
            battleEventManager.CombatLog.OnNext("プレイヤーの勝ち");
            state = BattleState.PlayerTurn;
        }
        else if (result == BattleResult.Lose)
        {
            battleEventManager.CombatLog.OnNext("敵の勝ち");
            state = BattleState.EnemyTurn;
        }
        else
        {
            battleEventManager.CombatLog.OnNext("引き分け");
            state = BattleState.DrawTurn;
        }

        isJudging = false;
    }

    private async UniTask UsePlayerCards()
    {
        isUsingCards = true;
        await skillManager.UseCard(enemy);
        battleEventManager.CombatLog.OnNext("カード使用終了");
        isUsingCards = false;
        state = BattleState.Start;
    }

    private async UniTask UseEnemyCard()
    {
        isUsingCards = true;
        await enemySkillManager.EnemyUseCard(player, enemySkillManager.SelectedSkill);
        battleEventManager.CombatLog.OnNext("敵のカード使用終了");
        isUsingCards = false;
        state = BattleState.Start;
    }
}
