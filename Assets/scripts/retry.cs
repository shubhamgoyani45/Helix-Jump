using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class retry : MonoBehaviour
{
    int levelno;
    // Start is called before the first frame update
    void Start()
    {
        PlayerPrefs.GetInt("levelno", 0);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void retrybtnclick()
    {
        SceneManager.LoadScene("level"+(levelno+1));
    }

    public void quitbtnclick()
    {
        Application.Quit();
    }
}
