using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    [SerializeField] float moveSpeed;
    Rigidbody2D rb;
    [SerializeField] InputSys inputSys;

    public DodgerAttributes Attributes { get; private set; }

    [Header("Attributes")]
    [SerializeField] int startHealth = 3;
    [SerializeField] int maxHealth = 3;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        Attributes = new DodgerAttributes(startHealth, maxHealth, 0);
    }

    void Update()
    {
        int moveDir = 0;
        Vector2 screenPos;

        if (inputSys.IsPressing(out screenPos))
        {
            Vector3 touchPos = Camera.main.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 0f));
            if (touchPos.x < 0) moveDir = -1;
            else moveDir = 1;
        }

        Vector3 viewportPos = Camera.main.WorldToViewportPoint(rb.position);
        if ((viewportPos.x <= 0f && moveDir < 0) || (viewportPos.x >= 1 && moveDir > 0))
        {
            moveDir = 0;
        }

        rb.linearVelocityX = moveDir * moveSpeed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            int newHealth = Attributes.GetCurrentHealth() - 1;
            Attributes.SetCurrentHealth(newHealth);

            if (Attributes.GetCurrentHealth() <= 0)
            {
                SceneManager.LoadScene(0);
            }
        }
    }
}