using System.Collections;
using UnityEngine;

public class UnitMovement
{
    public IEnumerator StartMove(Transform enemy, Transform target, float speed)
    {
        while (true)
        {
            Move(enemy, target, speed);
            
            yield return null;
        }
    }
    
    private void Move(Transform enemy, Transform target, float speed)
    {
        if(target == null)
            return;
       
        enemy.position = Vector3.MoveTowards(enemy.position, target.position, Time.deltaTime * speed);
    }

}
