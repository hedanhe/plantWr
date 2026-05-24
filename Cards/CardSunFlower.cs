using UnityEngine;

public class CardSunFlower : CardBase
{
    [Header("向日葵卡牌配置")]
    public GameObject sunflowerPrefab; // 拖入向日葵预制体

    protected override void OnCardPlant(Vector2 plantPos, GridCell cell)
    {
        // 调用基类方法：标记格子为占用
        base.OnCardPlant(plantPos, cell);

        // 安全校验
        if (sunflowerPrefab == null)
        {
            Debug.LogError("向日葵预制体未赋值！");
            return;
        }
        if (cell == null)
        {
            Debug.LogError("种植的格子为空！");
            return;
        }

        // 实例化向日葵到格子的世界坐标（避免射线坐标偏移）
        GameObject sunflower = Instantiate(
            sunflowerPrefab,
            cell.transform.position, // 格子中心坐标（关键！）
            Quaternion.identity
        );

        // 可选：将向日葵设为格子的子物体，方便管理
        sunflower.transform.SetParent(cell.transform);

        Debug.Log($"向日葵成功种植在格子({cell.row},{cell.col})，坐标：{cell.transform.position}");
    }
}