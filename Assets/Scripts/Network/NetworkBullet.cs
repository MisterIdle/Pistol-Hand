using PurrNet.Cheetah;
using UnityEngine;

public partial class NetworkBullet : SimulatedIdentity
{
    [Header("Bullet Settings")]
    public float speed = 15f;
    public float radius = 0.2f;
    public float lifetime = 5f;

    [Header("Visuals")]
    public SpriteRenderer spriteRenderer;
    public TrailRenderer trailRenderer;

    // Simulated state
    public float age;
    public Vector2 direction;
    public NetworkPlayer shooter;
    public int colorIndex;

    [On<Events.EarlySpawned>]
    void OnEarlySpawned()
    {
        View(() => ApplyVisualColor());
    }

    [Simulate]
    void Fly()
    {
        float step = speed * Match.deltaTime;
        Vector2 prevPos = transform.position;
        Vector2 dir = direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector2.right;

        RaycastHit2D[] hits = Physics2D.CircleCastAll(prevPos, radius, dir, step);
        foreach (var hit in hits)
        {
            if (hit.collider == null) continue;

            var target = hit.collider.GetComponent<NetworkPlayer>();
            if (target != null && target != shooter && !target.isDead)
            {
                target.TakeHit(5, transform.position, true, shooter);
                Destroy(gameObject);
                return;
            }

            if (hit.collider.GetComponent<NetworkBullet>() != null && hit.collider.gameObject != gameObject)
            {
                View(() =>
                {
                    if (AudioManager.Instance != null)
                        AudioManager.Instance.PlaySFX(SFXType.BulletHit);
                });
                continue;
            }

            if (hit.collider.gameObject.layer == 3)
            {
                Destroy(gameObject);
                return;
            }
        }

        transform.position = prevPos + dir * step;
        age += Match.deltaTime;
        if (age >= lifetime)
            Destroy(gameObject);
    }

    void ApplyVisualColor()
    {
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        if (trailRenderer == null) trailRenderer = GetComponent<TrailRenderer>();

        if (SkinManager.Instance == null || SkinManager.Instance.AvailableColors.Count == 0) return;

        int safeIdx = ((colorIndex % SkinManager.Instance.AvailableColors.Count) + SkinManager.Instance.AvailableColors.Count) % SkinManager.Instance.AvailableColors.Count;
        Color c = SkinManager.Instance.AvailableColors[safeIdx].Color;

        if (spriteRenderer != null) spriteRenderer.color = c;
        if (trailRenderer != null)
        {
            trailRenderer.startColor = c;
            trailRenderer.endColor = Color.white;
        }
    }
}
