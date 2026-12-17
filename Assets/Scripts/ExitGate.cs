using System.Collections;
using UnityEngine;

public class ExitGate : MonoBehaviour
{
    public Renderer gateRenderer;
    public float openDepth = 3.2f;
    public float openTime = 2f;
    public Color unlockedColor = new Color(0.1f, 0.9f, 0.2f);

    public bool IsOpen { get; private set; }

    public void Unlock()
    {
        if (IsOpen) return;
        IsOpen = true;
        StartCoroutine(OpenRoutine());
    }

    IEnumerator OpenRoutine()
    {
        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;

        if (gateRenderer != null)
        {
            Material m = gateRenderer.material;
            m.color = unlockedColor;
            m.SetColor("_EmissionColor", unlockedColor * 1.5f);
        }

        Vector3 start = transform.position;
        Vector3 end = start + Vector3.down * openDepth;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / openTime;
            transform.position = Vector3.Lerp(start, end, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }
    }
}
