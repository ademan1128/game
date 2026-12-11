using UnityEngine;
using Cysharp.Threading.Tasks;
public class BattleCharacter : MonoBehaviour
{
    [SerializeField] protected CharacterData characterData;
    [SerializeField] private BattleEventManager battleEventManager;
    [SerializeField] private HealthGauge healthGauge;

    [SerializeField] protected int maxHP = 100;
    [SerializeField] protected int addFireTurns = 0;
    [SerializeField] protected int addFiredamage = 0;

    [SerializeField]private int currentHP;
    public int CurrentHP => currentHP;
    public int MaxHP => maxHP;

    private void Start()
    {
        currentHP = maxHP;
    }

    // ダメージを受ける処理
    public async UniTask TakeDamage(int damage)
    {

        currentHP -= damage;

        if (currentHP < 0)
        {
            currentHP = 0;
        }
        await battleEventManager.ShowComment($"ダメージ：{damage}");
        await battleEventManager.ShowComment($"残りHP：{currentHP}");
        healthGauge.SetGauge((float)currentHP / maxHP);

        if (addFireTurns > 0)
        {
            currentHP -= addFiredamage;
            addFireTurns--;
            await battleEventManager.ShowComment($"付与されていた炎上ダメージ：{damage}:残り{addFireTurns}ターン");
            healthGauge.SetGauge((float)currentHP / maxHP);

        }
    }

    // 炎上状態異常を付与
    public async UniTask AddFire(int damage, int turns)
    {
        await battleEventManager.ShowComment($"炎上を付与！ ダメージ:{damage} ターン:{turns}");
        currentHP -= damage;
        addFireTurns = turns;
        addFiredamage = damage;
    }

}
