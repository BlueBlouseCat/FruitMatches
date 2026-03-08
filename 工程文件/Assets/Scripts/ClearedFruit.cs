using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ClearedFruit : MonoBehaviour
{
    public AnimationClip clearAnimation; 

    // 标记是否正在执行清除逻辑
    private bool isClearing;
    public AudioClip destoryAudio;

    protected GameFruit fruit; 

    private void Awake()
    {
        fruit = GetComponent<GameFruit>();
    }
    public virtual void Clear()
    {
        isClearing = true;
        StartCoroutine(ClearCoroutine());
    }

    private IEnumerator ClearCoroutine()
    {
        Animator animator = GetComponent<Animator>();

        if(animator != null)
        {
            animator.Play(clearAnimation.name);
            // 玩家得分+1，播放清除声音
            GameManager.Instance.playerScore += 1;
            AudioSource.PlayClipAtPoint(destoryAudio, transform.position);
            yield return new WaitForSeconds(clearAnimation.length);
            Destroy(gameObject);
        }
    }

    public bool IsClearing
    {
        get { return isClearing; }
    }
}
