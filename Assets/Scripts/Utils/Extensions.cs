using System;
using System.Collections.Generic;
using UnityEngine;


namespace Utils
{
    public static class Extensions
    {
        public static void Print<T>(this List<T> _list)
        {
            string l_listText = "[";

            foreach (var _item in _list)
            {
                l_listText += $"{_item}, ";
            }
            l_listText = l_listText.Substring(0, l_listText.Length - 2);
            
            l_listText += "]";
            Debug.Log(l_listText);
        }
    }

}
