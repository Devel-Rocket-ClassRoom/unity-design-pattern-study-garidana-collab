using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DesignPatterns.StatePattern
{
    public class IdleState : IState
    {

        private PlayerController player;

        // color to change player (alternately: pass in color value with constructor)
        Color meshColor = Color.white;
        public Color MeshColor { get => meshColor; set => meshColor = value; }

        // pass in any parameters you need in the constructors
        public IdleState(PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            // code that runs when we first enter the state
            //Debug.Log("Entering Idle State");
        }

        // per-frame logic, include condition to transition to a new state
        public void Execute()
        {
            if (!player.IsGrounded)
            {
                IState airborneState = player.VerticalVelocity > 0f
                    ? player.PlayerStateMachine.jumpState
                    : player.PlayerStateMachine.fallState;

                player.PlayerStateMachine.TransitionTo(airborneState);
                return;
            }

            // if we move above a minimum threshold, transition to walking
            if (player.PlayerInput.InputVector != Vector3.zero)
            {
                IState nextState = player.PlayerInput.IsSprinting
                    ? player.PlayerStateMachine.sprintState
                    : player.PlayerStateMachine.walkState;

                player.PlayerStateMachine.TransitionTo(nextState);
            }
        }

        public void Exit()
        {
            // code that runs when we exit the state
            //Debug.Log("Exiting Idle State");
        }
    }
}
