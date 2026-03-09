using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UIElevatorManager : MonoBehaviour
{
    public event EventHandler<ElevatorData> OnElevatorCalledEvent;   
    [SerializeField] private UIElevatorButtonEvents uIElevatorButtonEvents;

    private void Awake()
    {
        uIElevatorButtonEvents.OnButtonPressEvent += OnElevatorCalled;
    }
    private void OnDestroy()
    {
        uIElevatorButtonEvents.OnButtonPressEvent -= OnElevatorCalled;
    }

    void OnElevatorCalled(int _number)
    {
        OnElevatorCalledEvent?.Invoke(this, new ElevatorData(_number));
    }
}
