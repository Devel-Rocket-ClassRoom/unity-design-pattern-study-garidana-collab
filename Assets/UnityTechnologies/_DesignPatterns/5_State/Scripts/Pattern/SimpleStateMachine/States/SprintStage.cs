using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DesignPatterns.StatePattern
{
    public class SprintState : IState
    {
        // color to change player (alternately: pass in with constructor)
        private Color meshColor = Color.yellow;
        public Color MeshColor { get => meshColor; set => meshColor = value; }

        private PlayerController player;

        // pass in any parameters you need in the constructors
        public SprintState(PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            // code that runs when we first enter the state
            //Debug.Log("Entering Walk State");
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

            if (player.PlayerInput.InputVector == Vector3.zero)
            {
                player.PlayerStateMachine.TransitionTo(player.PlayerStateMachine.idleState);
                return;
            }

            if (!player.PlayerInput.IsSprinting)
            {
                player.PlayerStateMachine.TransitionTo(player.PlayerStateMachine.walkState);
            }
        }

        public void Exit()
        {
            // code that runs when we exit the state
            //Debug.Log("Exiting Walk State");
        }

    }
}
