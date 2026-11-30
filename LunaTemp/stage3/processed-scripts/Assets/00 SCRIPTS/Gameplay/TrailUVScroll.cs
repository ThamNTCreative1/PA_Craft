using UnityEngine;

[RequireComponent(typeof(Renderer))]
public sealed class TrailUVScroll : MonoBehaviour
{
    [SerializeField] private Renderer targetRenderer;
    [SerializeField] private int materialId;
    [SerializeField] private float scrollSpeedX;
    [SerializeField] private float scrollSpeedY;

    private Material[] _instances;
    private Material _material;
    private Vector2 _baseOffset;
    private Vector2 _scroll;

    public int MaterialId => materialId;
    public float ScrollSpeedX => scrollSpeedX;
    public float ScrollSpeedY => scrollSpeedY;

    private void Start()
    {
        // renderer.materials clones the shared materials, so scrolling never touches the asset.
        _instances = targetRenderer.materials;
        if (materialId < 0 || materialId >= _instances.Length)
        {
            Debug.LogWarning($"{nameof(TrailUVScroll)}: materialId {materialId} out of range on {name}.", this);
            enabled = false;
            return;
        }

        _material = _instances[materialId];
        _baseOffset = _material.mainTextureOffset;
    }

    private void Update()
    {
        // Wrap to [0, 1) so the offset never grows large enough to lose float precision.
        _scroll.x = Mathf.Repeat(_scroll.x + scrollSpeedX * Time.deltaTime, 1f);
        _scroll.y = Mathf.Repeat(_scroll.y + scrollSpeedY * Time.deltaTime, 1f);
        _material.mainTextureOffset = _baseOffset + _scroll;
    }

    private void OnDestroy()
    {
        if (_instances == null)
            return;

        foreach (var material in _instances)
        {
            if (material != null)
                Destroy(material);
        }
    }
}
