using UnityEngine;

public class Player : MonoBehaviour
{
    public static Player Instance;
    private MaskType maskType;

    private bool hasRed;
    private bool hasYellow;
    private bool hasBlue;

    private SpriteRenderer sr;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();

        UpdatePlayerColor();
    }

    public void AddMask(MaskType type)
    {
        if (type == MaskType.Red) hasRed = true;
        if (type == MaskType.Yellow) hasYellow = true;
        if (type == MaskType.Blue) hasBlue = true;

        UpdatePlayerColor();
    }

    public void RemoveMask(MaskType type)
    {
        if (type == MaskType.Red) hasRed = false;
        if (type == MaskType.Yellow) hasYellow = false;
        if (type == MaskType.Blue) hasBlue = false;

        UpdatePlayerColor();
    }

    void UpdatePlayerColor()
    {
        if (hasRed && hasYellow && hasBlue)
        {
            sr.color = Color.white;
        }
        else if (hasRed && hasYellow)
        {
            sr.color = new Color(1f, 0.5f, 0f); // orange
            maskType = MaskType.Orange;
        }
        else if (hasBlue && hasYellow)
        {

            sr.color = Color.green;
            maskType = MaskType.Green;
        }
        else if (hasRed && hasBlue)
        {
            sr.color = new Color(0.5f, 0f, 0.5f); // purple
            maskType = MaskType.Purple;
        }
        else if (hasRed)
        {
            sr.color = Color.red;
            maskType = MaskType.Red;
        }
        else if (hasYellow)
        {
            sr.color = Color.yellow;
            maskType = MaskType.Yellow;
        }
        else if (hasBlue)
        {
            sr.color = Color.blue;
            maskType = MaskType.Blue;
        }
        else
        {
            sr.color = Color.white;
            maskType = MaskType.White;
        }
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            SpriteRenderer enemySR = collision.GetComponent<SpriteRenderer>();
            Debug.Log("Player hit by enemy!");
            if (sr.color == enemySR.color)
            {
                Debug.Log("Colors match! Enemy defeated.");
                Destroy(collision.gameObject);
            }
            else
            {
                Debug.Log("Colors do not match! Player takes damage.");
                // Implement player damage logic here
            }

        }
        else if (collision.CompareTag("Bullet"))
        {
            Bullet bullet = collision.GetComponent<Bullet>();
            if(maskType.Equals(bullet.bulletType))             {
                Debug.Log("Bullet color matches player mask! Bullet deflected.");
            }
            else
            {
                Debug.Log("Bullet color does not match player mask! Player takes damage.");
                // Implement player damage logic here
                Destroy(collision.gameObject);
            }
        }
    }
}
