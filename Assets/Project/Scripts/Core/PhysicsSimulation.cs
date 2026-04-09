using UnityEngine;
using System.Collections.Generic;

public class PhysicsSimulation : MonoBehaviour
{
    public static PhysicsSimulation Instance;
    private List<PhysicsBody> allBodies = new List<PhysicsBody>();
    private float accumulator = 0f;

    [SerializeField] private PhysicsSettings settings;
    private SpatialGrid spatialGrid;

    [Header("Debug Tools")]
    public bool isPaused = false;
    public bool stepOnce = false;
    public bool drawGrid = false;

    private void Awake()
    {
        Instance = this;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spatialGrid = new SpatialGrid(settings.cellSize);
    }

    // Update is called once per frame
    void Update()
    {
        if (isPaused && !stepOnce) return;
        accumulator = accumulator + Time.deltaTime;

        while(accumulator>= settings.fixedTimeStamp)
        {
            SimulateStep(settings.fixedTimeStamp);
            accumulator -= settings.fixedTimeStamp;

            if (stepOnce)
            {
                stepOnce = false;
                break;
            }
        }
    }

    public void RegisterBody(PhysicsBody body)
    {
        allBodies.Add(body);
    }

    public void SimulateStep(float dt)
    {
        spatialGrid.Clear();
        foreach (var body in allBodies) spatialGrid.Add(body);

        foreach (PhysicsBody body in allBodies)
        {
            Vector3 force = settings.gravity;
            Vector3 accelration = force;

            if(body.isSleeping && accelration.magnitude > 0.01f)
            {
                
                if (!IsSupported(body))
                {
                    body.WakeUp();
                }
            }

            if (body.isSleeping) continue;


            body.velocity += settings.gravity * dt;
            body.position += body.velocity * dt;

            foreach(var plane in settings.boundaries)
            {
                float distance = Vector3.Dot(body.position - plane.point, plane.normal);
                if(distance < body.radius)
                {
                    //if speher is clipping through plane, adjust it to top of the plane.
                    float pentrationDepth = body.radius - distance;
                    body.position += plane.normal * pentrationDepth;

                    //if body has velocity, multiply it in the direction of normal of plane
                    float velocityDot = Vector3.Dot(body.velocity,plane.normal);

                    if (velocityDot < 0)
                    {
                        if (Mathf.Abs(velocityDot) > settings.stopBouncingThreshold)
                        {
                            body.velocity = (body.velocity - 2 * velocityDot * plane.normal) * settings.restitution;
                            //|  actual formula                                |    |Multiplied restitution to match body property  
                        }
                        else
                        {
                            // Stop the velocity component along the normal
                            body.velocity -= velocityDot * plane.normal;
                        }
                    }
                }
            }
            //SpeherColision

            foreach (var bodyA in allBodies)
            {
                if (bodyA.isSleeping) continue;

                Vector3Int cell = spatialGrid.GetCell(bodyA.position);
                for (int x = -1; x <= 1; x++)
                {
                    for (int y = -1; y <= 1; y++)
                    {
                        for (int z = -1; z <= 1; z++)
                        {
                            Vector3Int neighborCell = cell + new Vector3Int(x, y, z);
                            var bodiesInCell = spatialGrid.GetBodiesInCell(neighborCell);

                            if (bodiesInCell == null) continue;

                            foreach (var bodyB in bodiesInCell)
                            {
                                // Important: Don't check the same body against itself
                                if (bodyA == bodyB) continue;

                                HandleSphereCollision(bodyA, bodyB);
                            }

                        }
                    }
                }
            }
        }
    }

    public bool IsSupported(PhysicsBody body)
    {
        foreach(var plane in settings.boundaries)
        {
            float dist = Vector3.Dot(body.position - plane.point, plane.normal);
            if (dist <= body.radius+0.001f) return true;
        }
        return false;
    }

