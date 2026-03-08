using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClearLineFruit : ClearedFruit
{
    public bool isRowClear;

    public override void Clear()
    {
        base.Clear();
        if(isRowClear)
        {
            GameManager.Instance.ClearRow(fruit.X);
        }
        else
        {
            GameManager.Instance.ClearColumn(fruit.Y);
        }
    }
}
