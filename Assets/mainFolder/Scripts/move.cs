using UnityEngine;

public class move : MonoBehaviour
{
    [SerializeField]private float speed;

    private void Update()
    {
        CheckKey();
    }

    void CheckKey()
    {
        if (Input.GetKey(KeyCode.D))
        {
            this.transform.position += new Vector3(1.0f, 0.0f, 0.0f) * speed * Time.deltaTime;
            this.transform.rotation = new Quaternion(0.0f,0.0f,0.0f,0.0f);
        }
        if (Input.GetKey(KeyCode.A))
        {
            this.transform.position += new Vector3(-1.0f, 0.0f, 0.0f) * speed * Time.deltaTime;
            this.transform.rotation = new Quaternion(0.0f, 180.0f, 0.0f, 0.0f);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Enemy"))
        {
            Application.Quit();
        }
    }
}
