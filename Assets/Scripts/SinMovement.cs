using UnityEngine;

public class SinPlatform : MonoBehaviour
{
    public enum Axis
    {
        X,
        Y,
        Z
    }

    [SerializeField] private Axis axisDirection = Axis.Z;

    [SerializeField] private float amplitude = 2f;   // the up and down (at 2f, it seems to move about 4 on the y, 2 up 2 down. Independent on frequency.)
    [SerializeField] private float frequency = 1f;   // how fast it moves (this 
    [SerializeField] private float offset = 0f;      // base offset

    private Vector3 startPos;
    public Vector3 movementPerFrame;
    public Vector3 movementPerSecond;
    private Vector3 lastPos;

    void Start()
    {
        startPos = transform.position;
        lastPos = startPos;
    }

    void Update()
    {
        float sinMovement = Mathf.Sin(Time.time * frequency) * amplitude;
        // time.time is what makes the sin wave move, frequency multiplyer makes it faster.
        // Mathf.Sin gives us between -1 and 1, multiplying by amplitude at the end means it reaches higher and lower.

        Vector3 newPos = startPos;

        switch (axisDirection)
        {
            case Axis.X:
                newPos.x = startPos.x + offset + sinMovement;
                break;

            case Axis.Y:
                newPos.y = startPos.y + offset + sinMovement;
                break;

            case Axis.Z:
                newPos.z = startPos.z + offset + sinMovement;
                break;
        }

        transform.position = newPos;
    }

    void LateUpdate()
    {
        movementPerFrame = transform.position - lastPos; // use this for platform logic
        movementPerSecond = movementPerFrame / Time.deltaTime; // pretty sure this is why the player stops inheriting movement when it switches directions, too late to fix.
        lastPos = transform.position;
    }

    // amplitude represents the coefficient we are multiplying the whole thing by
    // The frequency just multiplies how fast the whole operation goes.
    // The + Offset is the same as writing sin (x) + "_" in desmos, they both flatly add whatever number to the graph.
    //  - which is done in desmos by multiplying x by "_" Time.time is used the same as X like you said on brightspace so it multiplies it by that.
}
