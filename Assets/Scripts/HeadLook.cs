using UnityEngine;

public class HeadLook : MonoBehaviour
{
    [Header("Settings")]
    public float sensitivity = 2.0f;
    public float minVerticalAngle = -40f; // طبق مستند: حدود ۴۰
    public float maxVerticalAngle = 40f;
    public float minHorizontalAngle = -90f; // طبق مستند: حدود ۹۰
    public float maxHorizontalAngle = 90f;

    private float rotationX = 0f;
    private float rotationY = 0f;

    void Start()
    {
        sensitivity = PlayerPrefs.GetFloat("sensitivity", sensitivity);
        // قفل کردن موس در مرکز صفحه (اختیاری، بسته به نیاز بازی)
        // Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // فقط وقتی کلید راست موس نگه داشته شده باشد
        if (Input.GetMouseButton(1))
        {
            float mouseX = Input.GetAxis("Mouse X") * sensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * sensitivity;

            rotationY += mouseX;
            rotationX -= mouseY;

            // محدود کردن زاویه بالا و پایین (Vertical)
            rotationX = Mathf.Clamp(rotationX, minVerticalAngle, maxVerticalAngle);
            // محدود کردن زاویه چپ و راست (Horizontal)
            rotationY = Mathf.Clamp(rotationY, minHorizontalAngle, maxHorizontalAngle);

            transform.localRotation = Quaternion.Euler(rotationX, rotationY, 0);
        }
    }
}