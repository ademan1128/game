
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using Cysharp.Threading.Tasks;

public class BattleComent : MonoBehaviour
{
    [SerializeField] private TMP_Text _text;

    [Header("文字送り速度")]
    [SerializeField] private float _delayDuration = 0.05f;

    [Header("早送り倍率")]
    [SerializeField] private float speedUpMultiplier = 2f;

    public async UniTask Show(string text)
    {
        _text.text = text;
        _text.maxVisibleCharacters = 0;

        int length = _text.text.Length;

        for (int i = 0; i < length; i++)
        {
            _text.maxVisibleCharacters = i + 1;

            // スペースキーを押している間は2倍速
            float delay = _delayDuration;

            if (Keyboard.current != null &&
                Keyboard.current.spaceKey.isPressed)
            {
                delay /= speedUpMultiplier;
            }

            await UniTask.Delay(
                (int)(delay * 1000),
                cancellationToken: this.GetCancellationTokenOnDestroy()
            );
        }

        _text.maxVisibleCharacters = length;
    }
}
