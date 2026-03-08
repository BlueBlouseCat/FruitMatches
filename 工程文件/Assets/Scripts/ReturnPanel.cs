using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ReturnPanel : MonoBehaviour
{
    private static ReturnPanel instance;
    public static ReturnPanel Instance => instance;

    public Button btnReturn;
    public Button btnSure;
    public Button btnCancel;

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
            });
        }

        if(btnSure != null)
        {
            btnSure.onClick.AddListener(() => {
                this.gameObject.SetActive(false);
                SceneManager.LoadScene("BeginScene");
            });
        }

        if(btnCancel != null)
        {
            btnCancel.onClick.AddListener(() => {
                this.gameObject.SetActive(false);
            });
        }
    }

}
