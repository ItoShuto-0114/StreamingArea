using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct HitBox
{
    [Tooltip("当たり判定の名前")] public string Name;
    [Tooltip("プレイヤーからの距離")] public Vector3 Offset;
    [Tooltip("当たり判定のサイズ")]public Vector3 Size;
    [Tooltip("攻撃力に掛ける倍率")]public float DamageRate;
    [Tooltip("攻撃を離してから判定が出るまで")]public float Startup;
    [Tooltip("判定が出ている時間")]public float Active;
    [Tooltip("判定が消えてから次の入力を受けるまで")]public float Recovery;
    [Tooltip("当たった時に追加される共振ゲージの数値")] public float ResonantPoint;
    [Tooltip("当たった時に追加される熱狂値")] public float FeverPoint;
}
[System.Serializable]
public class PlayerAttack
{
    
    [Header("攻撃力"), SerializeField] float _power;

    [Header("音速斬り")]
    [Header("ダメージ倍率"), SerializeField] float _sonicSlashpowerRate = 1.25f;
    [Header("移動時間"), SerializeField] float _dashTime = 0.1f;
    [Header("斬る間隔"), SerializeField] float _sonicSlashInterval;
    [Header("敵の距離"), SerializeField] Vector3 _offset = new Vector3(3, 0, 0);
    [Header("熱狂値の値"), SerializeField] float _sonicSlashpoint = 500;

    [Header("共振斬り")]
    [Header("ダメージ倍率"), SerializeField] float _resonantSlashpowerRate =1.5f;
    [Header("時間を止める秒数"), SerializeField] float _resonantTime = 3f;

    [Header("チャージ斬り")][Header("コンボのリセット時間"), SerializeField] float _resetComboTime = 2;
    [Header("最大溜め時間"), SerializeField] float _maxChargeTime = 3;
    [Header("通常攻撃とチャージ攻撃を切り替える時間"), SerializeField] float _chargeRequiredTime = 0.5f;

    [Header("当たり判定")]
    [SerializeField] HitBox _firstAttack = new() { Name = "一段目", Offset = new Vector3(1, 0, 0), Size = new Vector3(1, 1, 2), DamageRate = 1, Startup = 0.1f, Active = 0.1f, Recovery = 0.1f, ResonantPoint = 10,FeverPoint = 50f };
    [SerializeField] HitBox _secondAttack = new() { Name = "二段目", Offset = new Vector3(1, 0, 0), Size = new Vector3(1, 1, 2), DamageRate = 1, Startup = 0.1f, Active = 0.1f, Recovery = 0.1f, ResonantPoint = 15, FeverPoint = 70f };
    [SerializeField] HitBox _thirdAttack = new() { Name = "三段目", Offset = new Vector3(1, 0, 0), Size = new Vector3(1.5f, 1, 2), DamageRate = 1, Startup = 0.1f, Active = 0.1f, Recovery = 0.1f, ResonantPoint = 20, FeverPoint = 100f };
    [SerializeField] HitBox _chargeAttack = new() { Name = "チャージ攻撃", Offset = new Vector3(1, 0, 0), Size = new Vector3(2, 1, 2), DamageRate = 1, Startup = 0.1f, Active = 0.1f, Recovery = 0.1f, ResonantPoint = 30, FeverPoint = 200f };
    [SerializeField] HitBox _jumpAttack = new() { Name = "ジャンプ攻撃", Offset = new Vector3(1, 0, 0), Size = new Vector3(2, 1, 2), DamageRate = 1, Startup = 0.1f, Active = 0.1f, Recovery = 0.1f, ResonantPoint = 20, FeverPoint = 150f };
    [SerializeField] HitBox _dashAttack = new() { Name = "ダッシュ攻撃", Offset = new Vector3(1, 0, 0), Size = new Vector3(2, 1, 2), DamageRate = 1, Startup = 0.1f, Active = 0.1f, Recovery = 0.1f, ResonantPoint = 10, FeverPoint = 200f };

    [Header("アニメーター")]
    [SerializeField] Animator _anim;

