using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class piperotation : MonoBehaviour
{
    float speed = 5f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Moved)
            {
                float x = touch.deltaPosition.x;
                transform.Rotate(0, -x * 0.2f*Time.deltaTime, 0);
            }
        }
    }

    private void OnMouseDrag()
    {
        float horizontal = -Input.GetAxis("Mouse X")*speed;
        transform.Rotate(0,horizontal, 0);
    }
}
