using UnityEngine;

public class PickupController : MonoBehaviour
{
    // Update is called once per frame
    private int sign = 1;
    void Update()
    {
        transform.Rotate(new Vector3(15, 30, 20) * Time.deltaTime);

        transform.position += new Vector3(0, sign * 0.25f, 0) * Time.deltaTime;

        if (transform.position.y >= 0.8 || transform.position.y <= 0.5)
            sign *= -1;

    }
}
