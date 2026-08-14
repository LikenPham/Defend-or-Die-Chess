using UnityEngine;
using UnityEngine.SceneManagement; // Bắt buộc phải có dòng này để chuyển Scene

public class MainMenuManager : MonoBehaviour
{
    // Nhập đúng tên Scene bàn cờ của bạn vào đây (Ví dụ: "Dai" hoặc "Quan")
    public string gameSceneName = "Dai";

    public void PlaySingGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }
    public void PlayOnlGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void OpenOptions()
    {
        Debug.Log("Đã bấm nút Options!");
        // Sau này làm bảng Option thì bạn viết lệnh bật/tắt Panel ở đây
    }

    public void ExitGame()
    {
        Debug.Log("Đã thoát game!");
        Application.Quit();
    }
}