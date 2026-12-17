using UnityEngine;

public class Collectible : MonoBehaviour
{
    public float spinSpeed = 90f;
    public float bobHeight = 0.12f;
    public float bobSpeed = 2f;

    Vector3 startPosition;
    bool collected;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
        transform.position = startPosition + Vector3.up * (Mathf.Sin(Time.time * bobSpeed) * bobHeight);
    }

    void OnTriggerEnter(Collider other)
    {
        if (collected || !other.CompareTag("Player")) return;
        collected = true;
        if (GameManager.Instance != null) GameManager.Instance.CollectKey();
        Destroy(gameObject);
    }
}