    public bool IsInvincible { get; private set; }
    Transform _player;
    int _facing;
    int _combo;
    float _timer;
    float _chargeTime;
    bool _isCharging;
    bool _isAttacking;
    
    HitBox _activeBox;
    bool _showBox;
    float _attackSpeedRate = 1;
    float _powerRate = 1;
    float _hitBoxRate = 1;
    
    ComboCounter _counter;
    ResonantEnergy _resonantEnergy;
    public void TakePlayerInfo(Transform player, int facing)
    {
        _player = player;
        _facing = facing;
    }
    public void UpdateAttack()
    {
        ComboTimerCheck();
    }
    public void ComboTimerCheck()
    {
        _timer += Time.deltaTime;
        if (_timer >= _resetComboTime)
        {
            _combo = 0;
            _timer = 0;
        }
    }
    public IEnumerator ChargeRelease(bool isDashing, bool isJumping)
    {
        float charge = _chargeTime;
        _chargeTime = 0;
        _isCharging = false;
        if (_isAttacking) yield break;

        if (isJumping) yield return JumpAttack();
        else if (isDashing) yield return DashAttack();
        else if (charge <= _chargeRequiredTime) yield return Attack();
        else yield return ChargeAttack(charge);
    }
    public void Charging()
    {
        _isCharging = true;
        _chargeTime += Time.deltaTime;
        if (_chargeTime > _maxChargeTime)
        {
            _chargeTime = _maxChargeTime;
        }
    }
    IEnumerator ChargeAttack(float charge)
    {
        _combo = 0;
        PlayAnimation("ChargeAttack");
        _timer = 0;
        yield return AttackHitRoutine(_chargeAttack,_chargeAttack.Name ,charge * _power * _chargeAttack.DamageRate * _powerRate);
    }
    IEnumerator Attack()
    {
        _timer = 0;
        switch (_combo)
        {
            case 0:
                _combo = 1;
                PlayAnimation("Attack1");
                yield return AttackHitRoutine(_firstAttack,_firstAttack.Name, _power * _firstAttack.DamageRate * _powerRate);
                break;
            case 1:
                _combo = 2;
                PlayAnimation("Attack2");
                yield return AttackHitRoutine(_secondAttack,_secondAttack.Name, _power * _secondAttack.DamageRate * _powerRate);
                break;
            case 2:
                _combo = 0;
                PlayAnimation("Attack3");
                yield return AttackHitRoutine(_thirdAttack,_thirdAttack.Name, _power * _thirdAttack.DamageRate * _powerRate);
                break;
        }
    }
    public IEnumerator DashAttack()
    {
        yield return AttackHitRoutine(_dashAttack,_dashAttack.Name,_power * _dashAttack.DamageRate  * _powerRate);
    }
    public IEnumerator JumpAttack()
    {
        yield return AttackHitRoutine(_jumpAttack,_jumpAttack.Name, _power * _jumpAttack.DamageRate * _powerRate);
    }
    public IEnumerator SonicSlash()//音速斬り
    {
        var LockOnEnemies = EnemyManager.Instance?.LockedOnEnemy();
        if (_player == null)
        {
            _player = EnemyManager.Instance?.PlayerTransform;
        }
        if (_player == null || LockOnEnemies == null || LockOnEnemies.Count == 0) yield break;
        IsInvincible = true;
        try
        {
            PlayAnimation("SonicCharge");                       // 構える
            Vector3 searchPos = _player.position;               // 敵を選ぶ基準の位置
            while (LockOnEnemies.Count > 0)
            {
                var NextEnemy = EnemyManager.Instance?.NearistEnemy(LockOnEnemies, searchPos);
                if (NextEnemy == null)
                {
                    PlayAnimation("Caster_idle_v2_fbx");        // 途中で終わる時は待機へ戻す
                    yield break;
                }
                LockOnEnemies.Remove(NextEnemy);
                Vector3 enemyPos = NextEnemy.transform.position; // 先に保存
                searchPos = enemyPos;

                bool isLast = LockOnEnemies.Count == 0;
                if (isLast)
                {
                    // 最後の敵の左側にだけワープして斬る
                    Vector3 target = enemyPos + new Vector3(-_offset.x, _offset.y, _offset.z);
                    yield return SonicDash(target);
                    PlayAnimation("SonicSlash");
                    yield return new WaitForSeconds(0.05f);
                }
                if (NextEnemy != null)
                {
                    NextEnemy.TakeDamage(_power * _sonicSlashpowerRate * _powerRate);
                    _counter?.AddFever(_sonicSlashpoint, "音速斬りが当たった！");
                }
                yield return new WaitForSeconds(isLast ? 0.4f : _sonicSlashInterval);
            }
        }
        finally
        {
            IsInvincible = false;
        }
    }
       
