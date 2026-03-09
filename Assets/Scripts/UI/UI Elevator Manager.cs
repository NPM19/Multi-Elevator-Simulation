using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIElevatorManager : MonoBehaviour
{
    public event EventHandler<ElevatorData> OnElevatorCalledEvent;
    [SerializeField] private UIElevatorButtonEvents uIElevatorButtonEvents;
    [SerializeField] private List<Button> elevatorButtons;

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
