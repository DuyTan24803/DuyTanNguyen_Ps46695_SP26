using UnityEngine;
using System.Collections.Generic;

[AddComponentMenu("Dynamic Bone/Dynamic Skirt")]
public class DynamicSkirt : MonoBehaviour
{
    public List<Transform> skirtRoots; // danh sách các root xương váy
    public float updateRate = 60f;
    [Range(0, 1)] public float damping = 0.2f;
    [Range(0, 1)] public float stiffness = 0.3f;
    [Range(0, 1)] public float elasticity = 0.2f;
    public Vector3 gravity = new Vector3(0, -0.98f, 0);
    public List<DynamicBoneCollider> colliders;

    class SkirtParticle
    {
        public Transform transform;
        public int parentIndex;
        public Vector3 position;
        public Vector3 prevPosition;
        public Vector3 initLocalPos;
        public Quaternion initLocalRot;
    }

    List<SkirtParticle> particles = new List<SkirtParticle>();

    void Start()
    {
        SetupParticles();
    }

    void LateUpdate()
    {
        UpdateSkirtPhysics(Time.deltaTime);
    }

    void SetupParticles()
    {
        particles.Clear();
        foreach (var root in skirtRoots)
        {
            AppendParticles(root, -1);
        }
    }

    void AppendParticles(Transform t, int parentIndex)
    {
        SkirtParticle p = new SkirtParticle();
        p.transform = t;
        p.parentIndex = parentIndex;
        p.position = p.prevPosition = t.position;
        p.initLocalPos = t.localPosition;
        p.initLocalRot = t.localRotation;
        particles.Add(p);

        int index = particles.Count - 1;
        for (int i = 0; i < t.childCount; i++)
        {
            AppendParticles(t.GetChild(i), index);
        }
    }

    void UpdateSkirtPhysics(float deltaTime)
    {
        // Verlet integration
        foreach (var p in particles)
        {
            if (p.parentIndex >= 0)
            {
                Vector3 v = p.position - p.prevPosition;
                p.prevPosition = p.position;
                p.position += v * (1 - damping) + gravity * deltaTime;
            }
            else
            {
                p.prevPosition = p.position;
                p.position = p.transform.position;
            }
        }

        // Shape giữ độ dài và va chạm
        for (int i = 1; i < particles.Count; i++)
        {
            SkirtParticle p = particles[i];
            SkirtParticle parent = particles[p.parentIndex];

            float restLen = (parent.transform.position - p.transform.position).magnitude;
            Vector3 dir = p.position - parent.position;
            float len = dir.magnitude;
            if (len > 0)
            {
                p.position = parent.position + dir * (restLen / len);
            }

            // xử lý va chạm
            if (colliders != null)
            {
                foreach (var c in colliders)
                {
                    if (c != null && c.enabled)
                        c.Collide(ref p.position, 0.05f); // bán kính nhỏ cho váy
                }
            }
        }

        // Apply lại vào transform
        foreach (var p in particles)
        {
            if (p.transform != null)
                p.transform.position = p.position;
        }
    }
}
