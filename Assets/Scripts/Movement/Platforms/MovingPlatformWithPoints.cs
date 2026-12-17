using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingPlatformWithPoints : MonoBehaviour
{
    Queue<Vector2> realPoints = new Queue<Vector2>();

    [Header("How many points would you like this platform to travel between?")]
    public List<Vector2> points;

    [Header("How fast would you like the platform to go?")]
    public float speed;

    private float maxSpeed;
    private Vector3 posA;

    public bool moveOnTouch = false;
    public Vector2 respawn;

    void Awake()
    {
        respawn = transform.position;
        maxSpeed = speed;

        if (moveOnTouch)
        {
            speed = 0;
        }

        foreach (Vector2 p in points)
        {
            realPoints.Enqueue(p);
        }
    }

    void OnEnable()
    {
        if (realPoints.Count > 0)
        {
            StartCoroutine(movePlatform());
        }
    }

    void OnDisable()
    {
        StopAllCoroutines();
    }

    void FixedUpdate()
    {
        if (realPoints.Count > 0)
        {
            move();
        }
    }

    public IEnumerator movePlatform()
    {
        while (true)
        {
            posA = realPoints.Dequeue();
            realPoints.Enqueue(posA);

            yield return new WaitUntil(isDest);
        }
    }

    public void move()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            posA,
            speed * Time.fixedDeltaTime
        );
    }

    public bool isDest()
    {
        return posA == transform.position;
    }

    private void OnDrawGizmos()
    {
        if (points != null)
        {
            Gizmos.color = Color.black;

            foreach (Vector3 p in points)
            {
                Gizmos.DrawSphere(p, 0.5f);
            }
        }
    }

    public void resetPosition()
    {
        transform.position = respawn;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.GetComponent<IMove>() != null)
        {
            collision.transform.SetParent(transform);
        }

        if (moveOnTouch)
        {
            speed = maxSpeed;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.GetComponent<IMove>() != null)
        {
            if (gameObject.activeInHierarchy &&
                collision.transform.parent == transform)
            {
                collision.transform.SetParent(null);
            }
        }

        if (moveOnTouch)
        {
            speed = 0;
        }
    }
}