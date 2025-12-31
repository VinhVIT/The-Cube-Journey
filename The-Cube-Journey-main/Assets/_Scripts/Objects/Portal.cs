using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Portal : MonoBehaviour
{
    [SerializeField] private Transform targetPortal;
    [SerializeField] private float animDuration = .2f;
    private float scaleValue = .3f;
    private Vector3 originScale;
    private void Start()
    {
        originScale = transform.localScale;
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        StartCoroutine(TeleportRoutine(other));
    }

    private IEnumerator TeleportRoutine(Collider2D player)
    {
        var col = player.GetComponent<Collider2D>();
        var rb = player.GetComponent<Rigidbody2D>();

        col.enabled = false;

        StartCoroutine(ScaleEffect(animDuration));

        yield return new WaitForSeconds(animDuration);

        Vector3 targetPoint =
            GridManager.Instance.GetGridCenterPosition(targetPortal.position);

        rb.linearVelocity = Vector2.zero;
        rb.position = targetPoint;

        CameraController.Instance.ZoomIn(
            CameraController.Instance.SetTargetPosition(targetPoint)
        );

        yield return null;

        col.enabled = true;
    }
    private IEnumerator ScaleEffect(float duration)
    {
        transform.DOScale(scaleValue, duration);
        yield return new WaitForSeconds(duration);
        transform.DOScale(originScale, duration);
    }
}
