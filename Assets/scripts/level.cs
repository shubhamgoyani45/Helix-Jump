using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class level : MonoBehaviour
{
    public Button[] allbtn;
    int maxlevel;
    public Sprite tick;
    // Start is called before the first frame update
    void Start()
    {
        maxlevel = PlayerPrefs.GetInt("mlevel", 0);
        for (int i = 0; i <= maxlevel; i++)
        {
            if (i < maxlevel)
            {
                allbtn[i].interactable = true;
                allbtn[i].GetComponent<Image>().sprite = tick;
            }
            if (i == maxlevel)
            {
                allbtn[i].interactable = true;
            }
          
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void levelbtnclick(int i)
    {
        SceneManager.LoadScene("level"+(i+1));
    }
}
