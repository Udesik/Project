using UnityEngine;

public class Attacker : MonoBehaviour
{
    [SerializeField] private int _damage;

    public void SetDamage(int damage)
    {
        if (damage < 0)
        {
            damage = 0;
        }

        _damage = damage;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            if (collision.gameObject.TryGetComponent<Health>(out Health health))
            {
                health.TakeDamage(_damage);
            }

            if (collision.gameObject.TryGetComponent<Repellency>(out Repellency repellency))
            {
                repellency.Push(transform.position);
            }
        }
    }
}
