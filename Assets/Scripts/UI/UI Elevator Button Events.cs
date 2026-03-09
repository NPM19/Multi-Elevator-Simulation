using System;
using UnityEngine;

public class UIElevatorButtonEvents : MonoBehaviour
{
    public event Action<int> OnButtonPressEvent;
    public void OnElevatorButtonPressed(int _number)
    {
        OnButtonPressEvent?.Invoke(_number);
    }
}
public class ElevatorData : EventArgs
{
    public int FloorNumber { get; private set; }

    public ElevatorData(int _number)
    {
        FloorNumber = _number;
    }
}