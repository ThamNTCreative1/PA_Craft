using UnityEngine;
using UnityEngine.Rendering;

[ExecuteAlways]
[DisallowMultipleComponent]
public sealed class SkyCycle : MonoBehaviour
{
    private const int SunriseHour = 6;

    [Header("Time")]
    [Range(0f, 24f)] [SerializeField] private float timeOfDay = 9f;
    [Range(0f, 24f)] [SerializeField] private float dayStartHour = 7f;
    [Range(0f, 24f)] [SerializeField] private float dayEndHour = 17f;
    [Range(0f, 24f)] [SerializeField] private float nightHour = 0f;
    [Min(0f)] [SerializeField] private float duskSeconds = 5f;

    [Header("References")]
    [SerializeField] private Light sunLight;
    [SerializeField] private Material skyboxMaterial;
    [SerializeField] private Material petMaterial;

    [Header("Orbit")]
    [SerializeField] private float sunYaw = 60f;
    [Range(0f, 60f)] [SerializeField] private float orbitTilt = 30f;

    [Header("Light")]
    [SerializeField] private float sunIntensity = 1.15f;
    [SerializeField] private float moonIntensity = 0.35f;
    [SerializeField] private Color moonColor = new Color(0.6f, 0.7f, 1f);
    [Range(0.5f, 5f)] [SerializeField] private float sunSizeDegrees = 2.2f;
    [Range(0.5f, 5f)] [SerializeField] private float moonSizeDegrees = 1.6f;

    [Header("Colors over the day (0 = midnight, 0.5 = noon)")]
    [SerializeField] private Gradient sunColor = MakeGradient(
        (0f, C(1f, 0.5f, 0.28f)), (0.25f, C(1f, 0.55f, 0.3f)), (0.32f, C(1f, 0.95f, 0.86f)),
        (0.68f, C(1f, 0.95f, 0.86f)), (0.75f, C(1f, 0.5f, 0.28f)), (1f, C(1f, 0.5f, 0.28f)));
    [SerializeField] private Gradient skyTop = DayGradient(
        night: C(0.02f, 0.03f, 0.08f), predawn: C(0.08f, 0.1f, 0.25f), sunrise: C(0.3f, 0.4f, 0.7f),
        day: C(0.27f, 0.52f, 0.9f), sunset: C(0.3f, 0.33f, 0.62f), dusk: C(0.08f, 0.08f, 0.22f));
    [SerializeField] private Gradient skyHorizon = DayGradient(
        night: C(0.06f, 0.08f, 0.16f), predawn: C(0.35f, 0.3f, 0.45f), sunrise: C(1f, 0.62f, 0.4f),
        day: C(0.74f, 0.87f, 0.97f), sunset: C(1f, 0.52f, 0.32f), dusk: C(0.32f, 0.22f, 0.38f));
    [SerializeField] private Gradient skyBottom = DayGradient(
        night: C(0.04f, 0.05f, 0.07f), predawn: C(0.15f, 0.15f, 0.18f), sunrise: C(0.45f, 0.42f, 0.38f),
        day: C(0.58f, 0.68f, 0.55f), sunset: C(0.45f, 0.38f, 0.32f), dusk: C(0.12f, 0.11f, 0.14f));
    [SerializeField] private Gradient ambientSky = DayGradient(
        night: C(0.16f, 0.2f, 0.36f), predawn: C(0.22f, 0.24f, 0.38f), sunrise: C(0.55f, 0.5f, 0.55f),
        day: C(0.66f, 0.78f, 0.9f), sunset: C(0.6f, 0.48f, 0.5f), dusk: C(0.22f, 0.2f, 0.34f));
    [SerializeField] private Gradient ambientEquator = DayGradient(
        night: C(0.11f, 0.13f, 0.22f), predawn: C(0.16f, 0.16f, 0.24f), sunrise: C(0.6f, 0.45f, 0.38f),
        day: C(0.58f, 0.68f, 0.56f), sunset: C(0.62f, 0.42f, 0.32f), dusk: C(0.16f, 0.14f, 0.24f));
    [SerializeField] private Gradient ambientGround = DayGradient(
        night: C(0.06f, 0.06f, 0.08f), predawn: C(0.09f, 0.09f, 0.11f), sunrise: C(0.3f, 0.26f, 0.22f),
        day: C(0.4f, 0.37f, 0.3f), sunset: C(0.32f, 0.25f, 0.2f), dusk: C(0.09f, 0.08f, 0.1f));
    [SerializeField] private bool fogFollowsHorizon = true;

