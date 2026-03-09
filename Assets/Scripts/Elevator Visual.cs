using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ElevatorVisual : MonoBehaviour
{

    [SerializeField] private Sprite upSprite;
    [SerializeField] private Sprite downSprite;
    [SerializeField] private Image iconImage;

    [SerializeField] private Sprite openDoorSprite;
    [SerializeField] private Sprite closeDoorSprite;
    [SerializeField] private SpriteRenderer doorSpriteRenderer;
    [SerializeField] private TextMeshProUGUI currentFloorText;
    [SerializeField] private Elevator elevator;

    private static Dictionary<int, string> floorNumbersDisplayText = new Dictionary<int, string>
    {
        {0, "G"}, {1, "1"}, {2, "2"}, {3, "3"}, {4, "4"}
    };

    private void Start()
    {
        elevator.OnDirectionChangeEvent += UpdateIconDisplay;
        elevator.OnFloorChangeEvent += UpdateFloorNumberDisplay;
        elevator.OnElevatorReachDestinationEvent += UpdateDoorDisplay;
    }
    private void OnDestroy()
    {
        elevator.OnDirectionChangeEvent -= UpdateIconDisplay;
        elevator.OnFloorChangeEvent -= UpdateFloorNumberDisplay;
        elevator.OnElevatorReachDestinationEvent -= UpdateDoorDisplay;
    }
    private void UpdateIconDisplay(DIRECTION _direction)
    {
        iconImage.sprite = _direction == DIRECTION.UP ? upSprite : downSprite;
    }
    private void UpdateFloorNumberDisplay(int _number)
    {
        currentFloorText.text = floorNumbersDisplayText[_number];
    }
    private void UpdateDoorDisplay(ELEVATOR_STATES _elevator_state, int _floorNumber)
    {
        doorSpriteRenderer.sprite = _elevator_state == ELEVATOR_STATES.ARRIVED ? openDoorSprite : closeDoorSprite;
    }
}
