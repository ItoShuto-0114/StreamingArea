using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
public class ResonantGauge:MonoBehaviour
{
   [SerializeField] Image _resonantGaugeImage;
    ResonantEnergy _resonantEnergy;
   
    IEnumerator Start()
    {
        var player = FindFirstObjectByType<Player>();
        while (player != null && player.ResonantEnergy == null)
        {
            yield return null;
        }
        if (player == null) yield break;
        _resonantEnergy = player.ResonantEnergy;
    }
   void Update()
    {
        if (_resonantEnergy == null) return;
        _resonantGaugeImage.fillAmount = _resonantEnergy.Ratio;
        

    }
    
}
