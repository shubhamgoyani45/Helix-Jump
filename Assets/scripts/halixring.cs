using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class halixring : MonoBehaviour
{
    public Material[] allmaterls;
    public string[] allstr;
    List<int> s = new List<int>();
    List<Transform> allpart = new List<Transform>();
    // Start is called before the first frame update
    void Start()
    {
        genratering();
    }

    void genratering()
    {
        foreach (Transform child in transform)
        {
            int r = Random.Range(0,3);
            child.tag = allstr[r];
            s.Add(r);
            if (r == 2)
            {
                child.localPosition = new Vector3(0,-0.2f,0);
                child.GetComponent<MeshRenderer>().enabled = false;
                child.GetComponent<MeshCollider>().convex = true;
                child.GetComponent<MeshCollider>().isTrigger = true;
                allpart.Add(child);
            }
            else
            {
                child.GetComponent<MeshRenderer>().material = allmaterls[r];
                Rigidbody rb = child.AddComponent<Rigidbody>();
                rb.isKinematic = true;
                rb.useGravity = false;
                allpart.Add(child);
            }
        }

        if(!s.Contains(2))
        {
            int random = Random.Range(0,s.Count);
            allpart[random].tag = allstr[2];
            allpart[random].localPosition = new Vector3(0, -0.2f, 0);
            allpart[random].GetComponent<MeshRenderer>().enabled = false;
            allpart[random].GetComponent<MeshCollider>().convex = true;
            allpart[random].GetComponent<MeshCollider>().isTrigger = true;
        }

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
