using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClearRainbow : ClearedFruit
{
    private NameFruit.E_NameFruit rainbowName;

    public override void Clear()
    {
        base.Clear();
        GameManager.Instance.ClearRainbow(rainbowName);
    }

    public NameFruit.E_NameFruit RainbowName
    {
        get { return rainbowName; }
        set { rainbowName = value; }
    }
}
