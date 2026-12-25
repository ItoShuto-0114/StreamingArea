using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// プレイヤーの窓口。入力を受け取り、PlayerControllerに指示を出す
/// </summary>
public class Player : MonoBehaviour,IDamageable
{
    [Header("移動")]
    [SerializeField] private float _moveSpeed = 5f;          // 通常の移動速度
    [SerializeField] private float _jumpPower = 5f;          // ジャンプ力
    [SerializeField] private float _dashSpeed = 10f;         // ダッシュの速度

    [Header("判定")]
    [SerializeField] private float _wallCheckDistance = 1.2f;   // 壁を調べる距離
    [SerializeField] private float _groundCheckDistance = 1.1f; // 足元を調べる距離
    [SerializeField] private float _wallKickWaitTime = 0.1f;    // 壁キック後の待ち時間

    [Header("攻撃")]
    [SerializeField] PlayerAttack _attack;
    [SerializeField] float _maxResonantGauge = 100;

    [Header("スタイルチェンジ")]
    [SerializeField] PlayerStyle _style;

    [Header("HP")]
    [SerializeField]private float _maxHp = 100;
    private float _currentHp;

    [Header("熱狂値")]
    [SerializeField,Header("被弾したときの引かれる熱狂値")]private float _damageLossPoint = 200;

    [SerializeField] Transform _model;

    private PlayerController _controller;
    private int _priorityDir = 0;   // 優先する入力（-1：左 0：入力なし 1：右）
    private int _facing = 1;
    private bool _isdashing = false;

    private ResonantEnergy _resonantEnergy;
    public ResonantEnergy ResonantEnergy => _resonantEnergy;

    public float CurrentHp => _currentHp;
    public float MaxHp => _maxHp;

    private ComboCounter _comboCounter;
    public ComboCounter ComboCounter => _comboCounter;
    void Start()
    {
        GameManager.Instance.StartStage();

        // ピュアクラスはGetComponentできないので、Playerが必要なものを集めて渡す
        Rigidbody rb = GetComponent<Rigidbody>();

        // PlayerControllerを new で作る（ここでコンストラクタが呼ばれる）
        _controller = new PlayerController(
            rb, transform,
            _moveSpeed, _jumpPower, _dashSpeed,
            _wallCheckDistance, _groundCheckDistance, _wallKickWaitTime);

        _resonantEnergy = new ResonantEnergy(_maxResonantGauge);
        _attack.SetResonantEnergy(_resonantEnergy);

        _currentHp = _maxHp;

        _attack.TakePlayerInfo(transform, 1);
        _comboCounter = new(GameManager.Instance.FeverLimit,GameManager.Instance?.userData);
        _attack.SetFever(_comboCounter);
    }

    void Update()
    {
        // 壁キック後の待ち時間などを進める
        _controller.Tick(Time.deltaTime);

        // 左右入力の優先を決定
        UpdatePriorityDir();

        if (_priorityDir != 0)
        {
            _facing = _priorityDir;
            _model.localRotation = Quaternion.Euler(0, _facing > 0 ? 0 : 180, 0);
        }
        _attack.TakePlayerInfo(transform, _facing);
        _attack.UpdateAttack();

        // 移動
        if (Keyboard.current.shiftKey.isPressed)
        {
            _controller.Dash(_priorityDir);
            _isdashing = true;
        }
        else
        {
            _controller.Move(_priorityDir);
            _isdashing = false;
        }

        // スペースキーが押された瞬間にジャンプ処理をPlayerControllerに送る
        if(Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            _controller.Jump();
        }
        if(Mouse.current.leftButton.isPressed)
        {
            _attack.Charging();
        }
        if(Mouse.current.leftButton.wasReleasedThisFrame)
        {
           StartCoroutine(_attack.ChargeRelease(_isdashing,!_controller.IsGrounded()));
        }
       if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            StartCoroutine(_attack.ResonantSlash());
        }
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            StartCoroutine(_attack.SonicSlash());
        }
        if (Keyboard.current.tabKey.wasPressedThisFrame)
        {
            _style.ChangeStyle();
            StyleRates stats = _style.GetRates();
            _controller.SetSpeedRate(stats.SpeedRate);
            _attack.SetRate(stats.PowerRate,stats.AttackSpeedRate,stats.HitBoxRate);
            _comboCounter?.SetFeverRate(stats.FeverRate);
        }
    }
    void OnDrawGizmos()
    {
        if (_attack != null) _attack.OnDrawGizmos(transform.position);
    }

    /// <summary>
    /// 左右入力どちらを優先するか決める
    /// </summary>
    void UpdatePriorityDir()
    {
        // 入力を取得
        bool isLeftHeld = Keyboard.current.aKey.isPressed;
        bool isRightHeld = Keyboard.current.dKey.isPressed;

        // 前の入力を判断
        // 左入力を優先
        if (_priorityDir == -1)
        {
            // 左入力優先状態かつ、左入力が離されたら
            if (!isLeftHeld)
            {
                // 右入力が押されていれば、右優先に切り替える
                if (isRightHeld)
                {
                    _priorityDir = 1;
                }
                else
                {
                    _priorityDir = 0;
                }
            }
        }
        else if (_priorityDir == 1)
        {
            // 右入力優先かつ、右入力が離されたら
            if (!isRightHeld)
            {
                // 左入力が押されていれば、左優先に切り替える
                if (isLeftHeld)
                {
                    _priorityDir = -1;
                }
                else
                {
                    _priorityDir = 0;
                }
            }
        }
        else if (_priorityDir == 0)
        {
            // どちらかの入力があれば、それを優先入力とする
            if (isLeftHeld)
            {
                _priorityDir = -1;
            }
            else if (isRightHeld)
            {
                _priorityDir = 1;
            }
        }
    }
    public void TakeDamage(float damage)
    {
        if (_attack.IsInvincible) return;
        float takedamagerate = _style.GetRates().TakeDamageRate;
        _currentHp = Mathf.Clamp(_currentHp - damage * takedamagerate, 0, _maxHp);
        _comboCounter?.AddFever(-_damageLossPoint, "ダメージ(被弾)");
        if (_currentHp<=0)
        {
            GameManager.Instance?.ResultGame(GameResult.GameOver);
            Debug.Log("ゲームオーバー");
        }
    }
}