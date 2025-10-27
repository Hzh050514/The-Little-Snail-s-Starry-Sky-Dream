using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class SceneController : MonoBehaviour
{
    [Header("Audio Settings")]
    public AudioClip fireflySound;
    public AudioClip grassSound;
    public AudioClip leafSound;
    public AudioClip crawlSound;
    
    [Header("Background Music")]
    public AudioClip homeSceneMusic;
    public AudioClip scene1Music;
    public AudioClip scene2Music;
    public AudioClip scene3Music;
    public AudioClip scene4Music;
    public AudioClip creditsSceneMusic;
    
    [Header("UI Elements")]
    public GameObject snail;
    public TextMeshProUGUI narrationText;
    public float narrationDisplayTime = 5f;

    [Header("Scene2 - 小溪设置")]
    public GameObject ginkgoLeaf;
    public string scene2Narration = "The little snail found a ginkgo leaf floating in the stream. 'This leaf can be my boat!' it thought happily.";
    public string scene2EndNarration = "The leaf carried the little snail across the stream, bringing it one step closer to the starry hill.";
    
    [Header("Scene3 - 蜗牛爬行设置")]
    public string scene3Narration = "The little snail continued its journey, climbing steadily towards the starry hill.";
    public string scene3EndNarration = "After a long climb, the little snail finally reached a resting spot. It could see the twinkling stars getting closer!";
    public float snailCrawlDuration = 4f;
    public Vector3 snailStartPosition = new Vector3(-300f, -100f, 0f);
    public Vector3 snailEndPosition = new Vector3(200f, 50f, 0f);
    public AnimationCurve crawlCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    
    [Header("蜗牛Prefab设置")]
    public GameObject snailPrefab;
    public Sprite snailSprite;
    
    [Header("动画设置")]
    public AnimationCurve movementCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    public float leafToSnailDuration = 2f;
    public float snailToLeafDuration = 1.5f;
    public float leafFloatAwayDuration = 3f;

    // 私有变量
    private bool isShowingNarration = false;
    private bool isAnimationPlaying = false;
    private AudioSource crawlAudioSource;

    void Start()
    {
        Debug.Log("🎬 SceneController Start - 当前场景: " + SceneManager.GetActiveScene().name);
        
        // 确保AudioManager存在
        EnsureAudioManagerExists();
        
        // 播放当前场景的背景音乐
        PlaySceneBackgroundMusic();
        
        // 初始化场景特定设置
        InitializeScene();
        
        // 创建爬行音效的AudioSource
        CreateCrawlAudioSource();
        
        // 场景3特殊处理 - 确保蜗牛存在
        if (SceneManager.GetActiveScene().name == "Scene3")
        {
            Debug.Log("🐌 场景3 - 强制检查蜗牛");
            StartCoroutine(DelayedSnailCheck());
        }
    }
    
    // 延迟检查蜗牛，确保所有组件已初始化
    private IEnumerator DelayedSnailCheck()
    {
        yield return new WaitForSeconds(0.5f);
        
        if (snail == null || !snail.activeInHierarchy)
        {
            Debug.Log("🔧 延迟检查: 蜗牛不存在或未激活，立即创建");
            CreateOrFindSnail();
        }
        else
        {
            Debug.Log("✅ 延迟检查: 蜗牛已存在且激活");
        }
    }
    
    // 创建专门的爬行音效AudioSource
    private void CreateCrawlAudioSource()
    {
        if (crawlAudioSource == null)
        {
            GameObject crawlSoundObj = new GameObject("CrawlAudioSource");
            crawlAudioSource = crawlSoundObj.AddComponent<AudioSource>();
            crawlAudioSource.loop = true;
            crawlAudioSource.volume = 0.3f;
            DontDestroyOnLoad(crawlSoundObj);
            Debug.Log("🔊 创建爬行音效AudioSource");
        }
    }
    
    // 确保AudioManager存在
    private void EnsureAudioManagerExists()
    {
        Debug.Log("=== 检查AudioManager ===");
        
        if (AudioManager.Instance == null)
        {
            Debug.Log("❌ AudioManager不存在，创建新实例");
            
            // 创建AudioManager对象
            GameObject audioManagerObj = new GameObject("AudioManager");
            audioManagerObj.AddComponent<AudioManager>();
            
            if (AudioManager.Instance != null)
            {
                Debug.Log("✅ AudioManager创建成功");
            }
            else
            {
                Debug.LogError("❌ AudioManager创建失败");
            }
        }
        else
        {
            Debug.Log("✅ AudioManager已存在");
        }
    }
    
    // 初始化场景特定设置
    private void InitializeScene()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        Debug.Log("🎯 初始化场景: " + currentScene);
        
        if (currentScene == "Scene2")
        {
            Debug.Log("Scene2初始化 - GinkgoLeaf: " + (ginkgoLeaf != null));
            Debug.Log("Scene2初始化 - Snail: " + (snail != null));
            
            if (ginkgoLeaf != null)
            {
                ginkgoLeaf.SetActive(true);
            }
        }
        else if (currentScene == "Scene3")
        {
            Debug.Log("Scene3初始化 - 创建或查找蜗牛");
            CreateOrFindSnail();
        }
    }
    
    // 创建或查找蜗牛
    private void CreateOrFindSnail()
    {
        Debug.Log("=== 开始创建或查找蜗牛 ===");
        
        // 首先尝试查找现有的蜗牛
        snail = GameObject.Find("Snail");
        Debug.Log("🔍 查找现有蜗牛结果: " + (snail != null ? "找到" : "未找到"));
        
        if (snail == null)
        {
            Debug.Log("🆕 未找到现有蜗牛，创建新蜗牛");
            
            // 使用预制体创建蜗牛
            if (snailPrefab != null)
            {
                snail = Instantiate(snailPrefab);
                Debug.Log("📦 使用预制体创建蜗牛: " + (snail != null ? "成功" : "失败"));
            }
            else
            {
                Debug.Log("🛠️ 没有预制体，尝试手动创建蜗牛");
                // 手动创建蜗牛对象
                snail = CreateSnailFromScratch();
                Debug.Log("🔨 手动创建蜗牛结果: " + (snail != null ? "成功" : "失败"));
            }
            
            // 设置父对象为Canvas
            GameObject canvas = GameObject.Find("Canvas");
            Debug.Log("🎨 查找Canvas结果: " + (canvas != null ? "找到" : "未找到"));
            
            if (canvas != null && snail != null)
            {
                snail.transform.SetParent(canvas.transform, false);
                Debug.Log("✅ 设置蜗牛父对象完成");
                
                // 设置RectTransform
                RectTransform rectTransform = snail.GetComponent<RectTransform>();
                if (rectTransform != null)
                {
                    rectTransform.anchoredPosition = snailStartPosition;
                    rectTransform.sizeDelta = new Vector2(100, 80);
                    Debug.Log("📐 设置RectTransform完成");
                }
            }
            else
            {
                Debug.LogError("❌ Canvas或Snail为空！");
            }
        }
        
        if (snail != null)
        {
            // 确保有Button组件
            Button snailButton = snail.GetComponent<Button>();
            if (snailButton == null)
            {
                snailButton = snail.AddComponent<Button>();
                Debug.Log("🔄 添加Button组件");
            }
            
            // 设置点击事件
            snailButton.onClick.RemoveAllListeners();
            snailButton.onClick.AddListener(OnSnailClickedScene3);
            
            // 确保蜗牛可见
            snail.SetActive(true);
            
            // 设置位置
            RectTransform rect = snail.GetComponent<RectTransform>();
            if (rect != null)
            {
                rect.anchoredPosition = snailStartPosition;
            }
            
            Debug.Log("🎉 蜗牛设置完成，位置: " + snailStartPosition);
            Debug.Log("👀 蜗牛激活状态: " + snail.activeInHierarchy);
            Debug.Log("🏠 蜗牛父对象: " + (snail.transform.parent != null ? snail.transform.parent.name : "无"));
        }
        else
        {
            Debug.LogError("❌ 蜗牛创建失败！");
        }
    }
    
    // 手动创建蜗牛对象
    private GameObject CreateSnailFromScratch()
    {
        Debug.Log("🛠️ 开始手动创建蜗牛");
        
        GameObject newSnail = new GameObject("Snail");
        
        // 添加RectTransform
        RectTransform rectTransform = newSnail.AddComponent<RectTransform>();
        rectTransform.sizeDelta = new Vector2(100, 80);
        rectTransform.anchoredPosition = snailStartPosition;
        
        // 添加Image组件
        Image image = newSnail.AddComponent<Image>();
        if (snailSprite != null)
        {
            image.sprite = snailSprite;
            Debug.Log("🖼️ 使用指定图片创建蜗牛");
        }
        else
        {
            // 创建彩色蜗牛
            image.color = Color.red; // 使用红色以便明显看到
            Debug.Log("🎨 使用红色创建蜗牛（测试用）");
        }
        
        Debug.Log("✅ 蜗牛手动创建完成");
        return newSnail;
    }
    
    // 播放场景背景音乐
    private void PlaySceneBackgroundMusic()
    {
        string currentSceneName = SceneManager.GetActiveScene().name;
        AudioClip musicToPlay = null;
        
        Debug.Log("🎵 正在为场景选择背景音乐: " + currentSceneName);
        
        switch (currentSceneName)
        {
            case "HomeScene":
                musicToPlay = homeSceneMusic;
                break;
            case "Scene1":
                musicToPlay = scene1Music;
                break;
            case "Scene2":
                musicToPlay = scene2Music;
                break;
            case "Scene3":
                musicToPlay = scene3Music;
                break;
            case "Scene4":
                musicToPlay = scene4Music;
                break;
            case "CreditsScene":
                musicToPlay = creditsSceneMusic;
                break;
        }
        
        if (musicToPlay != null)
        {
            Debug.Log("▶️ 播放背景音乐: " + musicToPlay.name);
            
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayBackgroundMusic(musicToPlay);
            }
            else
            {
                Debug.LogWarning("⚠️ AudioManager未找到，使用备用播放方式");
                AudioSource.PlayClipAtPoint(musicToPlay, Camera.main.transform.position);
            }
        }
    }
    
    // === 场景导航方法 ===
    public void OnStartButtonClick()
    {
        Debug.Log("🚀 开始冒险！跳转到第一个场景");
        LoadSceneByIndex(1);
    }
    
    public void LoadNextScene()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = currentSceneIndex + 1;
        
        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            Debug.Log($"➡️ 从场景{currentSceneIndex}跳转到场景{nextSceneIndex}");
            LoadSceneByIndex(nextSceneIndex);
        }
        else
        {
            Debug.Log("🏁 已经是最后一个场景了！");
            LoadHomeScene();
        }
    }
    
    public void LoadPreviousScene()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int previousSceneIndex = currentSceneIndex - 1;
        
        if (previousSceneIndex >= 0)
        {
            Debug.Log($"⬅️ 从场景{currentSceneIndex}跳转到场景{previousSceneIndex}");
            LoadSceneByIndex(previousSceneIndex);
        }
        else
        {
            Debug.Log("📍 已经是第一个场景了！");
            LoadSceneByIndex(SceneManager.sceneCountInBuildSettings - 1);
        }
    }
    
    public void LoadHomeScene()
    {
        Debug.Log("🏠 返回首页");
        LoadSceneByIndex(0);
    }
    
    public void LoadSceneByIndex(int sceneIndex)
    {
        if (sceneIndex >= 0 && sceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(sceneIndex);
        }
        else
        {
            Debug.LogError($"❌ 场景索引{sceneIndex}无效！");
        }
    }

    // === Scene1 - 萤火虫交互方法 ===
    public void OnFireflyClicked(int fireflyNumber)
    {
        Debug.Log($"✨ 萤火虫 {fireflyNumber} 被点击了！正在发光...");
        
        PlaySoundWithDebug(fireflySound, "萤火虫音效");
        
        GameObject firefly = GameObject.Find("Firefly" + fireflyNumber);
        if (firefly != null)
        {
            firefly.GetComponent<Image>().color = Color.yellow;
            StartCoroutine(ResetFireflyColor(firefly));
        }
    }

    private IEnumerator ResetFireflyColor(GameObject firefly)
    {
        yield return new WaitForSeconds(3f);
        
        if (firefly != null)
        {
            Image imageComponent = firefly.GetComponent<Image>();
            if (imageComponent != null)
            {
                imageComponent.color = Color.white;
            }
        }
    }

    // === Scene1 - 蜗牛点击方法 ===
    public void OnSnailClicked()
    {
        if (isShowingNarration || isAnimationPlaying) return;
        
        Debug.Log("🐌 Scene1 - 蜗牛被点击了");
        
        PlayGrassSound();
        ShowNarration("With the help of the fireflies, the little snail found its way through the grass. It said gratefully, 'Thank you, my little lanterns!' The fireflies flew around it, escorting it.");
    }

    // === Scene2 - 蜗牛点击方法 ===
    public void OnSnailClickedScene2()
    {
        if (isShowingNarration || isAnimationPlaying) return;
        
        Debug.Log("=== Scene2 蜗牛点击开始 ===");
        
        // 自动查找对象（如果未分配）
        if (snail == null)
        {
            snail = GameObject.Find("Snail");
            Debug.Log("🔍 自动查找到Snail: " + (snail != null));
        }
        
        if (ginkgoLeaf == null)
        {
            ginkgoLeaf = GameObject.Find("GinkgoLeaf");
            Debug.Log("🔍 自动查找到GinkgoLeaf: " + (ginkgoLeaf != null));
        }
        
        if (snail == null || ginkgoLeaf == null)
        {
            Debug.LogError("❌ 对象查找失败！");
            Debug.LogError("Snail: " + snail);
            Debug.LogError("GinkgoLeaf: " + ginkgoLeaf);
            return;
        }
        
        PlayGrassSound();
        ShowNarration(scene2Narration);
        StartCoroutine(LeafToSnailAnimation());
    }

    // === Scene3 - 蜗牛爬行方法 ===
    public void OnSnailClickedScene3()
    {
        if (isShowingNarration || isAnimationPlaying) return;
        
        Debug.Log("=== 🐌 Scene3 蜗牛点击开始 ===");
        
        // 确保蜗牛存在
        if (snail == null)
        {
            Debug.Log("⚠️ 蜗牛为空，立即创建");
            CreateOrFindSnail();
        }
        
        if (snail == null)
        {
            Debug.LogError("❌ 蜗牛对象创建失败！");
            return;
        }
        
        PlayGrassSound();
        ShowNarration(scene3Narration);
        StartCoroutine(SnailCrawlAnimation());
    }

    private IEnumerator SnailCrawlAnimation()
    {
        isAnimationPlaying = true;
        Debug.Log("🚀 开始蜗牛爬行动画");
        
        // 确保蜗牛在起始位置
        RectTransform snailRect = snail.GetComponent<RectTransform>();
        snailRect.anchoredPosition = snailStartPosition;
        Debug.Log("📍 设置蜗牛起始位置: " + snailStartPosition);
        
        // 播放爬行音效
        PlayCrawlSound();
        
        float elapsed = 0f;
        Vector3 startPos = snailStartPosition;
        Vector3 endPos = snailEndPosition;
        
        // 添加蜗牛爬行的摆动效果
        Vector3 originalRotation = snailRect.eulerAngles;
        
        while (elapsed < snailCrawlDuration)
        {
            float progress = elapsed / snailCrawlDuration;
            float curveValue = crawlCurve.Evaluate(progress);
            
            // 主要移动
            snailRect.anchoredPosition = Vector3.Lerp(startPos, endPos, curveValue);
            
            // 添加爬行时的轻微摆动
            float wiggle = Mathf.Sin(elapsed * 10f) * 5f;
            snailRect.eulerAngles = originalRotation + new Vector3(0, 0, wiggle);
            
            // 添加轻微的上下浮动，模拟爬行起伏
            float bounce = Mathf.Sin(elapsed * 8f) * 3f;
            snailRect.anchoredPosition += new Vector2(0, bounce);
            
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        // 恢复原始旋转
        snailRect.eulerAngles = originalRotation;
        snailRect.anchoredPosition = endPos;
        
        // 停止爬行音效
        StopCrawlSound();
        
        Debug.Log("✅ 蜗牛爬行动画完成，最终位置: " + endPos);
        
        yield return new WaitForSeconds(1f);
        
        // 显示完成旁白
        ShowNarration(scene3EndNarration);
        isAnimationPlaying = false;
    }

    // 播放爬行音效
    private void PlayCrawlSound()
    {
        if (crawlSound != null && crawlAudioSource != null)
        {
            crawlAudioSource.clip = crawlSound;
            crawlAudioSource.Play();
            Debug.Log("🔊 开始播放爬行音效");
        }
        else
        {
            Debug.LogWarning("⚠️ 爬行音效或AudioSource未设置");
        }
    }

    // 停止爬行音效
    private void StopCrawlSound()
    {
        if (crawlAudioSource != null && crawlAudioSource.isPlaying)
        {
            crawlAudioSource.Stop();
            Debug.Log("🔇 停止播放爬行音效");
        }
    }

    // === Scene2 - 银杏叶动画序列 ===
    private IEnumerator LeafToSnailAnimation()
    {
        isAnimationPlaying = true;
        Debug.Log("🍃 开始银杏叶移动动画");
        
        if (ginkgoLeaf == null || snail == null)
        {
            Debug.LogError("❌ 银杏叶或蜗牛对象未分配！");
            isAnimationPlaying = false;
            yield break;
        }
        
        // 第一步：银杏叶移动到蜗牛旁边
        Vector3 leafStartPos = ginkgoLeaf.transform.position;
        Vector3 leafTargetPos = snail.transform.position + new Vector3(100f, 0f, 0f);
        
        yield return StartCoroutine(MoveObject(ginkgoLeaf, leafStartPos, leafTargetPos, leafToSnailDuration));
        Debug.Log("✅ 银杏叶移动到蜗牛旁边完成");
        
        yield return new WaitForSeconds(1f);
        
        // 第二步：蜗牛移动到银杏叶上
        yield return StartCoroutine(SnailOntoLeafAnimation());
    }

    private IEnumerator SnailOntoLeafAnimation()
    {
        Debug.Log("🚢 开始蜗牛上船动画");
        
        Vector3 snailStartPos = snail.transform.position;
        Vector3 snailTargetPos = ginkgoLeaf.transform.position;
        
        yield return StartCoroutine(MoveObject(snail, snailStartPos, snailTargetPos, snailToLeafDuration));
        Debug.Log("✅ 蜗牛上船完成");
        
        yield return new WaitForSeconds(1f);
        
        // 第三步：银杏叶带着蜗牛漂走
        yield return StartCoroutine(LeafFloatAwayAnimation());
    }

    private IEnumerator LeafFloatAwayAnimation()
    {
        Debug.Log("🌊 开始银杏叶漂走动画");
        
        Vector3 leafStartPos = ginkgoLeaf.transform.position;
        Vector3 snailStartPos = snail.transform.position;
        Vector3 leafTargetPos = leafStartPos + new Vector3(600f, 200f, 0f);
        
        float elapsed = 0f;
        
        while (elapsed < leafFloatAwayDuration)
        {
            float progress = elapsed / leafFloatAwayDuration;
            float curveValue = movementCurve.Evaluate(progress);
            
            Vector3 currentLeafPos = Vector3.Lerp(leafStartPos, leafTargetPos, curveValue);
            Vector3 currentSnailPos = Vector3.Lerp(snailStartPos, leafTargetPos, curveValue);
            
            ginkgoLeaf.transform.position = currentLeafPos;
            snail.transform.position = currentSnailPos;
            
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        ginkgoLeaf.transform.position = leafTargetPos;
        snail.transform.position = leafTargetPos;
        
        Debug.Log("✅ 银杏叶漂走动画完成");
        
        yield return new WaitForSeconds(1f);
        
        // 显示完成旁白
        ShowNarration(scene2EndNarration);
        isAnimationPlaying = false;
    }

    // 通用移动对象协程
    private IEnumerator MoveObject(GameObject obj, Vector3 startPos, Vector3 targetPos, float duration)
    {
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            float progress = elapsed / duration;
            float curveValue = movementCurve.Evaluate(progress);
            
            obj.transform.position = Vector3.Lerp(startPos, targetPos, curveValue);
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        obj.transform.position = targetPos;
    }

    // === Scene2 - 银杏叶点击方法 ===
    public void OnGinkgoLeafClicked()
    {
        if (isAnimationPlaying) return;
        
        Debug.Log("🍃 银杏叶被点击了");
        
        PlaySoundWithDebug(leafSound, "银杏叶音效");
        StartCoroutine(LeafWiggleAnimation());
    }

    private IEnumerator LeafWiggleAnimation()
    {
        if (ginkgoLeaf != null)
        {
            RectTransform leafTransform = ginkgoLeaf.GetComponent<RectTransform>();
            Vector3 originalRotation = leafTransform.eulerAngles;
            
            leafTransform.eulerAngles = originalRotation + new Vector3(0, 0, 15f);
            yield return new WaitForSeconds(0.1f);
            
            leafTransform.eulerAngles = originalRotation + new Vector3(0, 0, -15f);
            yield return new WaitForSeconds(0.1f);
            
            leafTransform.eulerAngles = originalRotation + new Vector3(0, 0, 10f);
            yield return new WaitForSeconds(0.1f);
            
            leafTransform.eulerAngles = originalRotation + new Vector3(0, 0, -10f);
            yield return new WaitForSeconds(0.1f);
            
            leafTransform.eulerAngles = originalRotation;
        }
    }

    // === 音效播放方法 ===
    private void PlayGrassSound()
    {
        PlaySoundWithDebug(grassSound, "草丛音效");
    }

    private void PlaySoundWithDebug(AudioClip clip, string soundName)
    {
        Debug.Log($"=== 开始播放{soundName} ===");
        
        if (clip == null)
        {
            Debug.LogError($"❌ {soundName}文件未分配！");
            return;
        }
        
        if (AudioManager.Instance == null)
        {
            Debug.LogError($"❌ AudioManager.Instance 为 null！");
            TryDirectPlay(clip, soundName);
            return;
        }
        
        AudioManager.Instance.PlaySoundEffect(clip);
        Debug.Log($"✅ {soundName}播放调用完成");
    }

    private void TryDirectPlay(AudioClip clip, string soundName)
    {
        Debug.Log($"🎵 尝试直接播放{soundName}");
        
        if (clip == null) return;
        
        GameObject tempSound = new GameObject("TempSound_" + soundName);
        AudioSource audioSource = tempSound.AddComponent<AudioSource>();
        audioSource.clip = clip;
        audioSource.volume = 0.8f;
        audioSource.Play();
        
        Destroy(tempSound, clip.length + 0.1f);
    }

    // === 通用方法 ===
    private void ShowNarration(string text)
    {
        // 自动查找旁白文字对象（如果未分配）
        if (narrationText == null)
        {
            GameObject narrationObj = GameObject.Find("NarrationText");
            if (narrationObj != null)
            {
                narrationText = narrationObj.GetComponent<TextMeshProUGUI>();
                Debug.Log("🔍 自动查找到NarrationText: " + (narrationText != null));
            }
        }
        
        if (narrationText != null)
        {
            narrationText.text = text;
            narrationText.gameObject.SetActive(true);
            isShowingNarration = true;
            
            Debug.Log("💬 旁白显示: " + text);
            StartCoroutine(HideNarrationAfterDelay());
        }
        else
        {
            Debug.LogError("❌ Narration Text 未分配且自动查找失败！");
            CreateTemporaryNarration(text);
        }
    }

    private IEnumerator HideNarrationAfterDelay()
    {
        yield return new WaitForSeconds(narrationDisplayTime);

        if (narrationText != null)
        {
            narrationText.gameObject.SetActive(false);
        }
        isShowingNarration = false;
    }

    private void CreateTemporaryNarration(string text)
    {
        Debug.Log("🆕 创建临时旁白: " + text);
        
        GameObject canvas = GameObject.Find("Canvas");
        if (canvas == null) 
        {
            Debug.LogError("❌ 找不到Canvas！");
            return;
        }
        
        GameObject tempText = new GameObject("TempNarration");
        tempText.transform.SetParent(canvas.transform);
        
        TextMeshProUGUI tmp = tempText.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = 20;
        tmp.color = Color.white;
        tmp.alignment = TextAlignmentOptions.Center;
        
        RectTransform rt = tempText.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.1f, 0.7f);
        rt.anchorMax = new Vector2(0.9f, 0.9f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        
        Destroy(tempText, narrationDisplayTime);
        StartCoroutine(ResetNarrationFlag(narrationDisplayTime));
    }

    private IEnumerator ResetNarrationFlag(float delay)
    {
        yield return new WaitForSeconds(delay);
        isShowingNarration = false;
    }
    
    // === 测试方法 ===
    [ContextMenu("测试创建蜗牛")]
    public void TestCreateSnail()
    {
        Debug.Log("=== 🧪 手动测试创建蜗牛 ===");
        CreateOrFindSnail();
        
        if (snail != null)
        {
            Debug.Log("✅ 蜗牛创建成功！");
            Debug.Log("📍 位置: " + snail.transform.position);
            Debug.Log("👀 激活状态: " + snail.activeInHierarchy);
            Debug.Log("🏠 父对象: " + (snail.transform.parent != null ? snail.transform.parent.name : "无"));
        }
        else
        {
            Debug.LogError("❌ 蜗牛创建失败！");
        }
    }

    [ContextMenu("强制显示蜗牛")]
    public void ForceShowSnail()
    {
        if (snail == null)
        {
            CreateOrFindSnail();
        }
        
        if (snail != null)
        {
            snail.SetActive(true);
            RectTransform rect = snail.GetComponent<RectTransform>();
            if (rect != null)
            {
                rect.anchoredPosition = snailStartPosition;
            }
            Debug.Log("🔧 强制显示蜗牛完成");
        }
    }
    
    // === 其他场景的交互方法 ===
    public void OnDewdropClicked()
    {
        Debug.Log("💧 露珠被点击了！");
    }

    public void OnStarClicked()
    {
        Debug.Log("⭐ 星星被点击了！");
    }
  [Header("Scene4 - 山顶星星设置")]
public string scene4Narration = "After a long journey, the little snail reached the starry hill!";
public string scene4StarNarration = "The stars twinkled brightly, welcoming the brave little snail.";
public string scene4EndNarration = "The most beautiful stars are earned through the hardest journeys.";

[Header("星星设置")]
public GameObject[] stars; // 多个星星对象
public float starTwinkleInterval = 0.5f;
public float starScaleAmount = 1.3f;

[Header("场景4动画设置")]
public float snailToTopDuration = 3f;
public Vector3 scene4SnailStartPosition = new Vector3(-400f, -200f, 0f);
public Vector3 scene4SnailEndPosition = new Vector3(0f, 100f, 0f);
public AnimationCurve scene4MovementCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);  
}