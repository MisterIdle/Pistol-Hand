using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float lifetime = 5f;
    public PlayersController Shooter { get; set; }

    [SerializeField] private Rigidbody2D _rb;
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private TrailRenderer _trail;

    private void Awake()
    {
        if (_rb == null) _rb = GetComponent<Rigidbody2D>();
        if (_spriteRenderer == null) _spriteRenderer = GetComponent<SpriteRenderer>();
        if (_trail == null) _trail = GetComponent<TrailRenderer>();
    }

    public void Launch(Vector3 dir, float speed)
    {
        if (_rb != null)
        {
            _rb.AddForce(dir.normalized * speed, ForceMode2D.Impulse);
        }

        Destroy(gameObject, lifetime);
    }

    public void SetColor(Color color)
    {
        if (_spriteRenderer != null)
        {
            _spriteRenderer.color = color;
        }
    }

    public void SetTrailColor(Color color)
    {
        if (_trail != null)
        {
            _trail.startColor = color;
            _trail.endColor = Color.white;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayersController target = collision.gameObject.GetComponent<PlayersController>();
            if (target != null && target != Shooter)
            {
                target.TakeHit(5, gameObject, true);
                target.LastHitBy = Shooter;
                Destroy(gameObject);
            }
        }
        else if (collision.gameObject.CompareTag("Bullet"))
        {
            AudioManager.Instance.PlaySFX(SFXType.BulletHit);
        }
        else if (collision.gameObject.layer == 3)
        {
            Destroy(gameObject);
        }
    }
}
