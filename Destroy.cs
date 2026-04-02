using UnityEngine;

public class DestroyObject : MonoBehaviour
{
    [Tooltip("Уничтожить объект через указанное количество секунд. 0 = сразу.")]
    public float delay = 0f;

    [Tooltip("Если true, объект уничтожится при столкновении с любым другим объектом.")]
    public bool destroyOnCollision = false;

    void Start()
    {
        if (delay >= 0f)
        {
            // Уничтожаем объект через delay секунд (или сразу, если delay == 0)
            Destroy(gameObject, delay);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (destroyOnCollision)
        {
            Destroy(gameObject);
        }
    }

    // Альтернатива для триггеров (если используется IsTrigger)
    void OnTriggerEnter(Collider other)
    {
        if (destroyOnCollision)
        {
            Destroy(gameObject);
        }
    }
}