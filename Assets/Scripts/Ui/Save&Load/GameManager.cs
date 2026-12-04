using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private SaveSystem _saveSystem;

    public void SaveGame() => _saveSystem.SaveGame();

    public void LoadGame() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

    public void NewGame()
    {
        _saveSystem.DeleteSave();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}