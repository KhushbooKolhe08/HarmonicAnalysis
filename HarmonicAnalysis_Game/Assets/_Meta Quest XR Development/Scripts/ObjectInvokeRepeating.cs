using UnityEngine;

public class ObjectInvokeRepeating : MonoBehaviour
{
    [SerializeField] Transform objSpawnPoint;
    [SerializeField] GameObject obj;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating("CloneObject", 1f, 1f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void CloneObject()
    {
        GameObject g = Instantiate(obj);
        g.transform.position = objSpawnPoint.position;
        g.transform.rotation = objSpawnPoint.rotation;
    }
}
