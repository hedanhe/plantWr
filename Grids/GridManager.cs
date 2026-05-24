using UnityEngine;

/// <summary>
/// 网格管理器：负责生成游戏中的5×9种植网格，处理格子点击与种植状态
/// </summary>
public class GridManager : MonoBehaviour
{
    [Header("Grid Settings 网格基础设置")]
    [Tooltip("网格行数（固定为5行，对应植物大战僵尸的纵向格子）")]
    public int rows = 5;
    
    [Tooltip("网格列数（固定为9列，对应植物大战僵尸的横向格子）")]
    public int cols = 9;
    
    [Tooltip("单个格子的宽度（单位：世界坐标单位），需要和草地总宽度匹配")]
    public float cellWidth = 137f;
    
    [Tooltip("单个格子的高度（单位：世界坐标单位），需要和草地总高度匹配")]
    public float cellHeight = 168f;
    
    [Tooltip("网格左下角的世界坐标，决定整个网格的起始位置")]
    public Vector2 gridOrigin = new Vector2(-758, -485);

    [Header("References 引用设置")]
    [Tooltip("格子预制体：必须带GridCell脚本和BoxCollider2D（Trigger模式）")]

    // 关键：必须加上这行，定义单例
    public static GridManager Instance;

    public GameObject gridCellPrefab;

    /// <summary>
    /// 游戏启动时自动生成网格1
    /// </summary>
    private void Awake()
    {
        // 单例初始化，必须写在Awake里
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        CreateGrid();
    }


    /// <summary>
    /// 创建5×9的种植网格，动态生成所有格子物体
    /// </summary>
    void CreateGrid()
    {
        // 第一步：销毁之前可能存在的旧格子，防止重复生成
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }

