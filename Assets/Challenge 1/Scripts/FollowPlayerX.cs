using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowPlayerX : MonoBehaviour
{
    public GameObject plane;
    public float smoothSpeed = 5f;
    private Vector3 offset;

    void Start()
    {
        // 记录相机与飞机的初始偏移
        offset = transform.position - plane.transform.position;
    }

    void Update()
    {
        // 目标位置 = 飞机位置 + 偏移
        Vector3 targetPosition = plane.transform.position + plane.transform.TransformDirection(offset);

        // 平滑跟随
        transform.position = Vector3.Lerp(transform.position, targetPosition, smoothSpeed * Time.deltaTime);

        // 相机始终看向飞机
        transform.LookAt(plane.transform);
    }
}