    [Header("Pets")]
    [Min(0f)] [SerializeField] private float petEmissionDay = 0f;
    [Min(0f)] [SerializeField] private float petEmissionNight = 3f;

    [Header("Clouds")]
    [Range(0f, 1f)] [SerializeField] private float cloudCover = 0.45f;
    [Range(0f, 1f)] [SerializeField] private float cloudOpacity = 0.9f;
    [Range(0.1f, 3f)] [SerializeField] private float cloudScale = 0.6f;
    [SerializeField] private Vector2 cloudWind = new Vector2(0.012f, 0.005f);
    [SerializeField] private Gradient cloudColor = DayGradient(
        night: C(0.1f, 0.12f, 0.2f), predawn: C(0.3f, 0.28f, 0.38f), sunrise: C(1f, 0.75f, 0.6f),
        day: C(1f, 1f, 1f), sunset: C(1f, 0.7f, 0.55f), dusk: C(0.3f, 0.25f, 0.35f));

    private static readonly int SkyTopId = Shader.PropertyToID("_DN_SkyTop");
    private static readonly int SkyHorizonId = Shader.PropertyToID("_DN_SkyHorizon");
    private static readonly int SkyBottomId = Shader.PropertyToID("_DN_SkyBottom");
    private static readonly int SunDirId = Shader.PropertyToID("_DN_SunDir");
    private static readonly int MoonDirId = Shader.PropertyToID("_DN_MoonDir");
    private static readonly int SunColorId = Shader.PropertyToID("_DN_SunColor");
    private static readonly int MoonColorId = Shader.PropertyToID("_DN_MoonColor");
    private static readonly int SunSizeId = Shader.PropertyToID("_DN_SunSize");
    private static readonly int MoonSizeId = Shader.PropertyToID("_DN_MoonSize");
    private static readonly int SunGlowId = Shader.PropertyToID("_DN_SunGlow");
    private static readonly int StarsId = Shader.PropertyToID("_DN_Stars");
    private static readonly int StarAngleId = Shader.PropertyToID("_DN_StarAngle");
    private static readonly int CloudColorId = Shader.PropertyToID("_DN_CloudColor");
    private static readonly int CloudParamsId = Shader.PropertyToID("_DN_CloudParams");
    private static readonly int CloudWindId = Shader.PropertyToID("_DN_CloudWind");
    private static readonly int EmissionStrengthId = Shader.PropertyToID("_Emission_Strength");

    private float petEmissionOriginal = -1f;
    public float TimeOfDay
    {
        get => timeOfDay;
        set => timeOfDay = Mathf.Repeat(value, 24f);
    }

    private Vector3 SunDirection
    {
        get
        {
            float angle = (timeOfDay - SunriseHour) / 24f * 360f;
            Vector3 dir = Quaternion.Euler(0f, 0f, angle) * Vector3.right;
            return Quaternion.Euler(0f, sunYaw - 90f, 0f) * Quaternion.Euler(orbitTilt, 0f, 0f) * dir;
        }
    }

    public void SetPhase(bool night, float elapsed, float duration)
    {
        if (night)
        {
            TimeOfDay = Mathf.Lerp(nightHour, HourAfter(dayStartHour, nightHour), Mathf.InverseLerp(0f, duration, elapsed));
            return;
        }

        float duskStart = Mathf.Max(0f, duration - duskSeconds);
        TimeOfDay = elapsed < duskStart
            ? Mathf.Lerp(dayStartHour, HourAfter(dayEndHour, dayStartHour), Mathf.InverseLerp(0f, duskStart, elapsed))
            : Mathf.Lerp(dayEndHour, HourAfter(nightHour, dayEndHour), Mathf.InverseLerp(duskStart, duration, elapsed));
    }

    private static float HourAfter(float hour, float from)
    {
        return hour > from ? hour : hour + 24f;
    }

    private void Reset()
    {
        sunLight = RenderSettings.sun;
    }

    private void OnEnable() => Apply();

    private void LateUpdate()
    {
        Apply();
    }

    private void OnDisable()
    {
        if (petMaterial == null || petEmissionOriginal < 0f) return;
        petMaterial.SetFloat(EmissionStrengthId, petEmissionOriginal);
        petEmissionOriginal = -1f;
    }

