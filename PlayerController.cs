using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 7f;               // Kecepatan gerak
    [SerializeField] private float jumpForce = 8f;               // Kekuatan lompatan
    [SerializeField] private Transform groundCheck;              // Posisi cek tanah
    [SerializeField] private LayerMask groundLayer;              // Layer yang dianggap sebagai tanah

    private Rigidbody rb;
    private Vector3 moveInput;
    private bool isGrounded;

    void Start()
    {
        // Ambil Rigidbody dari objek
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Cek apakah Player sedang menyentuh tanah
        isGrounded = Physics.CheckSphere(groundCheck.position, 0.2f, groundLayer);
        Debug.Log("Grounded? " + isGrounded); // Debug (opsional)

        // Ambil input gerakan horizontal (A/D atau kiri/kanan) dan vertical (W/S atau atas/bawah)
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        moveInput = new Vector3(h, 0f, v);

        // Lompatan jika tekan Space dan sedang menyentuh tanah
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    void FixedUpdate()
    {
        // Terapkan gerakan pada Rigidbody (X dan Z), Y tetap dibiarkan untuk gravitasi
        Vector3 velocity = moveInput.normalized * moveSpeed;
        rb.linearVelocity = new Vector3(velocity.x, rb.linearVelocity.y, velocity.z);
    }
}

