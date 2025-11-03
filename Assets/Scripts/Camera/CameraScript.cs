using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraScript : MonoBehaviour
{
    public static float offsetx;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Bird.instance != null)
        {
            if (Bird.instance.isAlive)
            {
                MoveTheCamera();
            }
        }

    }
    void MoveTheCamera()
    {
        Vector3 temp = transform.position;
        temp.x = Bird.instance.GetPositionX() + offsetx;
        transform.position = temp;
    }
}
