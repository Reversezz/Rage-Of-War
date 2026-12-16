using UnityEngine;


public class Hair : MonoBehaviour
{
    private MeshRenderer _meshRenderer;
    public MeshRenderer MeshRenderer => _meshRenderer;

    private void Awake()
    { if (TryGetComponent(out MeshRenderer meshRendererComponent)) _meshRenderer = meshRendererComponent; }
}