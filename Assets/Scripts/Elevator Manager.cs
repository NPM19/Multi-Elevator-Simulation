using System;
using System.Collections.Generic;
using UnityEngine;

public class ElevatorManager : MonoBehaviour
{
    public List<float> FloorYPositions { get => floorYPositions; }

    [SerializeField] private List<float> floorYPositions;
    [SerializeField] private Elevator[] elevators;
    [SerializeField] private UIElevatorManager uIElevatorManager;

    private Dictionary<int, int> floorNumberRequeusts;

    private void Awake()
    {
        uIElevatorManager.OnElevatorCalledEvent += OnElevatorButtonPressHandler;
        floorNumberRequeusts = new Dictionary<int, int>();
    }
    private void Start()
    {
        foreach (Elevator e in elevators)
        {
            e.OnElevatorReachDestinationEvent += OnDestinationReached;
        }
    }
    private void OnDestroy()
    {
        uIElevatorManager.OnElevatorCalledEvent -= OnElevatorButtonPressHandler;
        foreach (Elevator e in elevators)
        {
            e.OnElevatorReachDestinationEvent -= OnDestinationReached;
        }
    }

    private void OnElevatorButtonPressHandler(object _sender, ElevatorData _e)
    {
        int l_targetFloorNumber = _e.FloorNumber;

        if (!floorNumberRequeusts.ContainsKey(l_targetFloorNumber))
        {
            int l_choseElevatorNumber = ChooseBestElevator(l_targetFloorNumber);

            floorNumberRequeusts[l_targetFloorNumber] = l_choseElevatorNumber;

            elevators[l_choseElevatorNumber].AssignFloorRequest(l_targetFloorNumber);
        }
        else
        {
            Debug.Log($"Elevator {floorNumberRequeusts[l_targetFloorNumber]} already assigned to Floor -> {l_targetFloorNumber}");
        }
    }
    private int ChooseBestElevator(int _toTargetFloorNumber)
    {
        int l_minCostToTravel = int.MaxValue;
        int l_chosenElevatorNumber = -1;

        for (int i = 0; i < elevators.Length; ++i)
        {
            Elevator l_elevator = elevators[i];
            int l_targetYDisplacementToElevator = _toTargetFloorNumber - l_elevator.CurrentFloorNumber;
            DIRECTION l_target_direction;

            if (l_targetYDisplacementToElevator * (int)l_elevator.Elevator_Direction > 0)
            {
                // this means target floor is 'IN' the path of elevator's current route. 
                l_target_direction = l_elevator.Elevator_Direction;
            }
            else
            {
                // this means target floor is 'NOT' in the path of elevator's current route. 
                l_target_direction = (l_elevator.Elevator_Direction == DIRECTION.UP) ? DIRECTION.DOWN : DIRECTION.UP;
            }

            int l_penaltyCost;

            if (l_elevator.Elevator_State == ELEVATOR_STATES.IDLE || l_elevator.Elevator_Direction == l_target_direction)
            {
                l_penaltyCost = 0;
            }
            else
            {
                // if Current elevator travel route is not in same direction as new target floor, the penalty cost of it is 2 x distance to last destination in current queue. 
                l_penaltyCost = 2 * Mathf.Abs(l_elevator.LastItemInCurrentQueue - l_elevator.CurrentFloorNumber);
            }

            int l_distanceToTarget = Mathf.Abs(_toTargetFloorNumber - l_elevator.CurrentFloorNumber);
            int l_currentElevatorCostToTravel = l_distanceToTarget + l_penaltyCost;

            if (l_currentElevatorCostToTravel < l_minCostToTravel)
            {
                // Elevator with the least Travel Cost is chosen for this target floor.
                l_minCostToTravel = l_currentElevatorCostToTravel;
                l_chosenElevatorNumber = i;
            }
        }

        return l_chosenElevatorNumber;
    }
    private void OnDestinationReached(ELEVATOR_STATES _elevator_state, int _floorNumber)
    {
        if (floorNumberRequeusts.ContainsKey(_floorNumber))
        {
            Debug.Log($"Elevator {floorNumberRequeusts[_floorNumber]} has served Floor {_floorNumber}");
            floorNumberRequeusts.Remove(_floorNumber);
        }
    }
}
