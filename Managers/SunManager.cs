using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; // 必须加上，不然找不到TextMeshPro类型

public class SunManager : MonoBehaviour
{
    // 单例模式，方便其他脚本直接调用
    public static SunManager Instance;

    // 全局阳光值，设为public方便查看
    public int currentSun = 250;
    // 补上这两个变量定义
    public GameObject sunPoint;
    public TextMeshProUGUI sunText;

    private void Start()
    {
        // 找子物体赋值
        sunPoint = transform.Find("sunPoint")?.gameObject;
        if (sunText != null)
        {
            sunText.text = currentSun.ToString();

            // 强制关闭射线检测
            sunText.raycastTarget = false;
        }
    }

    private void Update()
    {
        // 这里可以添加一些测试代码，比如按键增加阳光
        if (Input.GetKeyDown(KeyCode.S))
        {
            AddSun(25); // 按S键增加25阳光
        }

        // 实时更新UI文本，加判空保护
        if (sunText != null)
        {
            sunText.text = currentSun.ToString();
        }
    }

    void Awake()
    {
        //保证整个游戏运行时，全局只有一个 SunManager 实例，避免出现多个阳光管理器导致数据混乱。
        //如果 Instance 是空的，说明这是游戏运行中第一个创建的 SunManager
        // 就把 Instance 赋值为当前脚本实例 this
        // 如果 Instance 已经有值了，说明场景里出现了第二个 SunManager
        // 直接把这个多余的物体销毁，保证全局只有一个 SunManager 存在。
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    // 消耗阳光的方法，卡牌调用这个来扣阳光
    public bool SubSun(int amount)
    {
        if (currentSun >= amount)
        {
            currentSun -= amount;
            Debug.Log($"消耗了{amount}阳光，剩余：{currentSun}");
            return true;
        }
        else
        {
            Debug.Log($"阳光不足！需要{amount}，当前只有{currentSun}");
            return false;
        }
    }

    // 增加阳光的方法（比如向日葵产出阳光时调用）
    public void AddSun(int amount)
    {
        currentSun += amount;
        Debug.Log($"获得了{amount}阳光，当前：{currentSun}");
    }

    

    
}