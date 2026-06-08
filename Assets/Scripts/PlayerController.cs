using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.InputSystem.LowLevel;


public class PlayerController : MonoBehaviour
{

    public TextMeshProUGUI countText;
    public TextMeshProUGUI winText;
    public TextMeshProUGUI loseText;
    private int count;
    public float speed = 5.0f;
    private Rigidbody rb;
    private float movementX, movementY;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();

        winText.gameObject.SetActive(false);
        loseText.gameObject.SetActive(false);
        count = 0;
        SetCountText();

    }

    void OnMove(InputValue movement)
    {
        Vector2 movementVec = movement.Get<Vector2>();


        movementX = movementVec.x;
        movementY = movementVec.y;
    }

    void SetCountText()
    {
        countText.text = $"Counter: {count}";

        if (count >= 10)
        {
            winText.gameObject.SetActive(true);
            Destroy(GameObject.FindGameObjectWithTag("Enemy"));
        }
    }

    void FixedUpdate()
    {
        rb.AddForce(new Vector3(movementX, 0.0f, movementY) * speed);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Pickup"))
        {
            other.gameObject.SetActive(false);
            count++;
            SetCountText();
        }

        if (other.gameObject.CompareTag("Enemy"))
        {
            loseText.gameObject.SetActive(true);
            gameObject.SetActive(false);
        }
    }

}
