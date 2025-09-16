using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameLogic : MonoBehaviour
{
    public GameObject scoreText;
    public GameObject winText;
    public GameObject Mario;
    public int score;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        score = Mario.GetComponent<MarioMovement>().score;
        scoreText.GetComponent<Text>().text = score.ToString();
        Debug.Log("UI score text: " + scoreText.GetComponent<Text>().text);
        Debug.Log("Score: " + score);
        
        if(!Mario.GetComponent<MarioMovement>().gameProcess)
        {
            winText.SetActive(true);
        }
    }
}