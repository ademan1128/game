
using Cysharp.Threading.Tasks;
using UnityEngine;

public class EnemySkillManager : MonoBehaviour
{
    [SerializeField] private Enemy enemy;
    [SerializeField] private HealthGauge healthGauge;
    [SerializeField] private BattleEventManager battleEventManager;

    // 敵が今回のターンで選んだスキル
    private EnemySkillData selectedSkill;

    public EnemySkillData SelectedSkill => selectedSkill;

    public void SelectSkill()
    {
        EnemySkillData[] skills = enemy.Data.enemySkillDatas;

        if (skills == null || skills.Length == 0)
            return;

        selectedSkill = skills[Random.Range(0, skills.Length)];
    }

    public void ResetSkill()
    {
        selectedSkill = null;
    }

    public async UniTask EnemyUseCard(BattleCharacter target,EnemySkillData skill)
    {
        // 使用する技のコメント
        await battleEventManager.ShowComment($"敵が使用する技: {skill.skillName} ダメージ: {skill.damage}");

        // ダメージ処理
        await target.TakeDamage(skill.damage);

        // 敵のHPゲージ演出
        healthGauge.GaugeTakeDamage();

        // 追加効果
        foreach (SkillEffect effect in skill.effects)
        {
            await effect.Execute(target);
        }

        await UniTask.Delay(500);
    }
}