    public IEnumerator SonicDash(Vector3 target)
    {
        Vector3 Start = _player.transform.position;
        float t = 0;
        while (t < _dashTime)
        {
            t += Time.deltaTime;
            _player.position = Vector3.Lerp(Start, target, t / _dashTime);
            yield return null;
        }
        _player.position = target;
    }
    public IEnumerator ResonantSlash()//共振斬り
    {
        EnemyManager.Instance?.SetStop(true);
        var ScreenOnEnemy = EnemyManager.Instance?.EnemiesOnScreen();
        if (ScreenOnEnemy == null)
        {
            EnemyManager.Instance?.SetStop(false); yield break;
        }
        foreach(var e in ScreenOnEnemy)
        {
            if (e == null) continue;
            e.TakeDamage(_power * _resonantSlashpowerRate * _powerRate);
        }
        yield return new WaitForSeconds(_resonantTime);
        EnemyManager.Instance?.SetStop(false);
    }
    
    IEnumerator AttackHitRoutine(HitBox box,string name, float damage)
    {
        _isAttacking = true;
        Debug.Log(name);
        yield return new WaitForSeconds(box.Startup/_attackSpeedRate);

        _activeBox = box;
        _showBox = true;
        var hitcol = new HashSet<Collider>();
        float timer = 0;
        while (timer < box.Active/_attackSpeedRate)
        {
            DoHit(_player.position, _facing, box, damage, hitcol);
            timer += Time.deltaTime;
            yield return null;
        }
        _showBox = false;
        yield return new WaitForSeconds(box.Recovery/_attackSpeedRate);
        _isAttacking = false;
    }
    public void DoHit(Vector3 origin, int facing, HitBox box, float damage, HashSet<Collider> hitcol)
    {
        Vector3 center = origin + new Vector3(box.Offset.x * facing, box.Offset.y, 0f);
        Collider[] hits = Physics.OverlapBox(center, box.Size / 2 * _hitBoxRate, Quaternion.identity);
        foreach (var c in hits)
        {
            if (c.transform.root == _player.root) continue;
            if (!hitcol.Add(c)) continue;//すでに当たっていたら飛ばす
            if (c.TryGetComponent<IDamageable>(out var target))
            {
                target.TakeDamage(damage);
                _counter?.AddFever(box.FeverPoint, box.Name + "が当たった");
                Debug.Log(target + "に" + damage + "ダメージ!");
                _resonantEnergy?.AddResonantEnergy(box.ResonantPoint);
            }
        }
    }
    public void OnDrawGizmos(Vector3 origin)
    {
        if (!_showBox) return;
        Vector3 center = origin + new Vector3(_activeBox.Offset.x * _facing, _activeBox.Offset.y, 0f);
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(center, _activeBox.Size * _hitBoxRate);
    }
    public void SetFever(ComboCounter Counter)
    {
        _counter = Counter;
    }
    public void SetRate(float powerrate, float attackspeedrate,float hitboxrate)
    {
        _powerRate = powerrate;
        _attackSpeedRate = attackspeedrate;
        _hitBoxRate = hitboxrate;
    }
    public void SetResonantEnergy(ResonantEnergy ResonantEnergy)
    {
        _resonantEnergy = ResonantEnergy;
    }
    void PlayAnimation(string stateName)
    {
        if (_anim == null) return;
        _anim.speed = _attackSpeedRate;
        if (_anim != null)
        {
            _anim.CrossFadeInFixedTime(stateName, 0.05f, 0, 0f);
        }
    }
}
