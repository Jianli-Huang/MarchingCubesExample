using UnityEngine;

public class SimpleCameraControl : MonoBehaviour
{
    [Header("移动设置")]
    public float moveSpeed = 10f;
    public float sprintMultiplier = 3f;
    public float verticalMoveSpeed = 7f;
    public float moveSmoothness = 5f;
    
    [Header("旋转设置")]
    public float rotationSpeed = 3f;
    public float maxVerticalAngle = 89f;
    public float rotationSmoothness = 8f;
    
    [Header("缩放设置")]
    public float zoomSpeed = 10f;
    public float zoomSmoothness = 10f;
    
    // 目标值和当前值
    private Vector3 _targetPosition;
    private Quaternion _targetRotation;
    private Vector3 _moveVelocity = Vector3.zero;
    
    // 旋转状态
    private float _rotationX = 0f;
    private float _rotationY = 0f;
    private bool _isRotating = false;

    void Start()
    {
        // 初始化目标位置和旋转
        _targetPosition = transform.position;
        _targetRotation = transform.rotation;
        
        // 获取初始旋转角度
        Vector3 angles = transform.eulerAngles;
        _rotationY = angles.y;
        _rotationX = angles.x;
    }

    void Update()
    {
        HandleRotationInput();
        HandleMovementInput();
        HandleZoomInput();
    }

    void LateUpdate()
    {
        // 应用平滑移动
        transform.position = Vector3.SmoothDamp(
            transform.position, 
            _targetPosition, 
            ref _moveVelocity, 
            moveSmoothness * Time.deltaTime
        );
        
        // 应用平滑旋转
        transform.rotation = Quaternion.Slerp(
            transform.rotation, 
            _targetRotation, 
            rotationSmoothness * Time.deltaTime
        );
    }

    private void HandleRotationInput()
    {
        // 鼠标右键按下时开始旋转
        if (Input.GetMouseButtonDown(1))
        {
            _isRotating = true;
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }
        
        // 鼠标右键释放时停止旋转
        if (Input.GetMouseButtonUp(1))
        {
            _isRotating = false;
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
        
        if (_isRotating)
        {
            // 获取鼠标移动
            _rotationY += Input.GetAxis("Mouse X") * rotationSpeed;
            _rotationX -= Input.GetAxis("Mouse Y") * rotationSpeed;
            
            // 限制垂直旋转角度
            _rotationX = Mathf.Clamp(_rotationX, -maxVerticalAngle, maxVerticalAngle);
            
            // 更新目标旋转
            _targetRotation = Quaternion.Euler(_rotationX, _rotationY, 0);
        }
    }

    private void HandleMovementInput()
    {
        // 计算移动方向（基于当前朝向）
        Vector3 move = Vector3.zero;
        
        // 前后移动 (W/S)
        if (Input.GetKey(KeyCode.W)) move += transform.forward;
        if (Input.GetKey(KeyCode.S)) move -= transform.forward;
        
        // 左右移动 (A/D)
        if (Input.GetKey(KeyCode.D)) move += transform.right;
        if (Input.GetKey(KeyCode.A)) move -= transform.right;
        
        // 垂直移动 (Q/E或空格/左Ctrl)
        if (Input.GetKey(KeyCode.E) || Input.GetKey(KeyCode.Space)) move += Vector3.up;
        if (Input.GetKey(KeyCode.Q) || Input.GetKey(KeyCode.LeftControl)) move -= Vector3.up;
        
        // 归一化方向向量
        if (move.magnitude > 0)
        {
            move.Normalize();
            
            // // 冲刺功能 (Shift)
            float speedMultiplier = Input.GetKey(KeyCode.LeftShift) ? sprintMultiplier : 1f;
            // float currentMoveSpeed = moveSpeed * speedMultiplier;
            //
            // // 计算实际移动量
            // Vector3 horizontalMove = new Vector3(move.x, 0, move.z) * currentMoveSpeed * Time.deltaTime;
            // Vector3 verticalMove = new Vector3(0, move.y, 0) * verticalMoveSpeed * Time.deltaTime;
            //
            // // 更新目标位置
            // _targetPosition += horizontalMove + verticalMove;
            _targetPosition += move * 0.01f * speedMultiplier;
        }
    }

    private void HandleZoomInput()
    {
        // 鼠标滚轮缩放
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.01f)
        {
            // 直接沿视线方向移动相机
            Vector3 zoomMovement = transform.forward * scroll * zoomSpeed;
            
            // 使用插值实现平滑缩放
            _targetPosition = Vector3.Lerp(
                _targetPosition, 
                _targetPosition + zoomMovement, 
                zoomSmoothness * Time.deltaTime
            );
        }
    }
    
    // // 可选：在Inspector中显示调试信息
    // void OnGUI()
    // {
    //     GUIStyle style = new GUIStyle();
    //     style.fontSize = 20;
    //     style.normal.textColor = Color.white;
    //     
    //     GUI.Label(new Rect(10, 10, 500, 30), "自由视角相机控制器", style);
    //     GUI.Label(new Rect(10, 40, 500, 30), "移动: WASD | 垂直: Q/E/Space/Ctrl | 旋转: 按住鼠标右键", style);
    //     GUI.Label(new Rect(10, 70, 500, 30), "加速: Shift | 缩放: 鼠标滚轮", style);
    //     GUI.Label(new Rect(10, 100, 500, 30), $"位置: {transform.position.ToString("F2")}", style);
    //     GUI.Label(new Rect(10, 130, 500, 30), $"旋转: {transform.eulerAngles.ToString("F1")}", style);
    // }
}