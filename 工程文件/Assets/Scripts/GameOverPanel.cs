using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameOverPanel : MonoBehaviour
{
    private static GameOverPanel instance;
    public static GameOverPanel Instance => instance;

    public Button btnReturn;
    public Text finalScore;
    public Button btnPlayAgain;

    void Awake()
    {
        instance = this;
        gameObject.SetActive(false);
    }

    void Start()
    {
        if (btnReturn != null)
        {
            btnReturn.onClick.AddListener(() => {
                this.gameObject.SetActive(false);
                SceneManager.LoadScene("BeginScene");
            });
        }

        if(btnPlayAgain != null)
        {
            btnPlayAgain.onClick.AddListener(() => {
                this.gameObject.SetActive(false);
                SceneManager.LoadScene("GameScene");
            });
        }
    }

}
