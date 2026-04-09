using UnityEngine;
using System.Collections.Generic;
[CreateAssetMenu(fileName = "PhysicsSettings", menuName = "CustomPhysics/PhysicsSettings")]
public class PhysicsSettings :ScriptableObject
{
    public Vector3 gravity;
    public float fixedTimeStamp = 0.02f;
    public List<PhysicsPlane> boundaries = new List<PhysicsPlane>();
    public float restitution = 0.8f; // 1.0 for perfect bounce, 0 for no bounce
    public float sleepThreshold = 0.5f;
    public float stopBouncingThreshold = 0.5f;
    public float cellSize = 2f;

}
