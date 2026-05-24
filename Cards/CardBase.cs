using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

//MonoBehaviour 是 Unity 引擎 中所有挂载到游戏对象
public class CardBase : MonoBehaviour,
    IPointerClickHandler,   
    IBeginDragHandler,
    IDragHandler,   
    IEndDragHandler
{
    [Header("卡牌配置")]
    //public int needSun;     //需要阳光数量
    public int needSun = 50;

    [Header("UI组件")]
    public GameObject CardLight;
    public GameObject CardGray;
    public Image CardMask;

    [Header("种植设置")]
    public LayerMask groundLayer;       // 用于射线检测的地面层     
    // 卡牌的 RectTransform 组件,作用是缓存卡牌 UI 对象的 RectTransform 组件引用，用于后续拖拽、位置重置等 UI 操作
    protected RectTransform _rect;      
    protected float _cdTimer = 2f;     // 冷却总时间
    protected float _currentCd;     // 剩余冷却时间

    protected Vector3 _originPos;       // 记录卡牌初始位置
    protected bool _isDragging;      //拖拽中
    protected RaycastHit2D _hitGround;      // 记录射线检测到的地面信息

    // 状态变量（建议用下划线开头，避免和类名冲突）
    private CardState _cardState = CardState.Cooling;

    protected virtual void Awake()
    {
        _rect = GetComponent<RectTransform>(); //获取当前卡牌游戏对象上挂载的 RectTransform 组件
        _originPos = _rect.anchoredPosition;    //记录卡牌初始的锚点位置
        _currentCd = _cdTimer;
    }

    private void Start()
    {
        // 游戏开始时直接进入冷却状态
        StartCooling();
    }

    protected virtual void Update()
    {
        // 状态机主逻辑：每帧只执行当前状态的逻辑
        switch (_cardState)
        {
            case CardState.Cooling:
                UpdateCoolingState();
                break;
            case CardState.WaitingSun:
                UpdateWaitingSunState();
                break;
            case CardState.Ready:
                UpdateReadyState();
                break;
        }
    }

    // 冷却状态逻辑
    private void UpdateCoolingState()
    {
        if (CardMask != null)
        {
            // 冷却倒计时
            _currentCd -= Time.deltaTime;
            // 更新遮罩进度：1=满遮罩，0=无遮罩
            CardMask.fillAmount = _currentCd / _cdTimer;

            // 冷却结束，切换到等待阳光状态
            if (_currentCd <= 0)
            {
                _currentCd = 0; // 防止负数
                _cardState = CardState.WaitingSun;
                Debug.Log("冷却结束！卡牌等待阳光");
                EndCooling();
            }
        }
    }

    // 等待阳光状态逻辑
    private void UpdateWaitingSunState()
    {
        // 检查阳光是否足够
        if (SunManager.Instance != null && SunManager.Instance.currentSun >= needSun)
        {
            _cardState = CardState.Ready;
            Debug.Log("阳光足够！卡牌准备就绪");
            CardReady();
        }
    }

    // 就绪状态逻辑（暂时为空，后续可以加动画等）
    private void UpdateReadyState()
    {
    }

    public void OnPointerClick(PointerEventData eventData)
    //用户在挂载该脚本的 UI 元素上完成「按下 + 抬起」的完整点击操作（鼠标左键 / 触摸屏点击）
    {
        // 拖拽中或冷却中不响应点击
        if (_isDragging || _cardState == CardState.Cooling) return;

        if (SunManager.Instance == null || SunManager.Instance.currentSun < needSun)
        {
            Debug.Log("阳光不足！");
            _cardState = CardState.WaitingSun;
            return;
        }
        Debug.Log("请拖拽卡牌到地面种植");
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        // 冷却中不能拖拽
        if (_cardState == CardState.Cooling)
        {
            eventData.dragging = false;     //强制终止 Unity UI 的拖拽流程
            return;
        }
        _isDragging = true;
    }

    public void OnDrag(PointerEventData eventData)
    //在卡牌拖拽逻辑（OnDrag）中，每帧都会调用 CheckGround 方法，通过2D 射线检测 获取鼠标位置对应的游戏物体：
    {
        // 非冷却状态才能拖拽
        if (_cardState != CardState.Cooling)
        {
            _rect.anchoredPosition += eventData.delta;  //让卡牌跟随鼠标 / 触摸点移动
            CheckGround(eventData.position);    
        }
    }

    // 拖拽结束
    public void OnEndDrag(PointerEventData eventData)
    {
        _isDragging = false;        

        // 【修改点1】：这里直接用GridManager的格子做判定
        //_hitGround 是 RaycastHit2D 类型的变量，存储了射线检测的结果；
        if (_hitGround.collider != null && CanPlant(_hitGround.collider.gameObject))
        {
            Debug.Log("准备扣减阳光：" + needSun);
            SunManager.Instance.SubSun(needSun);
            StartCooling();
            // 开始种植
            OnCardPlant(_hitGround.point, _hitGround.collider.GetComponent<GridCell>());
        }
        else
        {
            string reason = _hitGround.collider == null ? "没有检测到地面。" : "该格子已被占用。";
            Debug.Log("无法种植！" + reason);
        }

        _rect.anchoredPosition = _originPos;
        _hitGround = default;
    }

    // 2D射线检测地面
    void CheckGround(Vector2 mousePos)
    {
        // 正确转换屏幕坐标到世界坐标（Z轴补0）
        Vector3 screenPos = new Vector3(mousePos.x, mousePos.y, 0);
        Vector2 worldPos = Camera.main.ScreenToWorldPoint(mousePos);
        // 只检测Grid层，方向为0（点检测）
        LayerMask gridLayer = LayerMask.GetMask("Ground");
        //卡牌拖拽时检测鼠标位置是否命中种植网格的格子
        _hitGround = Physics2D.Raycast(worldPos, Vector2.down, 0f, gridLayer);

        Debug.Log($"【调试】射线世界坐标：{worldPos}");
        Debug.Log($"【调试】是否命中物体：{_hitGround.collider != null}");
        if (_hitGround.collider != null)
        {
            Debug.Log($"【调试】命中物体名称：{_hitGround.collider.gameObject.name}");
            Debug.Log($"【调试】命中物体Layer：{LayerMask.LayerToName(_hitGround.collider.gameObject.layer)}");
            GridCell hitCell = _hitGround.collider.GetComponent<GridCell>();
            if (hitCell != null)
            {
                Debug.Log($"【调试】命中物体row：{hitCell.row}，col：{hitCell.col}");
            }
            else
            {
                Debug.Log($"【调试】命中物体无GridCell组件，物体名称：{_hitGround.collider.gameObject.name}");
            }
        }
    }

    // 【修改点3】：重写CanPlant，对接GridCell的占用状态
    protected virtual bool CanPlant(GameObject ground)
    {
        // 先获取格子组件
        GridCell cell = ground.GetComponent<GridCell>();
        if (cell == null)
        {
            Debug.LogError("射线检测到的物体没有GridCell组件！");
            return false;
        }

        // 再判断是否被占用
        if (cell.isOccupied)
        {
            Debug.Log($"格子({cell.row},{cell.col})已被占用！");
            return false;
        }

        // 保留你原来的植物检测逻辑，双重保险
        if (ground.GetComponentInChildren<PlantBase>())
        {
            return false;
        }

        return true;
    }

    // 开始冷却
    protected void StartCooling()
    {
        _cardState = CardState.Cooling;
        _currentCd = _cdTimer;

        // 冷却中：显示灰色+遮罩，隐藏高亮
        if (CardLight != null) CardLight.SetActive(false);
        if (CardGray != null) CardGray.SetActive(true);
        if (CardMask != null)
        {
            CardMask.gameObject.SetActive(true);
            CardMask.fillAmount = 1; // 初始时遮罩满
        }
    }

    // 冷却结束（进入等待阳光状态）
    protected void EndCooling()
    {
        // 等待阳光：显示灰色+无遮罩
        if (CardLight != null) CardLight.SetActive(false);
        if (CardGray != null) CardGray.SetActive(true);
        if (CardMask != null) CardMask.gameObject.SetActive(false);
    }

    // 卡牌就绪（阳光足够）
    protected void CardReady()
    {
        // 就绪状态：显示高亮+无遮罩，隐藏灰色
        if (CardLight != null) CardLight.SetActive(true);
        if (CardGray != null) CardGray.SetActive(false);
        if (CardMask != null) CardMask.gameObject.SetActive(false);
    }

    protected virtual void OnCardPlant(Vector2 plantPos, GridCell cell)
    {
        // 基类里只标记格子为已占用
        if (cell != null)
        {
            Debug.Log($"2222222222222222");
            GridManager.Instance.MarkCellAsOccupied(cell.row, cell.col, true);
        }
    }
}