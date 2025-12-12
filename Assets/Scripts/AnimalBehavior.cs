using UnityEngine;

public class AnimalBehavior : MonoBehaviour
{
    public enum AnimalState { Wandering, Sleeping, Hungry, Eating }
    public AnimalState currentState = AnimalState.Wandering;

    private DayNightCycle dayNightCycle;
    private Rigidbody2D rb;
    private Animator anim;
    private AudioSource audioSource;
    private Vector2 eatOffset;


    [Header("Eating Settings")]
    public float eatingDuration = 7f;
    private float eatingTimer = 0f;

    [Header("Audio Settings")]
    public AudioClip cluckSound;
    public AudioClip sleepSound;
    public float minCluckInterval = 5f;
    private float cluckTimer;

    [Header("Wandering Settings")]
    public float moveSpeed = 1.5f;
    public float wanderingRadius = 5.0f;
    public float changeTargetInterval = 3.0f;

    [Header("Needs Settings")]
    public float hungerRate = 0.5f;
    public float hungerThreshold = 100f;
    public float currentHunger = 0f;

    private Vector2 startPosition;
    private Vector2 currentTarget;
    private float targetTimer;
    private BoxCollider2D troughCollider;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
        anim = GetComponent<Animator>();

        dayNightCycle = FindAnyObjectByType<DayNightCycle>();

