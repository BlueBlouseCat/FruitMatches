using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NameFruit : MonoBehaviour
{
    public enum E_NameFruit
    {
        APPLE,
        BANANAS,
        CHERRIES,
        KIWI,
        MELON,
        ORANGE,
        PINEAPPLE,
        STRAWBETTY,
        ANY
    }

    [System.Serializable]
    public struct FruitSprite
    {
        public E_NameFruit fruitName;
        public Sprite fruitSprite;
    }
    
    public FruitSprite[] fruitSprites;
    private Dictionary<E_NameFruit, Sprite> nameFruitDict;
    
    private SpriteRenderer spriteRenderer;

    // 得到随机水果种类的上限值的方法
    public int NumNames
    {
        get { return fruitSprites.Length; }
    }
    
    private E_NameFruit fruitName;

    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        nameFruitDict = new Dictionary<E_NameFruit, Sprite>();

        for (int i = 0; i < fruitSprites.Length; i++)
        {
            if (!nameFruitDict.ContainsKey(fruitSprites[i].fruitName))
            {
                nameFruitDict.Add(fruitSprites[i].fruitName, fruitSprites[i].fruitSprite);
            }
        }
    }

    public E_NameFruit FruitName
    {
        get { return fruitName; }
        set { SetFruitName(value); }
    }

    public void SetFruitName(E_NameFruit newName)
    {
        fruitName = newName;
        if (nameFruitDict.ContainsKey(newName))
        {
            spriteRenderer.sprite = nameFruitDict[newName];
        }
    }
}