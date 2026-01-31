using UnityEngine;

public class PlayerMovementKeyboard : MonoBehaviour
{
    public float speed = 8f;

    private Camera cam;
    private float minX, maxX, minY, maxY;

    void Start()
    {
        cam = Camera.main;
        CalculateBounds();
    }

    void Update()
    {
        MovePlayer();
    }

    void CalculateBounds()
    {
        Vector3 bottomLeft = cam.ViewportToWorldPoint(new Vector3(0, 0, cam.nearClipPlane));
        Vector3 topRight = cam.ViewportToWorldPoint(new Vector3(1, 1, cam.nearClipPlane));

        minX = bottomLeft.x;
        maxX = topRight.x;
        minY = bottomLeft.y;
        maxY = topRight.y;
    }

    void MovePlayer()
    {
        float x = Input.GetAxisRaw("Horizontal"); // A/D or Left/Right
        float y = Input.GetAxisRaw("Vertical");   // W/S or Up/Down

        Vector3 move = new Vector3(x, y, 0f).normalized * speed * Time.deltaTime;
        transform.position += move;

        ClampPosition();
    }

    void ClampPosition()
    {
        Vector3 pos = transform.position;

        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.y = Mathf.Clamp(pos.y, minY, maxY);

        transform.position = pos;
    }
}
