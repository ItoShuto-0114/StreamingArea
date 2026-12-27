using System.Collections;
using UnityEngine;

enum BossRange
{
    Near,
    Mid,
    Long
}

public class FirstBoss : EnemyBase
{
    [Header("‚Ç‚±‚©‚ç‹ß‹——£‚©"),SerializeField] float _nearRange = 5;
    [Header("‚Ç‚±‚©‚ç‰“‹——£‚©"),SerializeField] float _longRange = 15;
    protected override void Start()
    {
        base.Start();
    }
    IEnumerator NearAction()
    {
        yield return null;
    }
    IEnumerator MidAction()
    {
        yield return null;
    }
    IEnumerator LongAction()
    {
        yield return null;
    }
}
