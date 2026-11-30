using UnityEngine;

[CreateAssetMenu(menuName = "Steal An Egg/Sky Theme", fileName = "SkyTheme")]
public sealed class SkyTheme : ScriptableObject
{
    [Header("Colors over the day (0 = midnight, 0.5 = noon)")]
    [SerializeField] private Gradient sunColor = new Gradient();
    [SerializeField] private Gradient skyTop = new Gradient();
    [SerializeField] private Gradient skyHorizon = new Gradient();
    [SerializeField] private Gradient skyBottom = new Gradient();
    [SerializeField] private Gradient ambientSky = new Gradient();
    [SerializeField] private Gradient ambientEquator = new Gradient();
    [SerializeField] private Gradient ambientGround = new Gradient();
    [SerializeField] private Gradient fogColor = new Gradient();
    [SerializeField] private Gradient cloudColor = new Gradient();

    [Header("Moon")]
    [SerializeField] private Color moonColor = new Color(1f, 0.62f, 0.22f);
    [Range(0.5f, 15f)] [SerializeField] private float moonSizeDegrees = 8f;
    [Range(-180f, 180f)] [SerializeField] private float moonYaw = 60f;
    [Range(0f, 80f)] [SerializeField] private float moonElevation = 22f;
    [SerializeField] private Color moonHaloColor = new Color(1f, 0.45f, 0.1f);
    [Min(0f)] [SerializeField] private float moonHaloStrength = 1f;

    [Header("Stars & Clouds")]
    [Range(0f, 1f)] [SerializeField] private float minStars = 0.6f;
    [Range(0f, 1f)] [SerializeField] private float cloudCover = 0.35f;
    [Range(0f, 1f)] [SerializeField] private float cloudOpacity = 0.85f;

    [Header("Swirl")]
    [SerializeField] private float swirlSpeed = 0.3f;
    [SerializeField] private float swirlTwist = 3f;
    [SerializeField] private float swirlInflow = 0f;

    public Gradient SunColor => sunColor;
    public Gradient SkyTop => skyTop;
    public Gradient SkyHorizon => skyHorizon;
    public Gradient SkyBottom => skyBottom;
    public Gradient AmbientSky => ambientSky;
    public Gradient AmbientEquator => ambientEquator;
    public Gradient AmbientGround => ambientGround;
    public Gradient FogColor => fogColor;
    public Gradient CloudColor => cloudColor;
    public Color MoonColor => moonColor;
    public float MoonSizeDegrees => moonSizeDegrees;
    public Vector3 MoonDirection => Quaternion.Euler(-moonElevation, moonYaw, 0f) * Vector3.forward;
    public Color MoonHalo => new Color(moonHaloColor.r, moonHaloColor.g, moonHaloColor.b, moonHaloStrength);
    public float MinStars => minStars;
    public float CloudCover => cloudCover;
    public float CloudOpacity => cloudOpacity;
    public Vector4 Swirl => new Vector4(swirlSpeed, swirlTwist, swirlInflow, 1f);
}
