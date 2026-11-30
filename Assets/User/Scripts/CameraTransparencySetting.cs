using UnityEngine;

public class CameraTransparencySetting : MonoBehaviour
{
    void Start()
    {
        // 获取当前物体上的Camera组件
        Camera targetCamera = GetComponent<Camera>();

        // 设置透明排序模式为自定义轴
        targetCamera.transparencySortMode = TransparencySortMode.CustomAxis;
        // 配置自定义排序轴，此处以Y轴为例
        targetCamera.transparencySortAxis = new Vector3(0.0f, 1.0f, 0.0f);
    }
}
