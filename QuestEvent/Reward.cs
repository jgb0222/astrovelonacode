
using System.Collections.Generic;
using System.Linq;

public class Reward
{
    public List<(Item, int )> RewardList = new List<(Item, int)>();
    public Reward()
    { }
    public Reward(Reward copy)
    {
        RewardList = copy.RewardList.ToList();
    }
    public void AddNums(Item type, int count)
    {
        RewardList.Add((type, count));
    }
}