using UnityEngine;

public class CoinCollectorGame : MonoBehaviour
{
    public float speed = 5f;
    public int score = 0;

    void Update()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = new Vector3(x, 0, z);

        transform.Translate(move * speed * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Coin"))
        {
            Destroy(other.gameObject);
            score++;
        }
    }

    void OnGUI()
    {
        GUI.Label(
            new Rect(20, 20, 200, 40),
            "Score: " + score
        );
    }
}
