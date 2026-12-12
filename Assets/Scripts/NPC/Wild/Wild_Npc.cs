using System;
using System.Collections;
using UnityEngine;

enum Wild_NPC_State
{
    Idle,
    Patrol,
    Attack,
    JumpAttack,
    Chase,
    Return,
    Stun,
    GetAwayFromPlayer

}
public class Wild_NPC : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private float sprintSpeed;
    [Header("Behaivior")]
    [SerializeField] private bool interested = true;


    [Header("Idle")]
    [SerializeField] private float timeToIdle = 2f;

    [Header("Patrol")]
    [SerializeField] private Vector2 targetPos;
    [SerializeField] private bool isMoving;
    [SerializeField] private float jumpAttackTimer;


    [Header("Attack")]
    [SerializeField] private float damage = 10f;
    [SerializeField] private bool isAttcking;
    [SerializeField] private float jumpAttackCharge;
    [SerializeField] private float attackTime;

    //Time Before the jump
    [SerializeField] private float prepareJumpAttackTime;
    [SerializeField] private float delayJump;

    [Header("Get away from the player")]
    //Nota : adauga un vector3 pentru pozitia a ce vrei sa se indeparteze 
    [SerializeField] private Vector3 awayDir;
    [SerializeField] private float spreadAngle;
    [SerializeField] private float minDist;
    [SerializeField] private float maxDist;

    [Header("Return")]
    [SerializeField] private Transform returnAfterAttack;


    [Header("Stuned")]
    [SerializeField] private float stunedTime;

    [Header("Components")]
    [SerializeField] private Wild_NPC_State currentState;
    [SerializeField] private ParticleSystem chargeVFX;
    [SerializeField] private SpriteRenderer sr;



    //More for animations



    [Header("Areas")]
    [SerializeField] private float attackRange;
    [SerializeField] private float chaseDistance;
    [SerializeField] public Collider2D patrolArea;

    private void Awake()
    {
        currentState = Wild_NPC_State.Idle;

    }

    private void Start()
    {
        GameServices.Instance.timeManager.onDayChanged.AddListener(NewDay);
    }
    private void Update()
    {

        HandleStates(currentState);



    }



    private void HandleStates(Wild_NPC_State state)
    {
        switch (state)
        {
            case Wild_NPC_State.Idle:
                Idle();
                break;

            case Wild_NPC_State.Patrol:
                Patrol();
                break;

            case Wild_NPC_State.Attack:
                Attack();
                break;

            case Wild_NPC_State.JumpAttack:
                SpecialAttack();
                break;

            case Wild_NPC_State.Chase:
                Chase();
                break;

            case Wild_NPC_State.Return:
                Return();
                break;

            case Wild_NPC_State.GetAwayFromPlayer:
                GetAwayFromPlayer(minDist, maxDist, spreadAngle);
                break;

            case Wild_NPC_State.Stun:
                Stun();
                break;

            default:
                Debug.LogError("No state is set");
                break;
        }

        //When player is roted so it's the npc OR player is camping
        if (GameServices.Instance.player.isRooted() || GameServices.Instance.player.isCamping == true)
        {
            currentState = Wild_NPC_State.Idle;
        }

        //Player is in city so the npc cant show up in the camera

        if (!CanChase() && DistanceFromPlayer() <= chaseDistance)
        {
            ChangeState(Wild_NPC_State.GetAwayFromPlayer);
        }

        //activate player Visual 
        //GameServices.Instance.player.visual.DangerLightHandler(DistanceFromPlayer());

    }
    private void Idle()
    {

        if (DistanceFromPlayer() <= chaseDistance)
        {
            ChangeState(Wild_NPC_State.Chase);
        }
        isMoving = false;

        if (timeToIdle > 0f)
        {

            timeToIdle -= Time.deltaTime;

        }
        else
        {
            ChangeState(Wild_NPC_State.Patrol);

        }

    }
    private void Patrol()
    {
        if (DistanceFromPlayer() <= chaseDistance && CanChase())
        {
            ChangeState(Wild_NPC_State.Chase);
        }

        if (!isMoving)
        {
            targetPos = GetRandomPoint();
        }

        transform.position = Vector2.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
        isMoving = true;
        if (Vector2.Distance(transform.position, targetPos) < 0.5f)
        {
            timeToIdle = 2f;
            ChangeState(Wild_NPC_State.Idle);
        }
    }

    private void Chase()
    {
        isMoving = false;
        //Daca nu este interesat nu il urmareste
        if (!interested)
        {
            ChangeState(Wild_NPC_State.Return);
        }



        if (DistanceFromPlayer() >= chaseDistance)
        {
            ChangeState(Wild_NPC_State.Return);
        }
        if (DistanceFromPlayer() <= attackRange)
        {
            ChangeState(Wild_NPC_State.Attack);
        }
        if (jumpAttackTimer >= jumpAttackCharge)
        {
            ChangeState(Wild_NPC_State.JumpAttack);
        }
        //Chase the player
        Vector3 playerPos = GameServices.Instance.player.transform.position;
        transform.position = Vector2.MoveTowards(transform.position, playerPos, moveSpeed * Time.deltaTime);

        //Chanell Charge Attack
        jumpAttackTimer += Time.deltaTime;

    }

    private void Attack()
    {
        attackTime += Time.deltaTime;
       


            jumpAttackTimer = 0;

           //Disable for animation
            GameServices.Instance.player.move.enabled =false;
            GameServices.Instance.player.visual.gameObject.SetActive(false);
            sr.enabled = false;

            //maybe wait a sec for attack
            GameServices.Instance.fightStarter.StartFight(transform.position);

            GameServices.Instance.wildMinigame.StartMinigame();

            if (GameServices.Instance.wildMinigame.WinCondition() && attackTime <= 5)
            {
                ChangeState(Wild_NPC_State.Stun);


            }
            if (!GameServices.Instance.wildMinigame.WinCondition() && attackTime > 5)
            {

                GameServices.Instance.player.TakeDamage(damage);
                ChangeState(Wild_NPC_State.Return);
            }
        

       

    }

    private void SpecialAttack()
    {
        //Wait a second and start VFX
        chargeVFX.Play();

        transform.position = Vector3.MoveTowards(transform.position, GameServices.Instance.player.transform.position, sprintSpeed * Time.deltaTime);

        if (DistanceFromPlayer() <= attackRange)
        {
            ChangeState(Wild_NPC_State.Attack);
        }

    }

    private void Return()
    {

        GameServices.Instance.wildMinigame.StopMinigame();
        //Here is going to a specific point and stay there on pause , starts patrol on next day 00:00

        GameServices.Instance.player.move.enabled = true;
        GameServices.Instance.player.visual.gameObject.SetActive(true);
        sr.enabled = true;
        attackTime = 0;
        GameServices.Instance.fightStarter.EndFight();
        transform.position = Vector2.MoveTowards(transform.position, returnAfterAttack.position, moveSpeed * Time.deltaTime);
    }

    private void GetAwayFromPlayer(float minDist, float maxDist, float spreadAngle)
    {
        if (awayDir == Vector3.zero)
        {
            //Logica de fuga
            awayDir = transform.position - GameServices.Instance.player.transform.position;
            awayDir.Normalize();


            float angle = UnityEngine.Random.Range(-spreadAngle, spreadAngle);
            awayDir = Quaternion.Euler(0, angle, 0) * awayDir;

            float dist = UnityEngine.Random.Range(minDist, maxDist);



            awayDir += transform.position;
        }

        transform.position = Vector2.MoveTowards(transform.position, awayDir, moveSpeed * Time.deltaTime);

        if (DistanceFromObjective(awayDir) <= 1)
        {
            awayDir = Vector3.zero;
            ChangeState(Wild_NPC_State.Idle);
        }
    }

    private void Stun()
    {
        GameServices.Instance.player.move.enabled = true;
        GameServices.Instance.wildMinigame.StopMinigame();
        GameServices.Instance.player.visual.gameObject.SetActive(true);
        sr.enabled = true;
        stunedTime -= Time.deltaTime;

        if (stunedTime <= 0)
        {
            stunedTime = 0;
            ChangeState(Wild_NPC_State.Return);
        }
    }
    //More functions 



    private void ChangeState(Wild_NPC_State newState)
    {
        currentState = newState;
    }

    //On day changes
    private void NewDay(DateTime t)
    {
        ChangeState(Wild_NPC_State.Idle);
    }

    //Zone taking
    private Vector2 GetRandomPoint()
    {
        Bounds bounds = patrolArea.bounds;
        for (int i = 0; i < 50; i++)
        {
            Vector2 p = new Vector2(UnityEngine.Random.Range(bounds.min.x, bounds.max.x),
                                    UnityEngine.Random.Range(bounds.min.y, bounds.max.y));


            if (patrolArea.OverlapPoint(p)) return p;
        }
        return bounds.center;
    }

    public void SetPatrolArea(Collider2D area)
    {
        patrolArea = area;
    }

    private bool CanChase()
    {
        if (GameServices.Instance.campManager.campButton.interactable == false)
        {
            return false;
        }
        return true;
    }

    private float DistanceFromPlayer()
    {
        Vector3 playerPos = GameServices.Instance.player.transform.position;
        float target = Vector3.Distance(playerPos, transform.position);
        return target;
    }

    private float DistanceFromObjective(Vector3 objective)
    {
        float target = Vector3.Distance(objective, transform.position);
        return target;
    }



  


}
