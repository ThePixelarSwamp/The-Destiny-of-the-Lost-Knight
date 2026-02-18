using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BossState
{
    protected Boss boss;

    public BossState(Boss boss)
    {
        this.boss = boss;
    }

    public abstract void Enter();
    public abstract void Execute();
    public abstract void Exit();
}

public class Boss : MonoBehaviour
{
    BossState currentState;
    public Vector3 targetPosition3;
    public float numerinAlpha3 = 0.3f;
    public GameObject player3;
    public float speed3 = 5.0f;
    public float rango3 = 25.0f;
    public Vector3 direction3;
    public bool teSigue3 = true;

    void Start()
    {
        
    }

    void Update()
    {
        currentState.Execute();
    }

    public void ChangeState(BossState newState)
    {
        if (currentState != null)
        {
            currentState.Exit();
        }

        currentState = newState;
        currentState.Enter();
    }
}

class IdleState : BossState
{
    public IdleState(Boss boss) : base(boss)
    {

    }

    public override void Enter()
    {
        // boss.PlayAnimation("Idle");
    }

    public override void Execute()
    {
        // Aquí luego irá la lógica
    }

    public override void Exit()
    {
        // Limpieza si hace falta
    }
}
