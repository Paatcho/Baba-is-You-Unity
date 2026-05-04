using UnityEngine;

public class LevelButton : MonoBehaviour
{
    [SerializeField] private Level level;

    public void OnPress()
    {
        GameProgress.Instance.nextLevel = level;
        GameProgress.Instance.LoadNextLevel();
    }
}
