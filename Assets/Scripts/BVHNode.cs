using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BVHNode : MonoBehaviour
{
    public Bounds rootBounds;

    public Collider[] bodyParts;

    void Start()
    {
        bodyParts = GetComponentsInChildren<Collider>();
        CalculateBounds();
    }

    void CalculateBounds()
    {
        if (bodyParts.Length == 0) return;

        rootBounds = bodyParts[0].bounds;

        for (int i = 1; i < bodyParts.Length; i++)
        {
            rootBounds.Encapsulate(bodyParts[i].bounds);
        }
    }

    public bool CheckHitBVH(Ray ray, out RaycastHit finalHit)
    {
        finalHit = new RaycastHit();
        float distanceToRoot = 0f;

        if (rootBounds.IntersectRay(ray, out distanceToRoot))
        {
            float closestDistance = Mathf.Infinity;
            bool hitSomething = false;

            foreach (Collider part in bodyParts)
            {
                RaycastHit tempHit;
                if (part.Raycast(ray, out tempHit, Mathf.Infinity))
                {
                    if (tempHit.distance < closestDistance)
                    {
                        closestDistance = tempHit.distance;
                        finalHit = tempHit;
                        hitSomething = true;
                    }
                }
            }
            return hitSomething;
        }

        return false;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(rootBounds.center, rootBounds.size);

        if (bodyParts != null)
        {
            Gizmos.color = Color.yellow;
            foreach (Collider part in bodyParts)
            {
                if (part != null)
                {
                    Gizmos.DrawWireCube(part.bounds.center, part.bounds.size);
                }
            }
        }
    }
}
