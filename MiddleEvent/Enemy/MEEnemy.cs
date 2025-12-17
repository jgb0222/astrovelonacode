using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MEEnemy : MonoBehaviour
{
    private void OnDisable()
    {
        transform.parent.GetComponent<MEEnemyControllor>().EnemyActive.Remove(gameObject);
    }
}
