using UnityEngine;
using Cysharp.Threading.Tasks;

[CreateAssetMenu(menuName = "Battle/Effects/Fire")]
public class FireEffect : SkillEffect
{
    public int damage;
    public int turns;
    public override async UniTask Execute(BattleCharacter target)
    {
        // ‰Šã‚ğ•t—^‚·‚éˆ—
        await target.AddFire(damage, turns);
    }
}