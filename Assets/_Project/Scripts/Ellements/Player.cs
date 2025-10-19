using UnityEngine;

public class Player : MonoBehaviour
{
    private void Update()
    {
        var xPos = (Input.mousePosition / 1080f * 4f).x - 2;

        transform.position = new Vector3(xPos, -4, 0);
    }
}