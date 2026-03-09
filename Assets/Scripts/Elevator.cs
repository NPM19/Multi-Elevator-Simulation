using System;
using UnityEngine;
using Utils;

public enum ELEVATOR_STATES { IDLE, MOVING, ARRIVED }
public enum DIRECTION { UP = 1, DOWN = -1 }

public class Elevator : MonoBehaviour
{
    public event Action<DIRECTION> OnDirectionChangeEvent;
    public event Action<int> OnFloorChangeEvent;
    public event Action<ELEVATOR_STATES, int> OnElevatorReachDestinationEvent;

    public DIRECTION Elevator_Direction { get; private set; }
    public ELEVATOR_STATES Elevator_State { get; private set; }
    public int CurrentFloorNumber { get; private set; }
    public int LastItemInCurrentQueue
    {
        get
        {
            if (currentProcessingQueue != null)
            {
                return currentProcessingQueue.LastItem;
            }

            return -1;
        }
    }

    [SerializeField] private ElevatorManager elevatorManager;
    [SerializeField, Range(.01f, 10f)] private float timeToReach = 1f;
    [SerializeField, Range(1f, 3f)] private float maxWaitTime = 1f;

    private float waitTime = 0;
    private int targetFloorNumber;
    private Vector2 targetPosition;
    private Vector2 moveVelocity = Vector2.zero;

    private PriorityQueue ascendingTargetFloorsQueue;
    private PriorityQueue descendingTargetFloorsQueue;
    private PriorityQueue currentProcessingQueue;


    private void Awake()
    {
        ascendingTargetFloorsQueue = new PriorityQueue(true);
        descendingTargetFloorsQueue = new PriorityQueue(false);
        currentProcessingQueue = null;
        Elevator_State = ELEVATOR_STATES.IDLE;
        OnElevatorReachDestinationEvent?.Invoke(Elevator_State, CurrentFloorNumber);
        Elevator_Direction = DIRECTION.UP;
        transform.position = new Vector2(transform.position.x, elevatorManager.FloorYPositions[CurrentFloorNumber]);
    }
    private void Update()
    {
        switch (Elevator_State)
        {
            case ELEVATOR_STATES.MOVING:
                MoveTowardsTargetFloor();
                break;

            case ELEVATOR_STATES.ARRIVED:
                // Reached the destination target wait for set time then procced.
                if (waitTime >= maxWaitTime)
                {
                    waitTime = 0;
                    ChooseNextFloor();
                }
                else
                {
                    waitTime += Time.deltaTime;
                }
                break;

            default:
                CheckRequests();
                break;
        }
    }
    private void CheckRequests()
    {
        if (IsNewRequestQueueAvailable())
        {
            ChooseNextFloor();
        }
    }
    private bool IsNewRequestQueueAvailable()
    {
        bool l_foundRequests = false;

        if (!ascendingTargetFloorsQueue.IsEmpty)
        {
            currentProcessingQueue = ascendingTargetFloorsQueue;
            l_foundRequests = true;
        }
        else if (!descendingTargetFloorsQueue.IsEmpty)
        {
            currentProcessingQueue = descendingTargetFloorsQueue;
            l_foundRequests = true;
        }
        else
        {
            currentProcessingQueue = null;
        }

        return l_foundRequests;
    }
    private void ChooseNextFloor()
    {
        if (currentProcessingQueue != null && (!currentProcessingQueue.IsEmpty || IsNewRequestQueueAvailable()))
        {
            SetTargetFloor();
            Elevator_State = ELEVATOR_STATES.MOVING;
        }
        else
        {
            Elevator_State = ELEVATOR_STATES.IDLE;
        }
        OnElevatorReachDestinationEvent?.Invoke(Elevator_State, CurrentFloorNumber);
    }
    private void SetTargetFloor()
    {
        targetFloorNumber = currentProcessingQueue.Peek();
        float l_targetFloorPosition = elevatorManager.FloorYPositions[targetFloorNumber];
        targetPosition = new Vector2(transform.position.x, l_targetFloorPosition);
        Elevator_Direction = GetDirection();
        OnDirectionChangeEvent?.Invoke(Elevator_Direction);
    }
    private void MoveTowardsTargetFloor()
    {
        if (currentProcessingQueue.Peek() != targetFloorNumber)
        {
            SetTargetFloor();
        }

        transform.position = Vector2.SmoothDamp(transform.position, targetPosition, ref moveVelocity, timeToReach);

        TrackTravel();
    }
    private void TrackTravel()
    {
        int l_nextComingFloorNumber = Mathf.Clamp(CurrentFloorNumber + (int)Elevator_Direction, 0, elevatorManager.FloorYPositions.Count - 1);
        float l_nextComingFloorYPosition = elevatorManager.FloorYPositions[l_nextComingFloorNumber];
        float l_distanceToComingFloor = Mathf.Abs(l_nextComingFloorYPosition - transform.position.y);

        if (l_nextComingFloorNumber == targetFloorNumber)
        {
            ReachingTargetDestination(l_distanceToComingFloor);
        }
        else
        {
            UpdateElevatorCurrentFloorNumber(l_nextComingFloorNumber, l_distanceToComingFloor);
        }
    }
    private void ReachingTargetDestination(float _distanceToTargetFloor)
    {
        // running this code only when next arriving floor is target and the distance is at its closest.
        if (_distanceToTargetFloor <= .03f)
        {
            CurrentFloorNumber = targetFloorNumber;
            transform.position = targetPosition;
            currentProcessingQueue.Dequeue();
            Elevator_State = ELEVATOR_STATES.ARRIVED;

            OnElevatorReachDestinationEvent?.Invoke(Elevator_State, CurrentFloorNumber);
            OnFloorChangeEvent?.Invoke(CurrentFloorNumber);
        }
    }
    private void UpdateElevatorCurrentFloorNumber(int _nextComingFloor, float _distanceToComingFloor)
    {
        // Tracking elevators current floor number as it passes through the floors.
        if (_distanceToComingFloor < .5f)
        {
            CurrentFloorNumber = _nextComingFloor;
            OnFloorChangeEvent?.Invoke(CurrentFloorNumber);
        }
    }
    private DIRECTION GetDirection()
    {
        return currentProcessingQueue.Priority_Type == PRIORITY_TYPE.MIN ? DIRECTION.UP : DIRECTION.DOWN;
    }

