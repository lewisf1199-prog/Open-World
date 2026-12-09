using UnityEngine;

public class Despawn : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   public void DespawnObject()
    {
        Destroy(gameObject);
    }
}
