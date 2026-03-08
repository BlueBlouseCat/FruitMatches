using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameFruit : MonoBehaviour
{
    private int x;
    private int y;
	private GameManager.E_FruitsType type;
	private MovedFruit movedComponent;
	private NameFruit nameComponent;
	private ClearedFruit clearedComponent;

	private void Awake()
	{
		movedComponent = this.GetComponent<MovedFruit>();
		nameComponent = this.GetComponent<NameFruit>();
		clearedComponent = this.GetComponent<ClearedFruit>();
	}

	public void Init(int x, int y, GameManager.E_FruitsType type)
    {
        this.x = x;
        this.y = y;
        this.type = type;
    }

	public bool CanMove()
	{
		return movedComponent != null;
	}
	
	public bool CanName()
	{
		return NameComponent != null;
	}

	public bool CanClear()
	{
		return clearedComponent != null;
	}

    public int X
    {
        get{return x;}
        set{
			if(CanMove())
			{
				x = value;
			}
		}
    }

    public int Y
    {
        get{return y;}
        set{
			if(CanMove())
			{
				y = value;
			}
		}
    }

    public GameManager.E_FruitsType Type
    {
        get{return type;}
    }

	public MovedFruit MovedComponent
	{
		get{return movedComponent;}
	}

	public NameFruit NameComponent
	{
		get{return nameComponent;}
	}
	
	public ClearedFruit ClearedComponent
	{
		get{return clearedComponent;}
	}

	private void OnMouseEnter()
	{
		GameManager.Instance.EnterFruit(this);
	}
	private void OnMouseDown()
	{
		GameManager.Instance.PressFruit(this);
	}

	private void OnMouseUp()
	{
		GameManager.Instance.ReleaseFruit();
	}
}
