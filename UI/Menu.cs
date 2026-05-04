using TMPro;
using UnityEngine;

public class Menu : MonoBehaviour
{
    [SerializeField] private TMP_Text titleField;
    public void SetLevel(LevelData level)
    {
        titleField.text = $"LEVEL {level.number}: {level.title}";
    }
}
