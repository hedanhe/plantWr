using UnityEngine;

// 所有植物的基类，统一管理基础属性和方法
public abstract class PlantBase : MonoBehaviour
{
    [Header("植物基础设置")]
    public int maxHealth = 100;    // 最大生命值
    public int costSun = 50;       // 阳光消耗（和卡牌对应）
    public float health;           // 当前生命值
    // 植物状态（关联枚举）
    public PlantState PlantState = PlantState.Enable;

    // 初始化生命值
    protected virtual void Awake()
    {
        health = maxHealth;
    }

    // 每帧更新逻辑，由具体植物子类实现
    private void Update() {
        switch(PlantState) {
            case PlantState.Disable:
                DisableUpdate();
                break;
            case PlantState.Enable:
                EnableUpdate();
                break;
            default:
                break;
        }
    }

    // 启用状态更新（子类重写此方法实现专属逻辑）
    protected virtual void EnableUpdate() { }

    // 禁用状态更新（默认空实现）
    protected virtual void DisableUpdate() { }

    // 受到伤害
    public virtual void TakeDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            Die();
        }
    }

    // 死亡逻辑，可被子类重写
    protected virtual void Die()
    {
        // 死亡时释放格子（关键！）
        GridCell cell = GetComponentInParent<GridCell>();
        if (cell != null)
        {
            GridManager.Instance.MarkCellAsOccupied(cell.row, cell.col, false);
        }
        Destroy(gameObject);
    }
}
