using UnityEngine;
using TMPro;
using DG.Tweening;

public class SkillCardUI : MonoBehaviour
{
    [SerializeField] private TMP_Text skillNameText;
    [SerializeField] private TMP_Text damageText;

    public BattleState state;
    private BattleSceneManager battlescenemanager;
    private SkillManager skillManager;
    private int cardIndex;
    private bool isSelected = false;

    private float originalY;

    private void Start()
    {
        originalY = transform.localPosition.y;
    }

    public void SetCard(SkillData skill, int index, SkillManager manager , BattleSceneManager battlemanager)
    {
        cardIndex = index;
        skillManager = manager;
        battlescenemanager = battlemanager;
        skillNameText.text = skill.skillName;
        damageText.text = skill.damage.ToString();
    }
    public void OnClick()
    {
        if (!isSelected)
        {
            skillManager.SelectSkill(cardIndex);
            SelectCard();
        }
        else
        {
            skillManager.CancelSkill(cardIndex);
            CanselCard();
        }
    }

    private void DestoryCard()
    {
        Destroy(gameObject); 
    }

    private void SelectCard()
    {
        isSelected = true;
        transform.DOLocalMoveY(-125f, 0.2f).SetEase(Ease.OutQuad);
    }

    private void CanselCard()
    {
        isSelected = false;
        transform.DOLocalMoveY(originalY, 0.2f).SetEase(Ease.OutQuad);
    }

    private void Update()
    {
        if (battlescenemanager == null)
        {
            return;
        }

        if (battlescenemanager.state == BattleState.JudgementTurn)
        {
            Destroy(gameObject);
        }
    }
}