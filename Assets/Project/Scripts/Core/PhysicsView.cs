using UnityEngine;

public class PhysicsView : MonoBehaviour
{
    private PhysicsBody mybody;
    [SerializeField]private float bodyMass;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mybody = new PhysicsBody(this.transform.position, 0.5f, bodyMass);
        PhysicsSimulation.Instance.RegisterBody(mybody);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = mybody.position;
    }
}