    private void ApplyPetEmission(float night)
    {
        if (!Application.isPlaying || petMaterial == null || !petMaterial.HasProperty(EmissionStrengthId)) return;
        if (petEmissionOriginal < 0f) petEmissionOriginal = petMaterial.GetFloat(EmissionStrengthId);
        petMaterial.SetFloat(EmissionStrengthId, Mathf.Lerp(petEmissionDay, petEmissionNight, night));
    }

    private static void SetSkyColor(int property, [Bridge.Ref] Color color)
    {
        // Playworks forwards vector uniforms to WebGL for these sky colors.
        Shader.SetGlobalVector(property, new Vector4(color.r, color.g, color.b, color.a));
    }

    private void Apply()
    {
        float t = timeOfDay / 24f;
        Vector3 sunDir = SunDirection;
        Vector3 moonDir = -sunDir;
        float elevation = sunDir.y;

        float sunFactor = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0f, 0.25f, elevation));
        float moonFactor = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0f, 0.25f, -elevation));
        float night = Mathf.Clamp01((0.05f - elevation) / 0.25f);
        Color sun = sunColor.Evaluate(t);

        if (sunLight != null)
        {
            bool sunUp = elevation >= 0f;
            //sunLight.transform.rotation = Quaternion.LookRotation(sunUp ? -sunDir : -moonDir);
            sunLight.color = sunUp ? sun : moonColor;
            sunLight.intensity = sunUp ? sunIntensity * sunFactor : moonIntensity * moonFactor;
        }

        Color horizon = skyHorizon.Evaluate(t);
        SetSkyColor(SkyTopId, skyTop.Evaluate(t));
        SetSkyColor(SkyHorizonId, horizon);
        SetSkyColor(SkyBottomId, skyBottom.Evaluate(t));
        Shader.SetGlobalVector(SunDirId, sunDir);
        Shader.SetGlobalVector(MoonDirId, moonDir);
        SetSkyColor(SunColorId, sun);
        Color moon = moonColor;
        moon.a = Mathf.Max(night, 0.15f);
        SetSkyColor(MoonColorId, moon);
        Shader.SetGlobalFloat(SunSizeId, Mathf.Cos(sunSizeDegrees * Mathf.Deg2Rad));
        Shader.SetGlobalFloat(MoonSizeId, Mathf.Cos(moonSizeDegrees * Mathf.Deg2Rad));
        Shader.SetGlobalFloat(SunGlowId, 1f - Mathf.Clamp01(Mathf.Abs(elevation) / 0.3f));
        Shader.SetGlobalFloat(StarsId, night);
        Shader.SetGlobalFloat(StarAngleId, t * Mathf.PI * 2f);
        Color clouds = cloudColor.Evaluate(t);
        clouds.a = sunFactor;
        SetSkyColor(CloudColorId, clouds);
        Shader.SetGlobalVector(CloudParamsId, new Vector4(cloudCover, cloudScale, cloudOpacity, 0f));
        Shader.SetGlobalVector(CloudWindId, cloudWind);

        if (skyboxMaterial != null && RenderSettings.skybox != skyboxMaterial)
            RenderSettings.skybox = skyboxMaterial;
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = ambientSky.Evaluate(t);
        RenderSettings.ambientEquatorColor = ambientEquator.Evaluate(t);
        RenderSettings.ambientGroundColor = ambientGround.Evaluate(t);
        if (fogFollowsHorizon)
            RenderSettings.fogColor = horizon;

        ApplyPetEmission(night);
    }

    private static Color C(float r, float g, float b) => new Color(r, g, b);

    private static Gradient DayGradient([Bridge.Ref] Color night, [Bridge.Ref] Color predawn, [Bridge.Ref] Color sunrise, [Bridge.Ref] Color day, [Bridge.Ref] Color sunset, [Bridge.Ref] Color dusk)
    {
        return MakeGradient((0f, night), (5f / 24f, predawn), (6f / 24f, sunrise), (7.2f / 24f, day),
            (16.8f / 24f, day), (18f / 24f, sunset), (19f / 24f, dusk), (1f, night));
    }

    private static Gradient MakeGradient(params (float time, Color color)[] keys)
    {
        var colorKeys = new GradientColorKey[keys.Length];
        for (int i = 0; i < keys.Length; i++)
            colorKeys[i] = new GradientColorKey(keys[i].color, keys[i].time);
        var gradient = new Gradient();
        gradient.SetKeys(colorKeys, new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
        return gradient;
    }
}
