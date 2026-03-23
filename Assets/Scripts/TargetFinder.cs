using UnityEngine;
using UnityEngine.SocialPlatforms.GameCenter;

public class TargetFinder : MonoBehaviour
{


    [SerializeField] private float searchRadius =20.0f;
    [SerializeField] private LayerMask targetLayerMask;


    private static readonly Collider[] s_ColliderBuffer = new Collider[64];


    public Transform GetTarget()
    {
        Vector3 origin = transform.position;

        int hitCount = Physics.OverlapSphereNonAlloc(origin, searchRadius, s_ColliderBuffer, targetLayerMask);



        if (hitCount == 0) return null;


        Transform nearest = null;
        float bestDistance = float.PositiveInfinity;


        for(int i = 0;i<hitCount;i++)
        {
            Collider col = s_ColliderBuffer[i];

            if (col == null) continue;


            Transform target = col.transform;

            float sqrDistance = (target.position - origin).sqrMagnitude;

            if(sqrDistance <bestDistance)
            {
                bestDistance = sqrDistance;
                nearest = target;
            }
        }

        return nearest;
    }


}
