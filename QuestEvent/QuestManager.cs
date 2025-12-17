using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QuestManager : MonoBehaviour
{
    List<QuestTemp> Quest = new List<QuestTemp>();

    public GameObject PirateQuest;
    public void Start()
    {
        Quest.Add(new Delivery());
        Quest.Add(new Pirate());
    }
    // Start is called before the first frame update
    public QuestType MakeQuest( PlanetState state)
    {
        if ((state & PlanetState.HavQuest) != 0)
        {
            QuestTemp quest = Quest[Random.Range(0, Quest.Count)];
            
            return quest.Type;
        }
        return QuestType.None;
    }

    public QuestTemp QuestOn(QuestType quest)
    {
        QuestTemp g = FindQuest(quest);
        switch (quest)
        {
            case QuestType.Delevery:
                return new Delivery((Delivery)g);
            case QuestType.Pirate:
                return new Pirate((Pirate)g);
        }
        return new QuestTemp(g);
    }
    public QuestTemp FindQuest(QuestType quest)
    {
        foreach (QuestTemp q in Quest)
        {
            if (q.Type == quest)
            { 
                return q;
            }
        }
        return null;
    }
}
