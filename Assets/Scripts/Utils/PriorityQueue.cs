using System;
using System.Collections.Generic;
using UnityEngine;

namespace Utils
{
    public enum PRIORITY_TYPE { MIN, MAX }
    public class PriorityQueue
    {
        private List<int> list;
        private readonly Comparison<int> compare;

        public int Count { get => list.Count; }
        public bool IsEmpty { get => list.Count == 0; }
        public int LastItem { get; private set; }
        public PRIORITY_TYPE Priority_Type;

        public PriorityQueue(bool _makeMinimumPriorityQueue)
        {
            list = new List<int>();
            if (_makeMinimumPriorityQueue)
            {
                compare = (a, b) => a.CompareTo(b);
                Priority_Type = PRIORITY_TYPE.MIN;
            }
            else
            {
                compare = (a, b) => b.CompareTo(a);
                Priority_Type = PRIORITY_TYPE.MAX;
            }
        }
        public void Enqueue(int _item)
        {
            list.Add(_item);

            int l_childIndex = list.Count - 1;
            while (l_childIndex > 0)
            {
                int l_parentIndex = (l_childIndex - 1) / 2;

                if (compare(list[l_childIndex], list[l_parentIndex]) < 0)
                {
                    var l_temp = list[l_childIndex];
                    list[l_childIndex] = list[l_parentIndex];
                    list[l_parentIndex] = l_temp;

                    l_childIndex = l_parentIndex;
                }
                else
                {
                    break;
                }
            }
            bool l_shouldChangeLastItem = compare(LastItem, _item) < 0;
            if (Count == 1 || l_shouldChangeLastItem)
            {
                LastItem = _item;
            }
        }
        public int Dequeue()
        {
            int l_poppedItem = list[0];
            list[0] = list[Count - 1];
            list.RemoveAt(Count - 1);

            int l_parentIndex = 0;
            while (l_parentIndex < Count)
            {
                int l_leftChildIndex = l_parentIndex * 2 + 1;
                int l_rightChildIndex = l_leftChildIndex + 1;
                int l_itemToSwapIndex = l_parentIndex;


                if (l_leftChildIndex < list.Count && compare(list[l_itemToSwapIndex], list[l_leftChildIndex]) > 0)
                {
                    l_itemToSwapIndex = l_leftChildIndex;
                }
                if (l_rightChildIndex < list.Count && compare(list[l_itemToSwapIndex], list[l_rightChildIndex]) > 0)
                {
                    l_itemToSwapIndex = l_rightChildIndex;
                }


                if (l_itemToSwapIndex == l_parentIndex)
                {
                    break;
                }

                var l_temp = list[l_parentIndex];
                list[l_parentIndex] = list[l_itemToSwapIndex];
                list[l_itemToSwapIndex] = l_temp;

                l_parentIndex = l_itemToSwapIndex;
            }

            return l_poppedItem;
        }
        public int Peek()
        {
            return list[0];
        }
        public bool Contains(int _item)
        {
            return list.Contains(_item);
        }
        public List<int> ToList()
        {
            return list;
        }
    }
}