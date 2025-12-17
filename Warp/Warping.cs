using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum WarpMode
{ 
    InWarp , OutWarp, None
}

public class Warping : MonoBehaviour
{
    public ParticleSystem ps;
    public ParticleSystem ps2;
    ParticleSystem.EmissionModule em;
    ParticleSystem.EmissionModule em2;
    public WarpMode wp = WarpMode.None;
    float num = 0;
    public int maxnum = 300;
    public GameObject WarpObject;
    // Start is called before the first frame update
    void Start()
    {
        em = ps.emission;
        em2 = ps2.emission;
    }

    // Update is called once per frame
    void Update()
    {
        if (wp == WarpMode.InWarp)
        {
            num += Time.deltaTime* 100;
            if (num < maxnum)
            {
                em.rateOverTime = num;
                em2.rateOverTime = num;
                ps.gameObject.SetActive(true);
                ps2.gameObject.SetActive(true);
            }
            else
            {
                em.rateOverTime = maxnum;
                em2.rateOverTime = maxnum;
                num  = maxnum;
                wp = WarpMode.None;

                OreSpawner.instance.DeactivateAllOres();
                MakeMap.Instance.SelectMap.RemovePlanet();
                MakeMap.Instance.Player.transform.position = MakeMap.Instance.PlayerPos.position;
                MakeMap.Instance.SelectMap.movepos = MakeMap.Instance.SelectMap.mmovepos;
            }

        }
        else if (wp == WarpMode.OutWarp)
        {
            num -= Time.deltaTime * 100;
            if (num > 0)
            {
                em.rateOverTime = num/2;
                em2.rateOverTime = num;

            }
            else
            {
                em.rateOverTime = 0;
                em2.rateOverTime = 0;
                num = 0;
                MakeMap.Instance.SelectMap.isMoving = false;
                ps.gameObject.SetActive(false);
                ps2.gameObject.SetActive(false);
                wp = WarpMode.None;
            }

        }



    }
}
