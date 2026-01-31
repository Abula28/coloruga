using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;


public enum MaskType
{
    Red,
    Yellow,
    Blue,
    Green,
    Orange,
    Purple,
    White
}

public class MaskPickup : MonoBehaviour
{
    public MaskType maskType;
    public KeyCode activationKey;

    public float minSpeed = 3f;
    public float maxSpeed = 25f;

    private SpriteRenderer maskRenderer;
    private Vector3 startPosition;

    private bool isMoving = false;
    private bool isEquipped = false;

    void Start()
    {
        startPosition = transform.position;

        if (Player.Instance == null)
        {
            Debug.LogError("Player.Instance is NULL!");
            return;
        }

        maskRenderer = GetComponent<SpriteRenderer>();
        maskRenderer.color = GetColorFromType(maskType);
    }

    void Update()
    {
        if (Input.GetKeyDown(activationKey) && !isMoving)
        {
            if (!isEquipped)
                StartCoroutine(MoveToPlayer());
            else
                StartCoroutine(MoveBackToPlace());
        }
    }

    IEnumerator MoveToPlayer()
    {
        isMoving = true;

        Vector3 target = Player.Instance.transform.position;

        while (Vector3.Distance(transform.position, target) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(transform.position, target, maxSpeed * Time.deltaTime);
            yield return null;
        }

        maskRenderer.enabled = false;
        isEquipped = true;

        Player.Instance.AddMask(maskType);

        isMoving = false;
    }

    IEnumerator MoveBackToPlace()
    {
        isMoving = true;

        Vector3 target = startPosition;

        while (Vector3.Distance(transform.position, target) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(transform.position, target, maxSpeed * Time.deltaTime);
            yield return null;
        }

        Player.Instance.RemoveMask(maskType);

        maskRenderer.enabled = true;
        isEquipped = false;
        isMoving = false;
    }

    Color GetColorFromType(MaskType type)
    {
        switch (type)
        {
            case MaskType.Red: return Color.red;
            case MaskType.Yellow: return Color.yellow;
            case MaskType.Blue: return Color.blue;
            default: return Color.white;
        }
    }
}