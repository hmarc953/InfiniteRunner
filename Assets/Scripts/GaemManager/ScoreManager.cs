using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SocialPlatforms.Impl;
public class ScoreManager : MonoBehaviour
{
    public TextMeshProUGUI scoreTxt;
    private float score = 0;
    public int CurrentScore => Mathf.FloorToInt(score);
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!GameManager.gameOver)
        {
            score += Time.deltaTime * 10; // Incrementa la puntuaci�n con el tiempo
            scoreTxt.text = "Score: " + CurrentScore;
        }
    }
}
