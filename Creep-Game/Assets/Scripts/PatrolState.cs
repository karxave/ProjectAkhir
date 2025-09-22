using UnityEngine;

public class PatrolState : BaseState
{
    private int currentTargetIndex = -1;

    public void EnterState(Enemy enemy)
    {
        SetNewDestination(enemy);
    }

    public void UpdateState(Enemy enemy)
    {
        if (enemy.patrolPoints.Length == 0) return;

        float distanceToPlayer = Vector3.Distance(enemy.transform.position, enemy.player.position);

        // Switch to chase if player is near
        if (distanceToPlayer <= enemy.chaseDistance)
        {
            enemy.SwitchState(enemy.chaseState);
            return;
        }

        // Continue patrolling
        if (!enemy.agent.pathPending && enemy.agent.remainingDistance <= enemy.stoppingDistance)
        {
            SetNewDestination(enemy);
        }
    }

    public void ExitState(Enemy enemy) { }

    private void SetNewDestination(Enemy enemy)
    {
        if (enemy.patrolPoints.Length == 0) return;

        int newIndex = currentTargetIndex;
        while (newIndex == currentTargetIndex)
        {
            newIndex = Random.Range(0, enemy.patrolPoints.Length);
        }

        currentTargetIndex = newIndex;
        enemy.agent.SetDestination(enemy.patrolPoints[currentTargetIndex].position);
    }

    public void StopState(Enemy enemy)
    {
        Debug.Log("stop");
    }
}
