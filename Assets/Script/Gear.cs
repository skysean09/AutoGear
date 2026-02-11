using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gear : MonoBehaviour
{
    public float Speed = 100f;
    public float targetAngle = 0f;
    private float currentAngle = 0f;

    void Update()
    {
        if(currentAngle < targetAngle)
        {
            float moveAngle = Speed * Time.deltaTime;

            transform.Rotate(0, 0, moveAngle);
            currentAngle += moveAngle;

            if(currentAngle >= 360)
            {
                GiveCoin(10); // 360도마다 10코인 지급
                currentAngle -= 360f;
                targetAngle -= 360f;
            }
        }
    }

    public void AddSpeed(int angle)
    {
        targetAngle += angle;
    }

    void GiveCoin(int amount)
    {
        Debug.Log("Earned " + amount + " coins!");
    }
}
