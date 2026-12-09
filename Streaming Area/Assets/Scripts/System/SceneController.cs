using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneController : Singleton<SceneController>
{
    [SerializeField]Image _fadeImage;
    string _backScene;
    public void SceneChanger(string name)
    {
        //StartCoroutine(Fade(true ,1f));
        SceneManager.LoadScene(name);
        _backScene = SceneManager.GetActiveScene().name;
    }
    public void Back()
    {
        if (string.IsNullOrEmpty(_backScene)) return;
        SceneChanger(_backScene);
    }
    public IEnumerator Fade(bool toBlack,float duration)
    {
        if (toBlack) { _fadeImage.enabled = true; }
        float timer = 0;
        float alpha;
        while(timer<duration)
        {
            alpha = Mathf.Lerp(0, 1, timer / duration);
            Color color = new();
            color.a = toBlack?alpha:1-alpha;
            timer +=  Time.deltaTime;
            _fadeImage.color = color;
            yield return null;
        }
        Color color2 = new();
        color2.a = toBlack ? 1f : 0f;
        _fadeImage.color = color2;
        if (!toBlack) { _fadeImage.enabled = false; }
    }
    
}
