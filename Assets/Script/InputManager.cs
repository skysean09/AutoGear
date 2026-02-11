using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;

public class InputManager : MonoBehaviour
{
    void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            GameObject hitObject = HitObject(Input.mousePosition);
            if(hitObject != null)
            {
                Gear gear = hitObject.GetComponent<Gear>();
                if(gear != null)
                {
                    gear.AddSpeed(90);
                }
            }
        }
    }

    GameObject HitObject(Vector3 mousePos)
    {
        Vector2 worldPos = Camera.main.ScreenToWorldPoint(mousePos);
        RaycastHit2D hit = Physics2D.Raycast(worldPos, Vector2.zero);
        if(hit.collider != null)
        {
            return hit.collider.gameObject;
        }
        return null;
    }
}
