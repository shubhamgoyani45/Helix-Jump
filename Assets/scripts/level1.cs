using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class level1 : MonoBehaviour
{
    AudioSource ad;
    public AudioClip hit, pass;
    public camerafollow cs;
    Rigidbody rb;
    bool isforce;
    int score;
    public Text scoretxt;
    int levelno;
    int maxlevel;
    // Start is called before the first frame update
    void Start()
    {
        ad = GetComponent<AudioSource>();
        maxlevel = PlayerPrefs.GetInt("mlevel", 0);
        levelno = PlayerPrefs.GetInt("levelno", 0);
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isforce)
        {
            addforce();
        }
        if (transform.position.y + 2.62f < Camera.main.transform.position.y)
        {
            Vector3 pos = Camera.main.transform.position;
            pos.y = transform.position.y + 2.62f;
            Camera.main.transform.position = pos;
        }
    }

    void addforce()
    {
        //cs.nofollowcamera();
        isforce = false;
        rb.linearVelocity = Vector3.zero;
        rb.AddForce(Vector3.up * 150f);
    }
    private void OnCollisionEnter(Collision collision)
    {
        ad.clip = hit;
        ad.Play();

        if (!isforce)
        {
            isforce = true;
        }
        if (collision.gameObject.tag == "win")
        {
            levelno++;
            PlayerPrefs.SetInt("levelno", levelno);
            if (levelno > maxlevel)
            {
                maxlevel = levelno;
                PlayerPrefs.SetInt("mlevel", maxlevel);
            }
            SceneManager.LoadScene("win");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        scoretxt.text = "Hello Up" + other.tag;
        if (other.CompareTag("score"))
        {
            ad.clip = pass;
            ad.Play();
            //cs.followcamera();
            score++;
            scoretxt.text = "Hello New = " + score;
            //scoretxt.text = score.ToString();
            Transform parentobj = other.transform.parent;
            List<GameObject> objs = new List<GameObject>();
            foreach (Transform child in parentobj)
            {
                if (!child.CompareTag("score"))
                {
                    child.GetComponent<MeshCollider>().convex = true;
                    child.GetComponent<Rigidbody>().isKinematic = false;
                    child.GetComponent<Rigidbody>().useGravity = true;

                }
                objs.Add(child.gameObject);
                //Destroy(child.gameObject,0.5f);
            }
            foreach (GameObject obj in objs)
            {
                Destroy(obj, 0.5f);
            }
        }
    }
}
