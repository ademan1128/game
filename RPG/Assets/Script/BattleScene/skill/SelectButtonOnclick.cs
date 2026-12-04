using UnityEngine;

public class SelectButtonOnclick : MonoBehaviour
{
    [SerializeField] private BattleSceneManager battleSceneManager;
    [SerializeField] private SkillManager skillManager;

    public void OnClick()
    {
        if (skillManager.SelectedSkill.Count > 0)
        {
            battleSceneManager.state = BattleState.JudgementTurn;
        }
    }
}

