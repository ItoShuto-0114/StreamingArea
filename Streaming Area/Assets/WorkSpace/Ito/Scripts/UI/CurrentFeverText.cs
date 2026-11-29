using TMPro;
using UnityEngine;

public class CurrentFeverText : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI _text;
    void Update()
    {
        _text.text = GameManager.Instance?.userData.CurrentFever.ToString();
    }
}
