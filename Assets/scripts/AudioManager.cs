using UnityEngine;
using System.Collections;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    
    [Header("Audio Settings")]
    public AudioSource backgroundMusic;
    public AudioSource soundEffects;
    
    private bool isMuted = false;
    private float originalMusicVolume = 1.0f;
    private float originalEffectsVolume = 1.0f;
    
    void Awake()
    {
        // 单例模式，确保只有一个AudioManager
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // 跨场景不销毁
            
            // 初始化音频源
            if (backgroundMusic == null)
                backgroundMusic = gameObject.AddComponent<AudioSource>();
            if (soundEffects == null)
                soundEffects = gameObject.AddComponent<AudioSource>();
                
            // 保存原始音量
            originalMusicVolume = backgroundMusic.volume;
            originalEffectsVolume = soundEffects.volume;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    // 切换静音状态
    public void ToggleMute()
    {
        isMuted = !isMuted;
        
        if (isMuted)
        {
            // 静音
            backgroundMusic.volume = 0f;
            soundEffects.volume = 0f;
        }
        else
        {
            // 恢复音量
            backgroundMusic.volume = originalMusicVolume;
            soundEffects.volume = originalEffectsVolume;
        }
        
        Debug.Log(isMuted ? "已静音" : "已取消静音");
    }
    
    // 播放音效（供其他脚本调用）
    public void PlaySoundEffect(AudioClip clip)
    {
        if (!isMuted && clip != null)
        {
            soundEffects.PlayOneShot(clip);
        }
    }
    
    // 播放背景音乐
    public void PlayBackgroundMusic(AudioClip music)
    {
        if (backgroundMusic != null && music != null)
        {
            backgroundMusic.clip = music;
            backgroundMusic.loop = true;
            backgroundMusic.volume = isMuted ? 0f : originalMusicVolume;
            backgroundMusic.Play();
        }
    }
    
    // 获取当前静音状态
    public bool IsMuted()
    {
        return isMuted;
    }
}