    public void TriggerStep()
    {
        isPaused = true;
        stepOnce = true;
    }
    public void HandleSphereCollision(PhysicsBody a, PhysicsBody b)
    {
        Vector3 relativePos = a.position - b.position;
        float distance = relativePos.magnitude;
        float minDistance = a.radius + b.radius;
        float totalInvMass = a.mass + b.mass;
        //clipping
        if ( totalInvMass>0 &&distance < minDistance)
        {
            //if clipping Push them apart
            Vector3 collisionNormal = relativePos.normalized;
            float penetration = minDistance - distance;
            Vector3 moveVector = collisionNormal * (penetration / totalInvMass);
            // Push each away by half the penetration (assuming equal mass)
            a.position += moveVector * a.invMass;
            b.position -= moveVector * a.invMass;

            // 2. Dynamic Resolution: The Impulse (The Bounce)
            ResolveImpulse(a, b, collisionNormal);
        }
    }

    private void ResolveImpulse(PhysicsBody a, PhysicsBody b, Vector3 normal)
    {
        // Find how fast they are moving towards each other
        Vector3 relativeVelocity = a.velocity - b.velocity;
        float velocityAlongNormal = Vector3.Dot(relativeVelocity, normal);

        // If they are already moving apart, don't bounce (prevents "sticky" collisions)
        if (velocityAlongNormal > 0) return;

        // The Impulse Magnitude (Simplified for equal mass)
        // Formula: -(1 + restitution) * velAlongNormal / (1/massA + 1/massB)
        float e = settings.restitution;
        float j = -(1 + e) * velocityAlongNormal;
        j /=(a.invMass+b.invMass); // Divided by (1/mass + 1/mass) where mass = 1

        Vector3 impulse = j * normal;

        // Apply the impulse to change velocities
        a.velocity += impulse* a.invMass;
        b.velocity -= impulse* b.invMass;

        // Wake them up if they were sleeping!
        a.isSleeping = false;
        b.isSleeping = false;
    }
    private void OnDrawGizmos()
    {
        if (settings == null || settings.boundaries == null) return;

        Gizmos.color = Color.cyan;
        foreach (var plane in settings.boundaries)
        {
            // 1. Draw the "Center" of the plane
            Gizmos.DrawSphere(plane.point, 0.1f);

            // 2. Draw the Normal (The direction it faces)
            Gizmos.DrawRay(plane.point, plane.normal * 2f);

            // 3. Draw a "Grid" to represent the surface
            // We create a rotation that faces the normal
            Quaternion rotation = Quaternion.LookRotation(plane.normal);
            Matrix4x4 matrix = Matrix4x4.TRS(plane.point, rotation, Vector3.one);
            Gizmos.matrix = matrix;

            // Draw a semi-transparent cube flattened to look like a sheet
            Gizmos.color = new Color(0, 1, 1, 0.2f);
            Gizmos.DrawCube(Vector3.zero, new Vector3(10, 10, 0.01f));

            // Reset matrix so it doesn't mess up other gizmos
            Gizmos.matrix = Matrix4x4.identity;
        }

        if (!drawGrid || spatialGrid == null) return;

        Gizmos.color = new Color(1, 1, 1, 0.1f); // Faint white for the grid
        float s = settings.cellSize;

        foreach (var cellVector in spatialGrid.GetActiveCells())
        {
            Vector3 center = spatialGrid.GetCellCenter(cellVector);

            // Draw the wire frame of the cell
            Gizmos.DrawWireCube(center, Vector3.one * s);

            // Optional: Highlight cells that have more than 1 object (Potential Collisions)
            var bodies = spatialGrid.GetBodiesInCell(cellVector);
            if (bodies != null && bodies.Count > 1)
            {
                Gizmos.color = new Color(1, 0, 0, 0.2f); // Light Red
                Gizmos.DrawCube(center, Vector3.one * s);
                Gizmos.color = new Color(1, 1, 1, 0.1f);
            }
        }
    }

}
