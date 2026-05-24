using UnityEngine;

public class Sunflower : PlantBase
{
    [Header("向日葵专属配置")]
    public float produceInterval = 10f; // 产阳光间隔（秒）
    public int sunAmount = 25;           // 每次产阳光数量
    private float produceTimer;          // 产阳光计时器

    protected override void Awake()
    {
        base.Awake(); // 调用基类初始化生命值
        costSun = 50; // 向日葵阳光消耗
        produceTimer = produceInterval; // 初始化计时器
    }

    // 重写基类的启用状态更新方法
    protected override void EnableUpdate()
    {
        // 产阳光倒计时
        produceTimer -= Time.deltaTime;
        if (produceTimer <= 0)
        {
            ProduceSun();
            produceTimer = produceInterval; // 重置计时器
        }
    }

    // 产出阳光核心逻辑
    void ProduceSun()
    {
        if (SunManager.Instance != null)
        {
            SunManager.Instance.AddSun(sunAmount);
            Debug.Log($"向日葵({transform.parent.name})产出了 {sunAmount} 阳光！当前总阳光：{SunManager.Instance.currentSun}");
        }
        else
        {
            Debug.LogError("SunManager实例不存在！");
        }
    }
}