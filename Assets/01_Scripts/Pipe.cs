using UnityEngine;

public class Pipe : MonoBehaviour
{
    public bool enableMove;
    public float moveSpeed;
    public float destroyXPosition;

    private void Update()
    {
        transform.Translate(translation:Vector3.left * moveSpeed * Time.deltaTime);

        if (transform.position.x < destroyXPosition)
        {
            Destroy(gameObject);
        }
    }
}
