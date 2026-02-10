using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float aimMoveSpeedMultiplier = 0.5f;

    [Header("Dual Plane Settings")]
    public Collider frontPlane; 
    public Collider backPlane;

    [Header("Throw References")]
    public Transform handPoint;
    public Transform previewTarget;

    [Header("Throw Settings")]
    public float baseThrowForce = 15f;
    public float previewSpeed = 2f;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip throwSound;

    [Header("Bounce Materials")]
    public PhysicMaterial bounceMat;
    public PhysicMaterial noBounceMat;

    private CharacterController controller;
    private GameObject equippedBall;
    private BallData currentBall;
    private bool holdingAim;
    public Transform respawnPoint;
    private Plane aimPlane;
    private Plane floorPlane;
    private Vector3 aimPlanePoint;
    private Vector3 floorPlanePoint;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        if (previewTarget != null) previewTarget.gameObject.SetActive(false);
    }

    void Update()
    {
        HandleMovement();
        HandleAiming();

        if (Input.GetKeyDown(KeyCode.R))
        {
            RestartScene();
        }
    }

    private void HandleMovement()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        float combinedInput = Mathf.Clamp(h + -v, -1f, 1f);
        float currentSpeed = holdingAim ? moveSpeed * aimMoveSpeedMultiplier : moveSpeed;
        Vector3 move = transform.right * combinedInput;
        
        controller.Move(move * currentSpeed * Time.deltaTime);
    }

    private void HandleAiming()
    {
        if (currentBall == null || equippedBall == null) return;

        if (Input.GetMouseButton(0))
        {
            holdingAim = true;
            previewTarget.gameObject.SetActive(true);

            // Define Plane 1 (Vertical-ish Wall)
            aimPlanePoint = handPoint.position + transform.forward * 3f;
            aimPlane = new Plane(-Camera.main.transform.forward, aimPlanePoint);

            // Define Plane 2 (Horizontal Floor)
            floorPlanePoint = handPoint.position + transform.forward * 1f;
            floorPlane = new Plane(-Camera.main.transform.forward, aimPlanePoint);

            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            // Example: Raycast against the aimPlane
            if (aimPlane.Raycast(ray, out float enter))
            {
                Vector3 worldMousePos = ray.GetPoint(enter);
                previewTarget.position = worldMousePos;

                Vector3 lookDirection = (worldMousePos - handPoint.position).normalized;
                transform.rotation = Quaternion.LookRotation(lookDirection);
            }
        }

        if (Input.GetMouseButtonUp(0) && holdingAim)
        {
            holdingAim = false;
            previewTarget.gameObject.SetActive(false);
            ThrowBall();
        }
    }

    private void OnDrawGizmos()
    {
        if (!Application.isPlaying || !holdingAim) return;

        Gizmos.color = new Color(0, 0, 1, 0.3f);
        DrawPlaneGizmo(aimPlanePoint, aimPlane.normal);

        Gizmos.color = new Color(0, 1, 0, 0.3f);
        DrawPlaneGizmo(floorPlanePoint, floorPlane.normal);
    }

    private void DrawPlaneGizmo(Vector3 center, Vector3 normal)
    {
        Quaternion rotation = Quaternion.FromToRotation(Vector3.up, normal);
        Matrix4x4 matrix = Matrix4x4.TRS(center, rotation, Vector3.one);
        Gizmos.matrix = matrix;

        Gizmos.DrawCube(Vector3.zero, new Vector3(5f, 0.01f, 5f));
        Gizmos.matrix = Matrix4x4.identity;
    }

    public void RestartScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
        Time.timeScale = 1f;
    }

    public void SelectBall(BallData data)
    {
        if (equippedBall != null) Destroy(equippedBall);

        currentBall = data;
        equippedBall = Instantiate(data.ballPrefab, handPoint.position, handPoint.rotation, handPoint);

        Rigidbody rb = equippedBall.GetComponent<Rigidbody>();
        rb.mass = data.mass;
        rb.isKinematic = true;

        Collider col = equippedBall.GetComponent<Collider>();
        col.material = data.canBounce ? bounceMat : noBounceMat;
    }

    void ThrowBall()
    {
        Rigidbody rb = equippedBall.GetComponent<Rigidbody>();
        rb.isKinematic = false;

        float throwForce = baseThrowForce / currentBall.mass;
        rb.AddForce(equippedBall.transform.forward * throwForce, ForceMode.Impulse);

        // Play the throw sound
        if (audioSource != null && throwSound != null)
        {
            audioSource.PlayOneShot(throwSound);
        }

        equippedBall.transform.parent = null;
        equippedBall = null;
        currentBall = null;

        Invoke(nameof(ResetPlayer), 2f);
    }

    public void ResetPlayer()
    {
        controller.enabled = false;
        transform.position = respawnPoint.position;
        transform.rotation = respawnPoint.rotation;
        controller.enabled = true;
    }
}