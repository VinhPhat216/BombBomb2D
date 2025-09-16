using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonScaler : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Cấu hình phóng to")]
    public Vector3 hoverScale = new Vector3(1.1f, 1.1f, 1f); // scale khi hover
    public float speed = 10f; // tốc độ phóng to/thu nhỏ

    private Vector3 originalScale;
    private bool isHovered = false;

    void Start()
    {
        originalScale = transform.localScale;
    }

    void Update()
    {
        if (isHovered)
            transform.localScale = Vector3.Lerp(transform.localScale, hoverScale, Time.deltaTime * speed);
        else
            transform.localScale = Vector3.Lerp(transform.localScale, originalScale, Time.deltaTime * speed);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
    }
}
