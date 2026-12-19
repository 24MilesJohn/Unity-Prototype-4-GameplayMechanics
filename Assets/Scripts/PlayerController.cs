using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float PlayerSpeed = 100f;
    private float PowerupStrength = 15f;
    private Rigidbody PlayerRb;
    private InputSystem_Actions controls;
    private GameObject focalPoint;
    private bool hasPowerUp = false;
    public GameObject PowerupIndicator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        controls = new InputSystem_Actions();
        PlayerRb = GetComponent<Rigidbody>();
        focalPoint = GameObject.Find("Focal Point");
    }

    // Update is called once per frame
    void OnEnable()
    {
        controls.Player.Enable();
    }
    void Update()
    {
        Vector2 moveInput = controls.Player.Move.ReadValue<Vector2>();
        float forwardMove = moveInput.y;
        float horizontalMove = moveInput.x;
        Vector3 moveDirection = focalPoint.transform.forward * forwardMove + focalPoint.transform.right * horizontalMove;
        PlayerRb.AddForce(moveDirection * Time.deltaTime * PlayerSpeed);
        PowerupIndicator.transform.position = transform.position + new Vector3(0, -0.5f, 0);
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Powerup"))
        {
            hasPowerUp = true;
            Destroy(other.gameObject);
            StartCoroutine(PowerupCountdownRoutine());
            PowerupIndicator.SetActive(true);
        }
    }
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && hasPowerUp)
        {
            Rigidbody enemyRb = collision.gameObject.GetComponent<Rigidbody>();
            Vector3 awayfromPlayer = collision.gameObject.transform.position - transform.position;
            enemyRb.AddForce(awayfromPlayer * PowerupStrength, ForceMode.Impulse);
        }
    }
    IEnumerator PowerupCountdownRoutine()
    {
        yield return new WaitForSeconds(7);
        PowerupIndicator.SetActive(false);
        hasPowerUp = false;
    }
}