        startPosition = transform.position;
        SetNewWanderTarget();
        cluckTimer = Random.Range(0f, minCluckInterval);
        troughCollider = FoodTrough.Instance.GetComponent<BoxCollider2D>();

    }

    void Update()
    {
        gameObject.name = "Animal - " + currentState;

        //  NIGHT n DAY
        if (dayNightCycle != null && dayNightCycle.IsNightTime)
        {
            if (currentState != AnimalState.Sleeping)
                TransitionToSleep();
        }
        else
        {
            if (currentState == AnimalState.Sleeping)
                TransitionToWander();
        }

        // EATING STATE
        if (currentState == AnimalState.Eating)
        {
            rb.linearVelocity = Vector2.zero;

            if (anim != null)
            {
                anim.SetBool("IsMoving", false);
                anim.SetBool("IsSleeping", false);
                
            }

            eatingTimer -= Time.deltaTime;
            if (eatingTimer <= 0f)
            {
                TransitionToWander();
            }

            return; 
        }

        // HUNGER 
        if (dayNightCycle != null && !dayNightCycle.IsNightTime && currentState != AnimalState.Sleeping)
        {
            currentHunger += Time.deltaTime * hungerRate;

            if (currentHunger >= hungerThreshold && currentState != AnimalState.Hungry)
                TransitionToHungry();
        }

        // STATE BEHAVIOUR
        switch (currentState)
        {
            case AnimalState.Wandering:
                Wander();
                HandleClucking();
                AvoidOtherAnimals();
                UpdateWalkingAnimation();
                break;

            case AnimalState.Hungry:
                SeekFood();
                AvoidOtherAnimals();
                UpdateWalkingAnimation();
                break;

            case AnimalState.Sleeping:
                rb.linearVelocity = Vector2.zero;
                if (anim != null)
                {
                    anim.SetBool("IsMoving", false);
                    anim.SetBool("IsSleeping", true);
                }
                break;
        }
    }

    // TRANSITIONS

    public void TransitionToSleep()
    {
        currentState = AnimalState.Sleeping;
        rb.linearVelocity = Vector2.zero;

        if (anim != null)
        {
            anim.SetBool("IsSleeping", true);
            anim.SetBool("IsMoving", false);
        }
    }

    public void TransitionToWander()
    {
        currentState = AnimalState.Wandering;
        currentHunger = 0f;

        if (anim != null)
        {
            anim.SetBool("IsSleeping", false);
            anim.SetBool("IsMoving", false);
        }

        SetNewWanderTarget();
    }

    private void AvoidOtherAnimals()
    {
        AnimalBehavior[] others = FindObjectsOfType<AnimalBehavior>();

        foreach (var other in others)
        {
            if (other == this) continue;

            float dist = Vector2.Distance(transform.position, other.transform.position);

            if (dist < 0.4f)
            {
                // Push away
                Vector2 pushDir = (transform.position - other.transform.position).normalized;
                rb.linearVelocity += pushDir * 1.2f;

                if (currentState == AnimalState.Wandering)
                {
                    SetNewWanderTarget();
                }
            }
        }
    }


    private void TransitionToHungry()
    {
        if (FoodTrough.Instance == null)
        {
            Debug.LogWarning("No FoodTrough found, animal cannot seek food.");
            return; 
        }
        float halfWidth = troughCollider.size.x * 0.5f;
        
        eatOffset = new Vector2(
            Random.Range(-halfWidth, halfWidth),
            Random.Range(-0.3f, 0.3f)
        );

        currentState = AnimalState.Hungry;
        Debug.Log(gameObject.name + " is now hungry and seeking food.");
    }


    private void TransitionToEat()
    {
        currentState = AnimalState.Eating;
        rb.linearVelocity = Vector2.zero;
        eatingTimer = eatingDuration;
        currentHunger = 0f;

        if (anim != null)
        {
            anim.SetBool("IsMoving", false);
            anim.SetBool("IsSleeping", false);
        }

        Debug.Log($"{name} started eating (timer {eatingDuration}s).");
    }

    public void ForceFeed()
    {
        Debug.Log($"{name}: ForceFeed() called.");
        TransitionToEat();
    }




    private void Wander()
    {
        targetTimer -= Time.deltaTime;
        if (targetTimer <= 0f)
            SetNewWanderTarget();

        Vector2 direction = (currentTarget - (Vector2)transform.position).normalized;
        rb.linearVelocity = direction * moveSpeed;

        if (Vector2.Distance(transform.position, currentTarget) < 0.5f)
            targetTimer = 0f;
    }

    private void SeekFood()
    {
        if (FoodTrough.Instance == null)
        {
            TransitionToWander();
            return;
        }

        Vector2 troughPos = (Vector2)FoodTrough.Instance.transform.position + eatOffset;
        Vector2 direction = (troughPos - (Vector2)transform.position).normalized;

        rb.linearVelocity = direction * moveSpeed;
        if (Vector2.Distance(transform.position, troughPos) < 0.35f)
        {
            TransitionToEat();
        }

    }

    


    private void UpdateWalkingAnimation()
    {
        if (anim == null) return;

        bool isMoving = rb.linearVelocity.sqrMagnitude > 0.1f;
        anim.SetBool("IsMoving", isMoving);

        if (rb.linearVelocity.x > 0.01f)
            transform.localScale = new Vector3(-1, 1, 1);
        else if (rb.linearVelocity.x < -0.01f)
            transform.localScale = new Vector3(1, 1, 1);
    }

    private void HandleClucking()
    {
        cluckTimer -= Time.deltaTime;
        if (cluckTimer <= 0f && audioSource != null && cluckSound != null)
        {
            audioSource.PlayOneShot(cluckSound);
            cluckTimer = minCluckInterval + Random.Range(-1f, 1f);
        }
    }

    private void SetNewWanderTarget()
    {
        Vector2 offset = Random.insideUnitCircle * wanderingRadius;
        currentTarget = startPosition + offset;
        targetTimer = changeTargetInterval;
    }


    void OnGUI()
    {
        GUI.depth = -1000;

        if (!Application.isPlaying)
            return;

        Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position);

        if (screenPos.z > 0)
        {
            float x = screenPos.x - 50;
            float y = Screen.height - screenPos.y - 40;

            GUIStyle style = new GUIStyle(GUI.skin.label);
            style.fontSize = 14;
            style.normal.textColor = Color.white;

            GUI.Label(new Rect(x, y, 150, 25), currentState.ToString(), style);
        }
    }
}
