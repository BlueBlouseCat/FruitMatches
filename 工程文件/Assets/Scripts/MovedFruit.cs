using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovedFruit : MonoBehaviour
{
    private GameFruit fruit;

    private IEnumerator moveCoroutine; // 这样得到其他指令的时候我们可以终止这个协程

    private void Awake()
    {
        fruit = this.GetComponent<GameFruit>();
    }

    // 开启或者结束一个协程
    public void Move(int newX, int newY, float time)
    {
        if(moveCoroutine != null)
        {
            StopCoroutine(moveCoroutine);
        }

        moveCoroutine = MoveCoroutine(newX, newY, time);
        StartCoroutine(moveCoroutine);
    }

    // 负责移动的协程
    private IEnumerator MoveCoroutine(int newX, int newY, float time)
    {
        fruit.X = newX;
        fruit.Y = newY;

        // 每一帧移动一点点
        Vector3 startPos = this.transform.position;
        Vector3 endPos = GameManager.Instance.CorrectPosition(newX, newY);

        for(float t = 0; t < time; t += Time.deltaTime)
        {
            fruit.transform.position = Vector3.Lerp(startPos, endPos, t / time);
            yield return 0; // 等待下一帧
        }

        fruit.transform.position = endPos;
    }
}
