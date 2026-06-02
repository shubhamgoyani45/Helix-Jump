using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class home : MonoBehaviour
{
    int levelno;

    // Start is called before the first frame update
    void Start()
    {
        levelno = PlayerPrefs.GetInt("levelno",0);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void playbtnclick()
    {
        SceneManager.LoadScene("level"+(levelno+1));
    }

    public void levelsbtnclick()
    {
        SceneManager.LoadScene("levels");
    }

    public void quitbtnclick()
    {
        Application.Quit();
    }
}
