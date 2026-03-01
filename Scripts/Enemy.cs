using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 5f;
    public Transform[] points;
    public SpriteRenderer sr;
    private int hits = 0;

    private int i;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        transform.position = points[0].position;
    }

    // Update is called once per frame
    void Update()
    {
        if (Vector2.Distance(transform.position,points[i].position) < 0.25f)
        {
            i++;
            if(i >= points.Length) i = 0;
        }
        transform.position = Vector2.MoveTowards(transform.position,points[i].position,speed * Time.deltaTime);

        sr.flipX = transform.position.x < points[i].position.x;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Bullet")
        {
            hits++;
            if(hits >= 3)
            {
                Destroy(transform.parent.gameObject);
            }
        }
    }
}
