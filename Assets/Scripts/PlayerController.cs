using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float reverseSpeedMultiplier = 0.6f; // backing up is a bit slower
    public float acceleration = 30f;
    public float deceleration = 40f;
    public float turnSpeed = 140f;              // degrees per second

    [Header("Glow Trail")]
    public Color trailColor = Color.cyan;
    public float trailGlowIntensity = 3f;
    public float trailTime = 1.5f;
    public float trailWidth = 0.8f;
    public float trailHeightOffset = 0.05f;

    private Rigidbody rb;
    private float moveInput;
    private float turnInput;
    private Transform trailAnchor;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        rb.useGravity = false;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.constraints = RigidbodyConstraints.FreezePositionY |
                         RigidbodyConstraints.FreezeRotationX |
                         RigidbodyConstraints.FreezeRotationZ;

        CreateTrail();
    }

    void Update()
    {
        moveInput = 0f;
        turnInput = 0f;

        if (Input.GetKey(KeyCode.W)) moveInput += 1f;
        if (Input.GetKey(KeyCode.S)) moveInput -= 1f;
        if (Input.GetKey(KeyCode.D)) turnInput += 1f;
        if (Input.GetKey(KeyCode.A)) turnInput -= 1f;
    }

    void FixedUpdate()
    {
        // --- Turning (A / D) ---
        float turnAmount = turnInput * turnSpeed * Time.fixedDeltaTime;
        rb.MoveRotation(rb.rotation * Quaternion.Euler(0f, turnAmount, 0f));
        rb.angularVelocity = Vector3.zero;

        // --- Forward / back (W / S) ---
        float speed = moveInput > 0f ? moveSpeed : moveSpeed * reverseSpeedMultiplier;
        Vector3 targetVelocity = transform.forward * moveInput * speed;

        Vector3 currentVelocity = rb.linearVelocity;
        currentVelocity.y = 0f;

        float rate = Mathf.Abs(moveInput) > 0.01f ? acceleration : deceleration;
        rb.linearVelocity = Vector3.MoveTowards(
            currentVelocity, targetVelocity, rate * Time.fixedDeltaTime);
    }

    void LateUpdate()
    {
        if (trailAnchor != null)
        {
            Vector3 p = transform.position;
            float groundY = p.y - transform.localScale.y * 0.5f + trailHeightOffset;
            trailAnchor.position = new Vector3(p.x, groundY, p.z);
        }
    }

    void CreateTrail()
    {
        GameObject anchorObj = new GameObject("GlowTrail");
        trailAnchor = anchorObj.transform;
        trailAnchor.position = transform.position;

        TrailRenderer tr = anchorObj.AddComponent<TrailRenderer>();
        tr.time = trailTime;
        tr.minVertexDistance = 0.05f;
        tr.alignment = LineAlignment.TransformZ;
        tr.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        tr.numCapVertices = 4;

        tr.widthCurve = new AnimationCurve(
            new Keyframe(0f, trailWidth),
            new Keyframe(1f, 0f));

        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[] {
                new GradientColorKey(trailColor, 0f),
                new GradientColorKey(trailColor, 1f)
            },
            new GradientAlphaKey[] {
                new GradientAlphaKey(1f, 0f),
                new GradientAlphaKey(0f, 1f)
            });
        tr.colorGradient = gradient;

        Material mat = new Material(Shader.Find("Sprites/Default"));
        mat.color = trailColor * trailGlowIntensity;
        tr.material = mat;
    }

    void OnDestroy()
    {
        if (trailAnchor != null)
            Destroy(trailAnchor.gameObject);
    }
}