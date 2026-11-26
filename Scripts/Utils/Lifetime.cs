using UnityEngine;

public class Lifetime : MonoBehaviour
{
    [SerializeField] float lifeTime=1f;

    private void Start()
    {
        Destroy(this.gameObject, lifeTime);
    }
}
