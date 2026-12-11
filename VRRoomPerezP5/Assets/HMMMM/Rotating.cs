using UnityEngine;

public class Rotating : MonoBehaviour
{
    public float rotationSpeed;
    public GameObject reticle;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
    }
}
