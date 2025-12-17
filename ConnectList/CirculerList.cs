
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CirculerList<T>:System.IDisposable
{
    public T Value;
    public CirculerList<T> Previous;
    public CirculerList<T> Next;
    public int Count;   
    public void AddList(T val) // 현재 노드의 뒤에 추가
    {
        CirculerList<T> com = new CirculerList<T>();
        if (Next == null)
        {
            Previous = this;
            Next = this;
            Count = 1;
            Value = val;
            return;
        }
        
        com.Previous =  Previous;   //새로 생긴 노드의 이전값에 시작 노드의 이전값추가
        com.Next = this;            //새로운 노드의 다음값에 현재 노드 추가
        com.Value = val;            // 값 추가
        com.Count = Previous.Count + 1;
        Previous.Next = com;        //기존 이전 노드의 다음 노드를 새로 만든 노드로 변경
        Previous = com;             // 이전 노드를 새로 만든 노드로 변경
    }
    public T RemoveList()
    {
        CirculerList<T> pcom = Previous.Previous;
        CirculerList<T> com = Previous;

        T temp = com.Value;
        com.Dispose();
        Previous = pcom;
        pcom.Next = this;
        return temp;


    }
    public void Dispose()
    { 
        
    }
    public int CountAll()
    {
        int num = Next.Count;
        if (num == 1)
        {
            return Count;
        }
        return Next.CountAll();

    }
}
    
