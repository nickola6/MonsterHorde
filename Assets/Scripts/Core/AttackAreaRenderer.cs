using UnityEngine;

[RequireComponent(typeof(CircleCollider2D), typeof(LineRenderer))]
public class AttackAreaRenderer : MonoBehaviour
{
    private const float FullCircle = 2f * Mathf.PI;

    [SerializeField] private int segments = 128;
    [SerializeField] private float lineWidth = 0.025f;
    [SerializeField] private Color lineColor = new Color(0.2f, 1f, 0.2f, 0.1f);

    private CircleCollider2D _circleCollider;
    private LineRenderer _lineRenderer;

    private void Awake()
    {
        _circleCollider = GetComponent<CircleCollider2D>();
        _lineRenderer = GetComponent<LineRenderer>();
        DrawCircle();
    }

    private void DrawCircle()
    {
        _lineRenderer.useWorldSpace = false;
        _lineRenderer.loop = true;
        _lineRenderer.positionCount = segments;
        _lineRenderer.widthMultiplier = lineWidth;
        _lineRenderer.startColor = lineColor;
        _lineRenderer.endColor = lineColor;

        float radius = _circleCollider.radius;
        Vector2 offset = _circleCollider.offset;

        for (int i = 0; i < segments; i++)
        {
            float angle = FullCircle * i / segments;
            Vector3 position = new Vector3(offset.x + Mathf.Cos(angle) * radius, offset.y + Mathf.Sin(angle) * radius, 0f);

            _lineRenderer.SetPosition(i, position);
        }
    }
}