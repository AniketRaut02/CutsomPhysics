using UnityEngine;

public class PhysicsBody
{
    public Vector3 position;
    public Vector3 velocity;
    public float radius;
    public float mass = 1f;
    public float invMass => mass>0 ?1f/mass:0f;
    public bool isSleeping = false;

    public PhysicsBody(Vector3 pos, float rad, float startMass)
    {
        position = pos;
        radius = rad;
        mass = startMass;
        velocity = Vector3.zero;
    }

    public void WakeUp()
    {
        isSleeping = false;
    }
}