        // 第二步：双重循环生成所有格子（y是行，x是列）
        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < cols; x++)
            {
                // 计算当前格子的中心世界坐标
                // 公式：网格起点 + 格子索引×格子尺寸 + 半个格子尺寸（让格子中心对齐）
                Vector3 cellPos = new Vector3(
                    gridOrigin.x + x * cellWidth + cellWidth / 2,
                    gridOrigin.y + y * cellHeight + cellHeight / 2,
                    0 // Z轴固定为0，和2D场景对齐
                );

                Debug.Log($"生成格子({y},{x})，坐标：{cellPos}");
                // 第三步：实例化格子预制体
                if (gridCellPrefab != null)
                {
                    // 生成格子，父物体设为GridManager，方便层级管理
                    GameObject cellObj = Instantiate(gridCellPrefab, cellPos, Quaternion.identity, transform);
                    
                    // 强制重置格子缩放为1，防止预制体自带缩放导致尺寸异常
                    cellObj.transform.localScale = Vector3.one;

                    //隐藏格子的Sprite渲染，只保留碰撞体（避免挡住草地背景）
                    SpriteRenderer sr = cellObj.GetComponent<SpriteRenderer>();
                    if (sr != null)
                    {
                        sr.enabled = false;
                    }

                    // 给格子脚本赋值行列坐标，方便后续识别
                    GridCell cell = cellObj.GetComponent<GridCell>();
                    if (cell != null)
                    {
                        cell.row = y;
                        cell.col = x;
                        Debug.Log($"生成格子：行{y}，列{x}，坐标{cellPos}");
                    }

                    // 强制设置碰撞体
                    BoxCollider2D collider = cellObj.GetComponent<BoxCollider2D>();
                    if (collider != null)
                    {
                        collider.isTrigger = true;
                        //collider.size = new Vector2(cellWidth, cellHeight); //这里有个坑
                        collider.size = new Vector2(cellWidth / transform.localScale.x, cellHeight / transform.localScale.y);
                        collider.offset = Vector2.zero;
                    }
                }
                else
                {
                    // 报错提示：忘记给预制体赋值了
                    Debug.LogError("GridCell预制体未赋值！请在Inspector中拖入GridCell预制体");
                }
            }
        }
    }


    private void Update()
    {
        //if (Input.GetMouseButtonUp(0))
        //{
        //    // 修正：将鼠标坐标的z值设为相机的z轴偏移（避免坐标转换错误）
        //    Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        //    //mouseWorldPos.z = 0; // 强制z轴为0，匹配2D场景

        //    // 修正：2D射线检测用Vector2.down（或任意方向，因为只检测点）
        //    RaycastHit2D hit = Physics2D.Raycast(
        //        mouseWorldPos,
        //        Vector2.down,
        //        Mathf.Infinity,
        //        LayerMask.GetMask("Ground") // 关键：只检测格子层，避免误触其他物体
        //    );

        //    if (hit.collider != null)
        //    {
        //        GridCell clickedCell = hit.collider.GetComponent<GridCell>();
        //        if (clickedCell != null)
        //        {
        //            TryPlantAtCell(clickedCell);
        //            Debug.Log($"实际点击格子：行{clickedCell.row}，列{clickedCell.col}");
        //        }
        //    }
        //}
    }


    /// <summary>
    /// 尝试在指定格子种植植物，处理种植前的状态判断
    /// </summary>
    /// <param name="cell">被点击的格子</param>
    void TryPlantAtCell(GridCell cell)
    {
        // 判断格子是否已经被占用（种了植物）
        if (cell.isOccupied)
        {
            Debug.Log($"格子({cell.row}, {cell.col})已被占用，无法种植！");
            return;
        }

        // 这里可以对接你的卡牌系统，比如：
        Debug.Log($"格子({cell.row}, {cell.col})可种植，位置：{cell.transform.position}");
        //标记格子为已种植
        MarkCellAsOccupied(cell.row, cell.col, true);   

        //CardManager.Instance.PlantSelectedCard(cell);
        
    }


    /// <summary>
    /// 外部调用方法：标记格子为已占用/空闲（种植物/移除植物时调用）
    /// </summary>
    /// <param name="row">格子行号</param>
    /// <param name="col">格子列号</param>
    /// <param name="occupied">是否已占用</param>
    public void MarkCellAsOccupied(int row, int col, bool occupied)
    {
        // 遍历所有子物体，找到对应行列的格子
        foreach (Transform child in transform)
        {
            GridCell cell = child.GetComponent<GridCell>();
            if (cell != null && cell.row == row && cell.col == col)
            {
                // 更新格子的占用状态
                cell.isOccupied = occupied;
                Debug.Log($"格子({cell.row}, {cell.col})种植成功");
                return;
            }
        }
        Debug.LogWarning($"未找到格子({row},{col})，无法更新状态");
    }


    /// <summary>
    /// 编辑器模式下绘制绿色网格线框，方便调试对齐
    /// </summary>
    private void OnDrawGizmos()
    {
        // 设置Gizmos颜色为绿色
        Gizmos.color = Color.green;

        // 1. 绘制网格外框
        // 左下角 → 右下角
        Gizmos.DrawLine(new Vector3(gridOrigin.x, gridOrigin.y, 0), new Vector3(gridOrigin.x + cols * cellWidth, gridOrigin.y, 0));
        // 左上角 → 右上角
        Gizmos.DrawLine(new Vector3(gridOrigin.x, gridOrigin.y + rows * cellHeight, 0), new Vector3(gridOrigin.x + cols * cellWidth, gridOrigin.y + rows * cellHeight, 0));
        // 左下角 → 左上角
        Gizmos.DrawLine(new Vector3(gridOrigin.x, gridOrigin.y, 0), new Vector3(gridOrigin.x, gridOrigin.y + rows * cellHeight, 0));
        // 右下角 → 右上角
        Gizmos.DrawLine(new Vector3(gridOrigin.x + cols * cellWidth, gridOrigin.y, 0), new Vector3(gridOrigin.x + cols * cellWidth, gridOrigin.y + rows * cellHeight, 0));

        // 2. 绘制横向分隔线（行线）
        for (int y = 1; y < rows; y++)
        {
            Gizmos.DrawLine(
                new Vector3(gridOrigin.x, gridOrigin.y + y * cellHeight, 0),
                new Vector3(gridOrigin.x + cols * cellWidth, gridOrigin.y + y * cellHeight, 0)
            );
        }

        // 3. 绘制纵向分隔线（列线）
        for (int x = 1; x < cols; x++)
        {
            Gizmos.DrawLine(
                new Vector3(gridOrigin.x + x * cellWidth, gridOrigin.y, 0),
                new Vector3(gridOrigin.x + x * cellWidth, gridOrigin.y + rows * cellHeight, 0)
            );
        }
    }
}
