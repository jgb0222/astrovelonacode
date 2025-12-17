using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class QuestTemp 
{
    public UnityAction Accept;
    public UnityAction Decline;
    public int path = -1;
    public QuestType Type;
    public Reward reward = new Reward();

    public QuestTemp(QuestTemp copy)
    {
        path = copy.path;
        Type = copy.Type;
        reward = new Reward(copy.reward);
        Accept = copy.Accept;
        Decline = copy.Decline;
    }
    public QuestTemp()
    {

    }
    public virtual void QuestStart()
    {
    }
    public virtual void QuestEnd()
    {

    }
    public virtual void GetReward()
    { 
    }

}
