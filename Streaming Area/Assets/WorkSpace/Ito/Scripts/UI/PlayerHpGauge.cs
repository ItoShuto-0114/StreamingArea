using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PlayerHpGauge : MonoBehaviour
{
    [SerializeField] Image _HpBarImage;
    Player _player;
    void Start()
    {
        _player = FindFirstObjectByType<Player>();
    }
    void Update()
    {
        if (_player == null ||_player.MaxHp <= 0) return;
        _HpBarImage.fillAmount =_player.CurrentHp / _player.MaxHp;
    }
}
