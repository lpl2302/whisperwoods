using System.Collections.Generic;
using UnityEngine;

public class SoftBodyDeformer : MonoBehaviour
{
    [Header("Soft Body Settings")]
    public float stiffness = 20f;
    public float damping = 6f;
    public float movementWobble = 0.03f;
    public float maxDeformation = 0.4f;

    [Header("Collision Deformation")]
    public float collisionForce = 0.2f;
    public float collisionRadius = 1f;

    private class SoftMesh
    {
        public MeshFilter meshFilter;
        public Mesh mesh;
        public Vector3[] originalVertices;
        public Vector3[] deformedVertices;
        public Vector3[] vertexVelocities;
    }

    private readonly List<SoftMesh> softMeshes = new List<SoftMesh>();

    private Vector3 lastPosition;
    private Vector3 lastVelocity;
    private bool isReady;

    void Awake()
    {
        MeshFilter[] meshFilters = GetComponentsInChildren<MeshFilter>();

        foreach (MeshFilter meshFilter in meshFilters)
        {
            if (meshFilter.sharedMesh == null)
            {
                continue;
            }

            SoftMesh softMesh = new SoftMesh();

            softMesh.meshFilter = meshFilter;
            softMesh.mesh = Instantiate(meshFilter.sharedMesh);
            softMesh.mesh.MarkDynamic();

            meshFilter.mesh = softMesh.mesh;

            softMesh.originalVertices = softMesh.mesh.vertices;
            softMesh.deformedVertices = (Vector3[])softMesh.originalVertices.Clone();
            softMesh.vertexVelocities = new Vector3[softMesh.originalVertices.Length];

            softMeshes.Add(softMesh);
        }

        if (softMeshes.Count == 0)
        {
            Debug.LogWarning("SoftBodyDeformer found no child meshes on " + gameObject.name);
            enabled = false;
            return;
        }

        lastPosition = transform.position;
        isReady = true;
    }

    void Update()
    {
        if (!isReady)
        {
            return;
        }

        float deltaTime = Time.deltaTime;

        if (deltaTime <= 0f)
        {
            return;
        }

        Vector3 currentVelocity = (transform.position - lastPosition) / deltaTime;
        Vector3 acceleration = (currentVelocity - lastVelocity) / deltaTime;
        Vector3 localAcceleration = transform.InverseTransformDirection(acceleration);

        foreach (SoftMesh softMesh in softMeshes)
        {
            UpdateSoftMesh(softMesh, localAcceleration, deltaTime);
        }

        lastPosition = transform.position;
        lastVelocity = currentVelocity;
    }

    void UpdateSoftMesh(SoftMesh softMesh, Vector3 localAcceleration, float deltaTime)
    {
        for (int i = 0; i < softMesh.deformedVertices.Length; i++)
        {
            Vector3 displacement = softMesh.deformedVertices[i] - softMesh.originalVertices[i];

            Vector3 springForce = -displacement * stiffness;
            Vector3 dampingForce = -softMesh.vertexVelocities[i] * damping;
            Vector3 wobbleForce = -localAcceleration * movementWobble;

            Vector3 totalForce = springForce + dampingForce + wobbleForce;

            softMesh.vertexVelocities[i] += totalForce * deltaTime;
            softMesh.deformedVertices[i] += softMesh.vertexVelocities[i] * deltaTime;

            Vector3 offset = softMesh.deformedVertices[i] - softMesh.originalVertices[i];

            if (offset.magnitude > maxDeformation)
            {
                softMesh.deformedVertices[i] = softMesh.originalVertices[i] + offset.normalized * maxDeformation;
            }
        }

        softMesh.mesh.vertices = softMesh.deformedVertices;
        softMesh.mesh.RecalculateNormals();
        softMesh.mesh.RecalculateBounds();
    }

    void OnCollisionEnter(Collision collision)
    {
        ApplyCollisionDeformation(collision);
    }

    void OnCollisionStay(Collision collision)
    {
        ApplyCollisionDeformation(collision);
    }

    void ApplyCollisionDeformation(Collision collision)
    {
        if (!isReady)
        {
            return;
        }

        float impactStrength = collision.relativeVelocity.magnitude * collisionForce;

        foreach (ContactPoint contact in collision.contacts)
        {
            AddDeformingForce(contact.point, contact.normal * impactStrength);
        }
    }

    void AddDeformingForce(Vector3 worldPoint, Vector3 worldForce)
    {
        foreach (SoftMesh softMesh in softMeshes)
        {
            for (int i = 0; i < softMesh.deformedVertices.Length; i++)
            {
                Vector3 worldVertex = softMesh.meshFilter.transform.TransformPoint(softMesh.deformedVertices[i]);
                float distance = Vector3.Distance(worldPoint, worldVertex);

                if (distance > collisionRadius)
                {
                    continue;
                }

                float forceFalloff = 1f - distance / collisionRadius;
                Vector3 localForce = softMesh.meshFilter.transform.InverseTransformDirection(worldForce * forceFalloff);

                softMesh.vertexVelocities[i] += localForce;
            }
        }
    }
}
