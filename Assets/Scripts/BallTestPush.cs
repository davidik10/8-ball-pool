using UnityEngine;

public class BallTestPush : MonoBehaviour
{
    [SerializeField] private float force = 5f;
    private Rigidbody rb;

    private void Start()
    {
        Invoke("pushCueBall",2f);
    }

    void pushCueBall() {
        rb = GetComponent<Rigidbody>();
        rb.AddForce(Vector3.forward * force, ForceMode.Impulse);
    }
}
