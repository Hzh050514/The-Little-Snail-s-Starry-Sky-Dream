using UnityEngine;
using UnityEngine.UI;

public class MuteButtonController : MonoBehaviour
{
    private Button muteButton;
    private Text buttonText;
    
    void Start()
    {
        muteButton = GetComponent<Button>();
        buttonText = GetComponentInChildren<Text>();
        
        // 绑定点击事件
        muteButton.onClick.AddListener(ToggleMute);
        
        // 初始化按钮状态
        UpdateButtonAppearance();
    }
    
    void ToggleMute()
    {
        // 切换静音状态
        AudioManager.Instance.ToggleMute();
        
        // 更新按钮外观
        UpdateButtonAppearance();
    }
    
    void UpdateButtonAppearance()
    {
        if (buttonText != null)
        {
            if (AudioManager.Instance.IsMuted())
            {
                buttonText.text = "🔇"; // 静音图标
                buttonText.color = Color.red; // 红色表示静音
            }
            else
            {
                buttonText.text = "🔊"; // 声音图标
                buttonText.color = Color.white; // 白色表示正常
            }
        }
    }
}