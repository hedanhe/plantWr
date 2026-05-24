using UnityEngine;

/// <summary>
/// 单个种植格子的脚本，记录格子的行列坐标和占用状态
/// </summary>
public class GridCell : MonoBehaviour
{
    [Header("格子信息")]
    [Tooltip("格子的行号（0~4）")]
    public int row;
    
    [Tooltip("格子的列号（0~8）")]
    public int col;
    
    [Tooltip("格子是否已被占用（种了植物）")]
    public bool isOccupied = false;
}