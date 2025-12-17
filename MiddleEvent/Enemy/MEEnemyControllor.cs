using System.Collections;
using System.Collections.Generic;
using System.Xml.Schema;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using static UnityEngine.Rendering.DebugUI;

public class MEEnemyControllor : MonoBehaviour
{
    // Start is called before the first frame update
    public  List<GameObject> EnemyOrign = new List<GameObject>();
    public List<GameObject> EnemyActive = new List<GameObject>();
    public UnityAction End;
    private EnemySpawnManager enemy;
    private int count;
    private void OnEnable()
    {

        int a = Random.Range(3, 10);
        int b = Random.Range(3, 10);
        int c = Random.Range(3, 10);
        int total = a + b + c;
        float af = ((float)a / total);
        float bf = ((float)b / total);
        float cf = ((float)c / total);
        int totalcount = Random.Range(3, 10);
        a = Mathf.FloorToInt(af* totalcount);
        b = Mathf.FloorToInt(bf* totalcount);
        c = Mathf.FloorToInt(cf*totalcount);
        Debug.Log(a);
        Debug.Log(b);
        Debug.Log(c);
        c += totalcount - a - b;
        enemy =  FindObjectOfType<EnemySpawnManager>();
        enemy.StartSpawn(a, b, c);

    }


    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
        if (enemy.ActiveEnemyCount == 0)
        { 
            gameObject.SetActive(false);
        }
    }
    private void OnDisable()
    {
        End();
        End = null;
    }


}
