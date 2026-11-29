using UnityEngine;

public class Colision_stage2_unit : MonoBehaviour
{
    private RoadObject2D roadObject;

    private void Awake()
    {
        roadObject = GetComponent<RoadObject2D>();
    }

    private void Update()
    {
		roadObject.MoveDepth(RoadSpace2D.Autospeed);

        if (CUtility.IsOut(transform.position))
        {
            Destroy(gameObject);
        }
    }
}
