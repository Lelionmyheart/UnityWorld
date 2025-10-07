using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class gamecontrol : MonoBehaviour
{
    public struct Hole
    {
        public int holeX;
        public float holeY;
        public bool isAppear;
        public bool isDisapear;
        public GameObject mole;
        public Time timer; 
    }
    public float appearFrequency = 0.5f;
    private bool canIncreaseMole = true;
    public Hole[] holes;
    private float intervalPosX = 2, intervalPosY = 1;
    public GameObject holeObj;
    public GameObject moleObj;
    public Timer timer;
    public GameObject restart;

    void Start()
    {
        InitMap();
        MoleAppearFrequency(appearFrequency);
        InvokeRepeating("MoleAppear", 0f, 0.5f);  
        timer.CountDown(true);
        //if(restart != null)
        //{
        //    restart.SetActive(false); 
        //}
        
    }
    //private void GameOver()
    //{
    //    if (restart != null)
    //    {
    //        restart.SetActive(true);
    //    }
    //}
    private void MoleAppearFrequency(float appearFrequency)
    {
        CancelInvoke();
        InvokeRepeating("MoleAppear", 0, appearFrequency);
    }
    private void MoleAppear()
    {
        List<int> availableHoles = new List<int>();

        for (int i = 0; i < holes.Length; i++)
        {
            if (!holes[i].isAppear)
            {
                availableHoles.Add(i);
            }
        }

        if (availableHoles.Count == 0)
        {
            Debug.Log("没有可用的地洞，跳过生成");
            return;
        }

        int randomIndex = Random.Range(0, availableHoles.Count);
        int id = availableHoles[randomIndex];
        float offsetY = 0.3f;
        holes[id].mole = Instantiate(moleObj, new Vector3(holes[id].holeX, holes[id].holeY + offsetY, 0), Quaternion.identity);

        Mole moleComponent = holes[id].mole.GetComponent<Mole>();
        if (moleComponent != null)
        {
            moleComponent.id = id;
            moleComponent.gameController = this; // 确保地鼠知道游戏控制器
        }

        holes[id].isAppear = true;
        Debug.Log("在地洞 " + id + " 生成地鼠");
    }

    public void MoleDestroyed(int id)
    {
        if (id >= 0 && id < holes.Length)
        {
            holes[id].isAppear = false;
            // 不需要手动设置为null，Destroy会处理
            Debug.Log("地洞 " + id + " 状态已清理");
        }
    }
    private void CleanHoleState()
    {
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                if (holes[i *3 +j].mole == null)
                {
                    holes[i * 3 + j].isAppear = false;
                }
            }
        }
    }
    private void InitMap()
    {
        Vector2 orignalPos = new Vector2(-2, -2);
        holes = new Hole[9];
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                int index = i * 3 + j;
                holes[index] = new Hole();
                holes[index].holeX = (int)(orignalPos.x + j * intervalPosX);
                holes[index].holeY = orignalPos.y + i * intervalPosY; 
                holes[index].isAppear = false;
                Instantiate(holeObj, new Vector3(holes[index].holeX, holes[index].holeY, 0), Quaternion.identity);
            }
        }
    }

    void Update()
    {
        CleanHoleState();
        if (Time.time < 5 && canIncreaseMole == true)
        {
            appearFrequency -= 0.3f;
            MoleAppearFrequency(appearFrequency);
            canIncreaseMole = false;
        }
        if (timer.time < 0)
        {
            GameOver();
        }
    }
    private void GameOver()
    {
        timer.CountDown(false);
        CancelInvoke();
        if (restart != null)
        {
            restart.SetActive(true);
        }
    }
}
