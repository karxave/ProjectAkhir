using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChaseState : BaseState
{
    public void EnterState(Enemy enemy)
    {
        Debug.Log("Start Chasing");
        enemy.agent.isStopped = false;

        //    enemy.EnemyAnimator.SetTrigger("ChaseStateParameter");
    }

    public void UpdateState(Enemy enemy)
    {

        if (enemy.player == null) return;

        float distanceToPlayer = Vector3.Distance(enemy.transform.position, enemy.player.position);

        if (distanceToPlayer <= enemy.chaseDistance)
        {
            // Keep chasing player
            enemy.agent.SetDestination(enemy.player.position);
        }
        else
        {
            // Lost player , so go back to patrol
            enemy.SwitchState(enemy.patrolState);
        }
        //   if (enemy.Player != null)
        //   {
        //       enemy.NavMeshAgent.destination = enemy.Player.transform.position;

        //       if (Vector3.Distance(enemy.transform.position, enemy.Player.transform.position) > enemy.ChaseDistance)
        //       {
        //           enemy.SwitchState(enemy.PatrolState);
        //       }
        //   }
    }

    public void ExitState(Enemy enemy)
    {
        Debug.Log("Stop Chasing");
    }

    public void StopState(Enemy enemy)
    {
        throw new System.NotImplementedException();
    }
}
