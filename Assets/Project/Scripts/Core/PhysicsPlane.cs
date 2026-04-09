using UnityEngine;

[System.Serializable]
public class PhysicsPlane 
{
    public string name = "wall";
    public Vector3 point;
    public Vector3 normal;

    public PhysicsPlane(Vector3 point, Vector3 normal)
    {
        this.point = point;
        this.normal = normal;
    }
}
