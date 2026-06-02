using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class camerafollow : MonoBehaviour
{
    public GameObject player;
    Vector3 offset;
    bool follow;
    // Start is called before the first frame update
    void Start()
    {
        offset = transform.position-player.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (follow)
        {
            //Vector3 pos = new Vector3(transform.position.x, player.transform.position.y + offset.y, transform.position.z);
            //transform.position = pos;
            
        }
    }

    public void followcamera()
    {
        follow = true;
    }

    public void nofollowcamera()
    {
        follow = false;
    }
}
