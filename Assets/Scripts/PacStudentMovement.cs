using UnityEngine;

public class PacStudentMovement : MonoBehaviour
{

    
    
        public float speed = 2f;

    private Vector3[] points =
    {
    new Vector3(1f, -1f, 0f),
    new Vector3(6f, -1f, 0f),
    new Vector3(6f, -5f, 0f),
    new Vector3(1f, -5f, 0f)
};

    private int pointIndex;
    private float distanceTravelled;

    private Animator animator;
    private int lastDirection = -1;

    private string[] walkStates =
    {
    "PacStudent_WalkRight",
    "PacStudent_WalkDown",
    "PacStudent_WalkLeft",
    "PacStudent_WalkUp"
};

    void Start()
    {
        transform.position = points[0];
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        distanceTravelled += speed * Time.deltaTime;

        int nextIndex = (pointIndex + 1) % points.Length;
        float length = Vector3.Distance(points[pointIndex], points[nextIndex]);

        while (distanceTravelled >= length)
        {
            distanceTravelled -= length;
            pointIndex = nextIndex;
            nextIndex = (pointIndex + 1) % points.Length;
            length = Vector3.Distance(points[pointIndex], points[nextIndex]);
        }
        if (pointIndex != lastDirection)
        {
            animator.Play(walkStates[pointIndex], 0, 0f);
            lastDirection = pointIndex;
        }

        transform.position = Vector3.Lerp(
            points[pointIndex],
            points[nextIndex],
            distanceTravelled / length
        );
    }
}

    