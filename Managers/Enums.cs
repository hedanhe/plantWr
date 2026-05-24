using UnityEngine;

// 卡牌状态枚举
public enum CardState
{
    Cooling,        // 冷却中
    Ready,          // 准备就绪
    WaitingSun      // 等待阳光
}

// 植物类型枚举
public enum PlantType
{
    SunFlower,      // 向日葵
    Peashooter,     // 豌豆射手
    WallNut         // 坚果墙
}

public enum PlantState
{
    Disable,        
    Enable,          
}