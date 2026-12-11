using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerControllerX : MonoBehaviour
{
    public float speed = 20f;
    public float rotationSpeed = 100f;
    public float horizontalSpeed = 80f;
    private float verticalInput;
    private float horizontalInput;

    void Start()
    {
    }

    void FixedUpdate()
    {
        // 获取玩家输入
        verticalInput = Input.GetAxis("Vertical");
        horizontalInput = Input.GetAxis("Horizontal");

        // 飞机持续向前飞行
        transform.Translate(Vector3.forward * speed * Time.deltaTime);

        // 上下俯仰 (W/S 或 上下箭头) - 修复方向
        transform.Rotate(Vector3.left * rotationSpeed * verticalInput * Time.deltaTime);

        // 左右转向 (A/D 或 左右箭头)
        transform.Rotate(Vector3.up * horizontalSpeed * horizontalInput * Time.deltaTime);
    }
}