    public void AssignFloorRequest(int _newFloor)
    {
        // exit the code if the new floor request is already registered.
        if (ascendingTargetFloorsQueue.Contains(_newFloor) || descendingTargetFloorsQueue.Contains(_newFloor))
            return;

        if (_newFloor > CurrentFloorNumber)
        {
            ascendingTargetFloorsQueue.Enqueue(_newFloor);
            Debug.Log($"{name} has to go to floors in Up direction: ");
            ascendingTargetFloorsQueue.ToList().Print();
        }
        else if (_newFloor < CurrentFloorNumber)
        {
            descendingTargetFloorsQueue.Enqueue(_newFloor);
            Debug.Log($"{name} has to go to floors in Down direction: ");
            descendingTargetFloorsQueue.ToList().Print();
        }
        else
        {
            // Just open the lift in place if already there.
            if (Elevator_State == ELEVATOR_STATES.IDLE)
            {
                Elevator_State = ELEVATOR_STATES.ARRIVED;
                OnElevatorReachDestinationEvent?.Invoke(Elevator_State, CurrentFloorNumber);
            }
            else if (Elevator_State == ELEVATOR_STATES.MOVING)
            {
                // adding _newFloor request to opposite Queue because the button was pressed late.
                if (currentProcessingQueue.Priority_Type == PRIORITY_TYPE.MIN)
                {
                    descendingTargetFloorsQueue.Enqueue(_newFloor);
                }
                else
                {
                    ascendingTargetFloorsQueue.Enqueue(_newFloor);
                }
            }
        }
    }
}
