using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    // 水果类型枚举
    public enum E_FruitsType
    {
        EMPTY,
        NORMAL,
        BARRIER,
        ROW_CLEAR,
        COLUMN_CLEAR,
        RAINBOW,
        COUNT // 标记类型
    }
    
    // 序列化结构体用于Inspector配置水果预制体
    [System.Serializable]
    public struct fruitsPrefab
    {
        public E_FruitsType type;
        public GameObject prefab;
    }
    
    // 单例模式
    private static GameManager instance;
    
    public static GameManager Instance => instance;

    // 网格尺寸、填充时间、预制体等配置
    public int xColumn;
    public int yRow;
    public float fillTime;
    public GameObject gridPrefab;

    // 核心数据结构
    private Dictionary<E_FruitsType, GameObject> fruitsPrefabDict; // 水果预制体字典
    public fruitsPrefab[] fruitsPrefabs; // 水果预制体字典
    private GameFruit[,] fruits; // 二维数组存储所有水果对象

    // 要交换的两个水果
    private GameFruit pressedFruit;
    private GameFruit enteredFruit;

    // UI元素
    public Text timeText;
    public Text scoreText;
    public Button returnButton;
    private Animator timeTextAnimator;
    private float gameTime = 60f;
    public  int playerScore;
    private float currentScore;
    private float addScoreTime; // 分数渐变时间
    private bool gameOver;
    public AudioSource audioSource;

    void Awake()
    {
        // 初始化 instance，确保全局唯一访问
        instance = this;
        timeTextAnimator = timeText.GetComponent<Animator>();
    }
    void Start()
    {
        if(returnButton != null)
        {
            returnButton.onClick.AddListener(() => {
                ReturnPanel.Instance.gameObject.SetActive(true);
            });
        }
        // 将序列化的 fruitsPrefabs 数组转换为字典，方便快速查找预制体
        fruitsPrefabDict = new Dictionary<E_FruitsType, GameObject>();
        for (int i = 0; i < fruitsPrefabs.Length; i++)
        {
            if (!fruitsPrefabDict.ContainsKey(fruitsPrefabs[i].type))
            {
                fruitsPrefabDict.Add(fruitsPrefabs[i].type, fruitsPrefabs[i].prefab);
            }
        }
        
        // 创建网格对象，设置正确位置，并将它们作为 GameManager 的子对象方便管理
        for (int x = 0; x < xColumn; x++)
        {
            for (int y = 0; y < yRow; y++)
            {
                GameObject grid = Instantiate(gridPrefab, CorrectPosition(x, y), Quaternion.identity);
                grid.transform.SetParent(transform);
            }
        }

        // 初始化水果二维数组，创建初始空水果对象
        fruits = new GameFruit[xColumn, yRow];
        for (int x = 0; x < xColumn; x++)
        {
            for (int y = 0; y < yRow; y++)
            {
                CreateNewFruit(x, y, E_FruitsType.EMPTY); 
            }
        }

        Destroy(fruits[4, 4].gameObject);
        CreateNewFruit(4, 4, E_FruitsType.BARRIER);
        Destroy(fruits[3, 3].gameObject);
        CreateNewFruit(3, 3, E_FruitsType.BARRIER);
        Destroy(fruits[5, 7].gameObject);
        CreateNewFruit(5, 7, E_FruitsType.BARRIER);
        Destroy(fruits[7, 6].gameObject);
        CreateNewFruit(7, 6, E_FruitsType.BARRIER);

        StartCoroutine(AllFill());
    }
    void Update()
    {
        gameTime -= Time.deltaTime;
        if(gameTime <= 0)
        {
            gameTime = 0;
            timeTextAnimator.SetBool("IsGameOver", true);
            GameOverPanel.Instance.gameObject.SetActive(true);
            GameOverPanel.Instance.finalScore.text = playerScore.ToString();
            gameOver = true;
            audioSource.Stop();
        }
        timeText.text = gameTime.ToString("0");
        if(addScoreTime <= 0.05f)
        {
            addScoreTime += Time.deltaTime;
        }
        else
        {
            if(currentScore < playerScore)
            {
                currentScore ++;
                scoreText.text = currentScore.ToString();
                addScoreTime = 0;
            }
        }        
    }

    // 使网格居中显示的方法
    public Vector3 CorrectPosition(int x, int y)
    {
        // 实际需要实例化网格的x位置 = GameManager的x位置 - 大网格长度的一半 + 行列对应的x坐标
        // 实际需要实例化网格的y位置 = GameManager的y位置 + 大网格长度的一半 - 行列对应的y坐标(从上向下新生成)
        return new Vector3(transform.position.x - xColumn / 2f + x, transform.position.y + yRow / 2f - y);
    }

    // 根据类型创建水果的方法，初始化并存储到二维数组中
    public GameFruit CreateNewFruit(int x, int y, E_FruitsType type)
    {
        GameObject newFruit = Instantiate(fruitsPrefabDict[type], CorrectPosition(x, y), Quaternion.identity);
        newFruit.transform.SetParent(transform);

        fruits[x, y] = newFruit.GetComponent<GameFruit>();
        fruits[x, y].Init(x, y, type);
        
        return fruits[x, y];
    }

    // 协程：持续填充直到没有空位
    public IEnumerator AllFill()
    {
        bool needRefill = true; // 判断是否需要重新填充

        while(needRefill)
        {
            yield return new WaitForSeconds(fillTime);
            while(Fill())
            {
                yield return new WaitForSeconds(fillTime);
            }
            // 清除匹配水果后判断是否需要重新填充
            needRefill = ClearAllMatchedFruits();
        }
    }
    
    // 分步填充的方法
    public bool Fill()
    {
        bool filledNotFinished = false;

        // 垂直填充：从下往上遍历，处理水果下落
        for(int y = yRow - 2; y >= 0; y--)
        {
            for(int x = 0; x < xColumn; x++)
            {
                GameFruit fruit = fruits[x, y]; // 得到当前水果
                if(fruit.CanMove())
                {
                    GameFruit fruitBelow = fruits[x, y + 1]; // 得到下方的水果
                    // 垂直填充
                    if(fruitBelow.Type == E_FruitsType.EMPTY)
                    {
                        fruit.MovedComponent.Move(x, y + 1, fillTime); // 向下移动
                        fruits[x, y + 1] = fruit; // 更新水果数组
                        CreateNewFruit(x, y, E_FruitsType.EMPTY); // 在当前位置生成一个空水果
                        filledNotFinished = true; // 本次填充未完成
                    }
                    // 斜向填充
                    else
                    {
                        // -1代表左下， 0代表正下， 1代表右下
                        for(int down = -1; down <= 1; down++)
                        {
                            if(down != 0)
                            {
                                int downX = x + down; // 往左往右偏移

                                if(downX >= 0 && downX < xColumn) // 判断偏移后是否越界
                                {
                                    GameFruit downFruit = fruits[downX, y + 1]; // 得到左下方或者右下方的水果
                                    if(downFruit.Type == E_FruitsType.EMPTY)
                                    {
                                        bool canFill = true; // 用来判断垂直填充是否可以满足填充要求
                                        for(int aboveY = y; aboveY >= 0; aboveY--)
                                        {
                                            GameFruit aboveFruit = fruits[downX, aboveY]; // 得到左下方上方的水果
                                            if(aboveFruit.CanMove()) break;
                                            else if(aboveFruit.Type != E_FruitsType.EMPTY)
                                            {
                                                canFill = false;
                                                break;
                                            }
                                        }
                                        if(!canFill)
                                        {
                                            fruit.MovedComponent.Move(downX, y + 1, fillTime); // 向左下方或右下方移动
                                            fruits[downX, y + 1] = fruit; // 更新水果数组
                                            CreateNewFruit(x, y, E_FruitsType.EMPTY); // 在当前位置生成一个空水果
                                            filledNotFinished = true; // 本次填充未完成
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        // 最上行的特殊情况
        for(int x = 0; x < xColumn; x++)
        {
            GameFruit fruit = fruits[x, 0]; // 得到当前水果
            if(fruit.Type == E_FruitsType.EMPTY)
            {
                GameObject newFruit = Instantiate(fruitsPrefabDict[E_FruitsType.NORMAL], CorrectPosition(x, -1), Quaternion.identity);
                newFruit.transform.SetParent(transform);

                fruits[x, 0] = newFruit.GetComponent<GameFruit>();
                fruits[x, 0].Init(x, -1, E_FruitsType.NORMAL);
                fruits[x, 0].MovedComponent.Move(x, 0, fillTime);
                fruits[x, 0].NameComponent.SetFruitName((NameFruit.E_NameFruit)Random.Range(0, fruits[x, 0].NameComponent.NumNames));
                filledNotFinished = true; // 本次填充未完成
            }
        }

        return filledNotFinished;
    }

    // 判断两个水果是否相邻
    private bool IsFriend(GameFruit fruit1, GameFruit fruit2)
    {
        return (fruit1.X == fruit2.X && Mathf.Abs(fruit1.Y - fruit2.Y) == 1) || 
                (fruit1.Y == fruit2.Y && Mathf.Abs(fruit1.X - fruit2.X) == 1);
    }

    // 交换两个水果的方法
    private void SwapFruit(GameFruit fruit1, GameFruit fruit2)
    {
       if(fruit1.CanMove() && fruit2.CanMove())
        {
            // 先交换数组中的引用
            fruits[fruit1.X, fruit1.Y] = fruit2; 
            fruits[fruit2.X, fruit2.Y] = fruit1; 

            // 检查交换后是否有匹配
            if(MatchFruits(fruit1, fruit2.X, fruit2.Y) != null || MatchFruits(fruit2, fruit1.X, fruit1.Y) != null || (fruit1.CanName() && fruit1.Type == E_FruitsType.RAINBOW) || (fruit2.CanName() && fruit2.Type == E_FruitsType.RAINBOW))
            {
                int tempX = fruit1.X;
                int tempY = fruit1.Y;
                fruit1.MovedComponent.Move(fruit2.X, fruit2.Y, fillTime);
                fruit2.MovedComponent.Move(tempX, tempY, fillTime);
                
                if(fruit1.CanName() && fruit1.Type == E_FruitsType.RAINBOW && fruit2.CanName())
                {
                    ClearRainbow clearRainbow = fruit1.GetComponent<ClearRainbow>();
                    if(clearRainbow != null)
                    {
                        clearRainbow.RainbowName = fruit2.NameComponent.FruitName;
                    }
                    ClearFruit(fruit1.X, fruit1.Y);
                }

                if(fruit2.CanName() && fruit2.Type == E_FruitsType.RAINBOW && fruit1.CanName())
                {
                    ClearRainbow clearRainbow = fruit2.GetComponent<ClearRainbow>();
                    if(clearRainbow != null)
                    {
                        clearRainbow.RainbowName = fruit1.NameComponent.FruitName;
                    }
                    ClearFruit(fruit2.X, fruit2.Y);
                }

                ClearAllMatchedFruits();
                StartCoroutine(AllFill());
                // 交换成功后重置按下和进入的水果（防止协程导致的问题）
                pressedFruit = null;
                enteredFruit = null;
            }
            else
            {
                // 如果交换后没有匹配的水果，则恢复原位置
                fruits[fruit1.X, fruit1.Y] = fruit1;
                fruits[fruit2.X, fruit2.Y] = fruit2;
            }
        }
    }

    public void PressFruit(GameFruit fruit)
    {
        if(gameOver) return;
        pressedFruit = fruit;
    }

    public void EnterFruit(GameFruit fruit)
    {
        if(gameOver) return;
        enteredFruit = fruit;
    }

    public void ReleaseFruit()
    {
        if(gameOver) return;
        if(IsFriend(pressedFruit, enteredFruit))
        {
            SwapFruit(pressedFruit, enteredFruit);
        }
    }

    // 匹配方法
    // 参数1：要匹配的水果 参数2：要匹配的水果的新x坐标 参数3：要匹配的水果的新y坐标
    public List<GameFruit> MatchFruits(GameFruit fruit, int newX, int newY)
    {
        if(fruit.CanName())
        {
            NameFruit.E_NameFruit name = fruit.NameComponent.FruitName; // 得到水果的名字
            List<GameFruit> matchRowFruits = new List<GameFruit>(); // 用来存储横向匹配的水果
            List<GameFruit> matchColumnFruits = new List<GameFruit>(); // 用来存储纵向匹配的水果
            List<GameFruit> finishedMatchFruits = new List<GameFruit>(); // 用来存储最终匹配的水果

            // 横向匹配
            matchRowFruits.Add(fruit); 

            // i = 0代表往左 i = 1代表往右
            for(int i = 0; i <= 1; i++)
            {
                for(int xDistance = 1; xDistance < xColumn; xDistance++)
                {
                    int x = i == 0 ? newX - xDistance : newX + xDistance;
                    if(x < 0 || x >= xColumn) break;

                    if(fruits[x, newY].CanName() && fruits[x, newY].NameComponent.FruitName == name)
                    {
                        matchRowFruits.Add(fruits[x, newY]);
                    }
                    else break;
                }
            }

            // 横向匹配满足3个及以上
            if(matchRowFruits.Count >= 3)
            {
                finishedMatchFruits.AddRange(matchRowFruits);

                // L\T型匹配
                for(int i = 0; i < matchRowFruits.Count; i++)
                {
                    // 0代表上方，1代表下方
                    for(int j = 0; j <= 1; j ++)
                    {
                        for(int yDistance = 1; yDistance < yRow; yDistance++)
                        {
                            int y = j == 0 ? newY - yDistance : newY + yDistance;
                            if(y < 0 || y >= yRow) break;

                            if(fruits[matchRowFruits[i].X, y].CanName() && fruits[matchRowFruits[i].X, y].NameComponent.FruitName == name)
                            {
                                    matchColumnFruits.Add(fruits[matchRowFruits[i].X, y]);
                            }
                            else break;
                        }
                    }

                    // 纵向匹配需满足2个及以上（加上横向的1个就是3个）
                    if(matchColumnFruits.Count >= 2)
                    {
                        finishedMatchFruits.AddRange(matchColumnFruits);
                        break;
                    }
                    else matchColumnFruits.Clear();
                }
            }

            if(finishedMatchFruits.Count >= 3) return finishedMatchFruits;

            // 重置列表，进行纵向匹配
            matchRowFruits.Clear();
            matchColumnFruits.Clear();

            // 纵向匹配
            matchColumnFruits.Add(fruit); 

            // i = 0代表往上 i = 1代表往下
            for(int i = 0; i <= 1; i++)
            {
                for(int yDistance = 1; yDistance < yRow; yDistance++)
                {
                    int y = i == 0 ? newY - yDistance : newY + yDistance;
                    if(y < 0 || y >= yRow) break;

                    if(fruits[newX, y].CanName() && fruits[newX, y].NameComponent.FruitName == name)
                    {
                        matchColumnFruits.Add(fruits[newX, y]);
                    }
                    else break;
                }
            }

            if(matchColumnFruits.Count >= 3)
            {
                finishedMatchFruits.AddRange(matchColumnFruits);

                // L\T型匹配
                for(int i = 0; i < matchColumnFruits.Count; i++)
                {
                    // 0代表左，1代表右
                    for(int j = 0; j <= 1; j ++)
                    {
                        for(int xDistance = 1; xDistance < xColumn; xDistance++)
                        {
                            int x = j == 0 ? newX - xDistance : newX + xDistance;
                            if(x < 0 || x >= xColumn) break;

                            if(fruits[x, matchColumnFruits[i].Y].CanName() && fruits[x, matchColumnFruits[i].Y].NameComponent.FruitName == name)
                            {
                                    matchRowFruits.Add(fruits[x, matchColumnFruits[i].Y]);
                            }
                            else break;
                        }
                    }

                    if(matchRowFruits.Count >= 2)
                    {
                        finishedMatchFruits.AddRange(matchRowFruits);
                        break;
                    }
                    else
                    {
                        matchRowFruits.Clear();
                    }
                }
            }
            
            if(finishedMatchFruits.Count >= 3) return finishedMatchFruits;

        }
        return null;
    }

    // 清除单个水果
    public bool ClearFruit(int x, int y)
    {
        if(fruits[x, y].CanClear() && !fruits[x, y].ClearedComponent.IsClearing)
        {
            fruits[x, y].ClearedComponent.Clear(); // 执行消除动画
            CreateNewFruit(x, y, E_FruitsType.EMPTY); // 替换为空
            ClearBarrier(x, y);
            return true;
        }
        return false;
    }

    // 清除箱子的方法
    private void ClearBarrier(int x, int y) // 参数：被消除的水果的坐标
    {
        for(int friendX = x - 1; friendX <= x + 1; friendX++)
        {
            if(friendX >= 0 && friendX < xColumn && friendX != x)
            {
                if(fruits[friendX, y].Type == E_FruitsType.BARRIER && fruits[friendX, y].CanClear())
                {
                    fruits[friendX, y].ClearedComponent.Clear();
                    CreateNewFruit(friendX, y, E_FruitsType.EMPTY);
                }
            }
        }

        for(int friendY = y - 1; friendY <= y + 1; friendY++)
        {
            if(friendY >= 0 && friendY < yRow && friendY != y)
            {
                if(fruits[x, friendY].Type == E_FruitsType.BARRIER && fruits[x, friendY].CanClear())
                {
                    fruits[x, friendY].ClearedComponent.Clear();
                    CreateNewFruit(x, friendY, E_FruitsType.EMPTY);
                }
            }
        }
    }

    // 清除行的方法
    public void ClearRow(int row)
    {
        for(int x = 0; x < xColumn; x++)
        {
            ClearFruit(row, x);
        }
    }

    // 清除列的方法
    public void ClearColumn(int column)
    {
        for(int y = 0; y < yRow; y++)
        {
            ClearFruit(y, column);
        }
    }

    // 清除彩虹的方法
    public void ClearRainbow(NameFruit.E_NameFruit name)
    {
        for(int x = 0; x < xColumn; x++)
        {
            for(int y = 0; y < yRow; y++)
            {
                if(fruits[x, y].CanName() && (fruits[x, y].NameComponent.FruitName == name || name == NameFruit.E_NameFruit.ANY))
                {
                    ClearFruit(x, y);
                }
            }
        }
    }

    // 清除所有匹配的水果
    private bool ClearAllMatchedFruits()
    {
        bool needRefill = false; // 判断是否需要重新填充    
        
        for(int y = 0; y < yRow; y++)
        {
            for(int x = 0; x < xColumn; x++)
            {
                if(fruits[x, y].CanClear())
                {
                    List<GameFruit> matchList = MatchFruits(fruits[x, y], x, y);

                    if(matchList != null)
                    {
                        E_FruitsType specialType = E_FruitsType.COUNT; // 用来标记特殊水果的类型

                        GameFruit randomFruit = matchList[Random.Range(0, matchList.Count)];
                        int specialX = randomFruit.X;
                        int specialY = randomFruit.Y;
                        if(matchList.Count == 4)
                        {
                            specialType = (E_FruitsType)Random.Range((int)E_FruitsType.ROW_CLEAR, (int)E_FruitsType.COLUMN_CLEAR);
                        }
                        else if(matchList.Count >= 5)
                        {
                            specialType = E_FruitsType.RAINBOW;
                        }

                        for(int i = 0; i < matchList.Count; i++)
                        {
                            if(ClearFruit(matchList[i].X, matchList[i].Y))
                            {
                                needRefill = true;
                            }
                        }

                        if(specialType != E_FruitsType.COUNT)
                        {
                            Destroy(fruits[specialX, specialY].gameObject);
                            GameFruit newSpecialFruit = CreateNewFruit(specialX, specialY, specialType);
                            if((specialType == E_FruitsType.ROW_CLEAR || specialType == E_FruitsType.COLUMN_CLEAR) && newSpecialFruit.CanName())
                            {
                                newSpecialFruit.NameComponent.SetFruitName(randomFruit.NameComponent.FruitName);
                            }
                            else if(specialType == E_FruitsType.RAINBOW && newSpecialFruit.CanName())
                            {
                                newSpecialFruit.NameComponent.SetFruitName(NameFruit.E_NameFruit.ANY);
                            }
                        }
                    }
                }
            }
        }
        return needRefill;
    }
}
