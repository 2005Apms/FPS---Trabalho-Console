using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Diagnostics;

public class PlayerShooter : MonoBehaviour
{
    [Tooltip("A câmera do jogador de onde o tiro vai sair")]
    public Camera playerCamera;

    [Tooltip("Marque para usar o BVH. Desmarque para usar a Força Bruta.")]
    public bool useBVH = true;

    private BVHNode[] allEnemies;

    void Start()
    {
        allEnemies = FindObjectsOfType<BVHNode>();
    }

    void Update()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));

        Stopwatch sw = new Stopwatch();
        sw.Start();

        bool hitSomething = false;
        float closestDistance = Mathf.Infinity;
        GameObject hitObject = null;

        if (useBVH)
        {
            foreach (BVHNode enemy in allEnemies)
            {
                RaycastHit tempHit;
                if (enemy.CheckHitBVH(ray, out tempHit))
                {
                    if (tempHit.distance < closestDistance)
                    {
                        closestDistance = tempHit.distance;
                        hitObject = tempHit.collider.gameObject;
                        hitSomething = true;
                    }
                }
            }
        }
        else
        {
            foreach (BVHNode enemy in allEnemies)
            {
                foreach (Collider part in enemy.bodyParts)
                {
                    RaycastHit tempHit;
                    if (part.Raycast(ray, out tempHit, Mathf.Infinity))
                    {
                        if (tempHit.distance < closestDistance)
                        {
                            closestDistance = tempHit.distance;
                            hitObject = part.gameObject;
                            hitSomething = true;
                        }
                    }
                }
            }
        }

        sw.Stop();

        if (hitSomething)
        {
            UnityEngine.Debug.Log($"Acertou: {hitObject.name} | Usou BVH? {useBVH} | Tempo: {sw.Elapsed.TotalMilliseconds} ms");
        }
        else
        {
            UnityEngine.Debug.Log($"Tiro no vazio. | Usou BVH? {useBVH} | Tempo: {sw.Elapsed.TotalMilliseconds} ms");
        }
    }
}