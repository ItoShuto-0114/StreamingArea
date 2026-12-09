using UnityEngine;

public class SceneButton : MonoBehaviour
{
    [SerializeField] string _sceneName;
    [SerializeField] bool _resetResult;
    public void GoScene()
    {
        if (_resetResult)
        {
            GameManager.Instance.ResetResult();
        }
        SceneController.Instance.SceneChanger(_sceneName);
    }
    public void BackScene()
    {
        SceneController.Instance.Back();
    }
}
