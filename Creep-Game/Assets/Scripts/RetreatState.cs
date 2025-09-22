using System.Collections;
using System.Collections.Generic;
//using UnityEngine;

//public class RetreatState : BaseState
//{
//    public void EnterState(Enemy enemy)
//    {
//        if (enemy != null)
//        {
//            Debug.Log(" Enemy Start Retreat");
//          //  enemy.EnemyAnimator.SetTrigger("RetreatStateParameter");
//        }
        
//    }

//    public void UpdateState(Enemy enemy)
//    {
//      if (enemy.player != null)
//        {
//            enemy.agent.destination = enemy.transform.position - enemy.player.transform.position;
//        }
//    }

//    public void ExitState(Enemy enemy)
//    {
//        Debug.Log("Enemy Stop Retreat");
//    }

//    public void StopState(Enemy enemy)
//    {
//        Debug.Log("stop");
//    }
//}

using UnityEngine;

public class RetreatState : BaseState
{
    public void EnterState(Enemy enemy)
    {
        enemy.agent.isStopped = false;
    }

    public void UpdateState(Enemy enemy)
    {
        if (enemy.player == null) return;

        // Move AWAY from the player
        Vector3 directionAway = (enemy.transform.position - enemy.player.position).normalized;
        Vector3 retreatPosition = enemy.transform.position + directionAway * 5f; // 5 units away
        enemy.agent.SetDestination(retreatPosition);
    }

    public void ExitState(Enemy enemy) { }

    
}
