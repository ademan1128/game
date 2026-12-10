
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class SkillManager : MonoBehaviour
{
    [Header("プレイヤーデータ")]
    [SerializeField] private PlayerData playerData;

    [Header("すべてのスキル")]
    [SerializeField] private List<SkillData> allSkills = new List<SkillData>();

    [Header("プレイヤーが所持しているスキル")]
    [SerializeField] private List<SkillData> ownedSkills = new List<SkillData>();

    [Header("現在使用可能なスキル")]
    [SerializeField] private List<SkillData> handSkills = new List<SkillData>();
    public List<SkillData> HandSkills => handSkills;

    [Header("使う技")]
    [SerializeField] private List<SkillData> selectedSkill = new List<SkillData>();
    public List<SkillData> SelectedSkill => selectedSkill;

    [Header("選択した技のインデックスリスト")]
    [SerializeField] private List<int> selectedSkillIndex = new List<int>();

    [SerializeField] private BattleEventManager battleEventManager;

    private void Awake()
    {
        // 初期スキルを所持スキルに追加
        foreach (SkillData skill in playerData.startSkills)
        {
            AddOwnedSkill(skill);
        }
    }

    public void AddOwnedSkill(SkillData skill)
    {
        ownedSkills.Add(skill);
    }

    public void RemoveOwnedSkill(SkillData skill)
    {
        ownedSkills.Remove(skill);
    }

    public void AddHandSkill(SkillData skill)
    {
        handSkills.Add(skill);
    }

    public void RemoveHandSkill(SkillData skill)
    {
        handSkills.Remove(skill);
    }

    // 所持スキルからランダムに1枚手札へ
    public void DrawSkill()
    {
        if (ownedSkills.Count == 0)
            return;

        int index = Random.Range(0, ownedSkills.Count);

        AddHandSkill(ownedSkills[index]);
    }

    public void ResetSkill()
    {
        handSkills.Clear();
        selectedSkill.Clear();
        selectedSkillIndex.Clear();
    }

    public void SelectSkill(int index)
    {
        if (selectedSkillIndex.Count >= 3)
            return;

        if (selectedSkillIndex.Contains(index))
            return;

        if (index < 0 || index >= handSkills.Count)
            return;

        selectedSkillIndex.Add(index);
        selectedSkill.Add(handSkills[index]);
    }

    public void CancelSkill(int index)
    {
        if (!selectedSkillIndex.Contains(index))
            return;

        int selectedIndex = selectedSkillIndex.IndexOf(index);

        selectedSkillIndex.RemoveAt(selectedIndex);
        selectedSkill.RemoveAt(selectedIndex);
    }

    // カード使用処理
    public async UniTask UseCard(BattleCharacter target)
    {
        foreach (SkillData skill in selectedSkill)
        {
            // 技の使用コメント
            await battleEventManager.ShowComment($"使用する技: {skill.skillName} ダメージ: {skill.damage}");

            // ダメージ処理
            await target.TakeDamage(skill.damage);

            // 追加効果
            if (skill.effects != null)
            {
                foreach (SkillEffect effect in skill.effects)
                {
                    await effect.Execute(target);
                }
            }

            // 次の技まで少し待機
            await UniTask.Delay(500);
        }
    }
}
