using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MentorTransform : MonoBehaviour
{
    public Button toggleButton;

    private TextMeshProUGUI buttonText;
    private bool isLocked = false;

    private Transform cameraTransform;

    private Vector3 lockedPosition;
    private Quaternion lockedRotation;

    void Start()
    {
        cameraTransform = GameObject.FindWithTag("MainCamera").transform;

        buttonText = toggleButton.GetComponentInChildren<TextMeshProUGUI>();

        toggleButton.onClick.AddListener(HandleToggle);
    }

    void HandleToggle()
    {
        isLocked = !isLocked;

        if (isLocked)
        {
            // Capture world position
            lockedPosition = transform.position;
            lockedRotation = transform.rotation;

            // Detach from camera
            transform.SetParent(null);

            transform.position = lockedPosition;
            transform.rotation = lockedRotation;

            buttonText.text = "RELEASE";
        }
        else
        {
            // Attach back to camera
            transform.SetParent(cameraTransform);

            transform.localPosition = new Vector3(0, -1f, 1.5f);
            transform.localRotation = Quaternion.Euler(0, 180, 0);

            buttonText.text = "LOCK";
        }
    }

    void Update()
    {
        if (!isLocked) return;

#if UNITY_EDITOR
        HandleMouseMovement();
#else
        HandleTouchMovement();
#endif
    }

    void HandleMouseMovement()
    {
        if (Input.GetMouseButton(0))
        {
            float moveSpeed = 0.01f;

            Vector3 right = cameraTransform.right;
            Vector3 forward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;

            Vector3 move =
                (right * Input.GetAxis("Mouse X")) +
                (forward * Input.GetAxis("Mouse Y"));

            transform.position += move * moveSpeed;

            lockedPosition = transform.position;
        }

        if (Input.mouseScrollDelta.y != 0)
        {
            float scaleSpeed = 0.1f;
            transform.localScale += Vector3.one * Input.mouseScrollDelta.y * scaleSpeed;
        }
    }

    void HandleTouchMovement()
    {
        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Moved)
            {
                float moveSpeed = 0.001f;

                Vector3 right = cameraTransform.right;
                Vector3 forward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;

                Vector3 move =
                    (right * touch.deltaPosition.x) +
                    (forward * touch.deltaPosition.y);

                transform.position += move * moveSpeed;

                lockedPosition = transform.position;
            }
        }

        if (Input.touchCount == 2)
        {
            Touch t1 = Input.GetTouch(0);
            Touch t2 = Input.GetTouch(1);

            float currentDist = Vector2.Distance(t1.position, t2.position);
            float prevDist = Vector2.Distance(t1.position - t1.deltaPosition,
                                              t2.position - t2.deltaPosition);

            if (prevDist > 0)
            {
                float delta = currentDist / prevDist;
                transform.localScale *= delta;
            }
        }
    }
}