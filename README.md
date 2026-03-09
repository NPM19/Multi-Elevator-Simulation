# Multi Elevator Simulation

Naming convetions used by me :-
======================================================
- camelCase -> private member variables
- PascalCase -> public variables/properties/Functions
- l_camelCase -> local variables
- _camelCase -> function parameters/arguments
- snake_case -> enums/constants
======================================================

Inside The Project :- 
----------------------
- The elevator system is built operate and respond to just single button clicks per floor.
- Only 1 elevator is assigned the target floor destination based on request.
- The floor to assign a certain elevator is determined by the least travel cost (distance between elevator and that floor + penalty).
- 2 Priority Queues are used to keep track of requests that are above and below the elevator's current floor number.
- Elevator code is structured around state based system {IDLE, ARRIVED, MOVING}.
- Elevator Manager gets the button click information, then it decides which elevator is best serve that request and assign the floor    request to that elevator.
