using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class TimestopEffects : MonoBehaviour
{
    private Coroutine _warpCoroutine;
    private Coroutine _lightFadeCoroutine;
    private Coroutine _fxCoroutine;

    [Header("SHOCKWAVE")]
    private SpriteRenderer _rend;
    private MaterialPropertyBlock _mpb;
    private static readonly int WaveDistance = Shader.PropertyToID("_WaveDistance");
    private static readonly int RingSpawn = Shader.PropertyToID("_RingSpawn");
    private GameObject _shockWaveRenderer;
    [SerializeField] private float shockwaveTime = 0.5f;
    [SerializeField] private AnimationCurve warpCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

    [Header("LIGHT FADE")]
    [SerializeField] private Light2D backGroundLight;
    private float _defaultIntensity;
    [SerializeField] private float darkFactor = 0.25f;
    [SerializeField] private float fadeOutTime = 0.2f;
    [SerializeField] private float fadeInTime = 0.2f;

    [Header("SCREEN FX (URP VOLUME)")]
    [SerializeField] private Volume timestopVolume;
    [SerializeField] private float maxChromaticAberration = 0.85f;
    [SerializeField] private float maxLensDistortion = -0.55f; // Negativo = ojo de pez
    [SerializeField] private float maxLensScale = 1.15f;

    [Header("BAR-DRIVEN FX DYNAMICS")]
    [SerializeField] private float fxAttackTime = 0.12f;          // Subida rápida al activar
    [Range(0.05f, 0.8f)]
    [SerializeField] private float fxMinFloor = 0.3f;           // Tope mínimo (lejos de 0) cuando la barra está vacía
    [SerializeField] private float fxFollowSpeed = 5f;          // Suavizado al seguir subidas/bajadas de la barra
    [SerializeField] private float fxReleaseTime = 0.12f;       // Bajada rápida a 0 al desactivar
    [SerializeField] private AnimationCurve fxCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    private ChromaticAberration _chromatic;
    private LensDistortion _lens;

    private float _currentFxLevel;        // 0 = apagado, 1 = máximo
    private float _latestBarPercent = 1f; // Último porcentaje [0..1] recibido de la barra
    private float _barTargetLevel = 1f;   // Objetivo mapeado a [fxMinFloor..1]
    private bool _isTimeStopped;
    private bool _hasAttackedThisStop;
    private ITimeManager _timeManager;

    private void Awake()
    {
        _mpb = new MaterialPropertyBlock();

        if (timestopVolume != null && timestopVolume.profile != null)
        {
            timestopVolume.profile.TryGet(out _chromatic);
            timestopVolume.profile.TryGet(out _lens);
        }
    }

    private void Start()
    {
        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            Transform shockTransform = mainCam.transform.Find("ShockwaveRenderer");
            if (shockTransform != null)
            {
                _shockWaveRenderer = shockTransform.gameObject;
                _rend = _shockWaveRenderer.GetComponent<SpriteRenderer>();
                _shockWaveRenderer.SetActive(false);
            }

            if (backGroundLight == null)
                backGroundLight = mainCam.GetComponentInChildren<Light2D>(true);
        }

        if (backGroundLight != null)
            _defaultIntensity = backGroundLight.intensity;

        ApplyScreenFX(0f);

        _timeManager = ServiceLocator.Instance.Get<ITimeManager>();
        _timeManager.subscribeToTimeChange(CallWarp);
        _timeManager.subscribeToTimeLeftEvent(OnTimeLeftChanged);
    }

    private void OnDestroy()
    {
        if (_timeManager != null)
        {
            _timeManager.unSubscribeToTimeChange(CallWarp);
            _timeManager.unSubscribeToTimeLeftEvent(OnTimeLeftChanged);
        }
    }

    private void OnTimeLeftChanged(float normalizedTimeLeft)
    {
        // Si tu evento envía 0..100 en vez de 0..1, cambia a Mathf.Clamp01(normalizedTimeLeft / 100f)
        _latestBarPercent = Mathf.Clamp01(normalizedTimeLeft);
        _barTargetLevel = Mathf.Lerp(fxMinFloor, 1f, _latestBarPercent);
    }

    private void CallWarp(object sender, timeData e)
    {
        bool shouldStopTime = e.currentMagnitude < 1f;
        if (shouldStopTime == _isTimeStopped)
            return;

        _isTimeStopped = shouldStopTime;

        if (_isTimeStopped)
        {
            _hasAttackedThisStop = false;
            RestartWarp(-0.6f, 1f);
            CallFadeOut();
            StartFxCoroutine(FxAttackAndTrackBarRoutine());
        }
        else
        {
            StopWarpImmediate(-0.6f);
            CallFadeIn();
            StartFxCoroutine(FxReleaseRoutine(fxReleaseTime));
        }
    }

    private void StartFxCoroutine(IEnumerator routine)
    {
        if (_fxCoroutine != null)
        {
            StopCoroutine(_fxCoroutine);
            _fxCoroutine = null;
        }

        if (isActiveAndEnabled)
            _fxCoroutine = StartCoroutine(routine);
    }

    private IEnumerator FxAttackAndTrackBarRoutine()
    {
        // 1. Subida rápida al activar hasta el valor correspondiente de la barra (o 1 si aún no llegó evento)
        float initialTarget = _barTargetLevel;
        float start = _currentFxLevel;

        if (fxAttackTime > 0f && !Mathf.Approximately(start, initialTarget))
        {
            float elapsed = 0f;
            while (elapsed < fxAttackTime && _isTimeStopped)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / fxAttackTime);
                float curved = fxCurve.Evaluate(t);
                _currentFxLevel = Mathf.Lerp(start, initialTarget, curved);
                ApplyScreenFX(_currentFxLevel);
                yield return null;
            }
        }

        if (!_isTimeStopped)
        {
            _fxCoroutine = null;
            yield break;
        }

        _currentFxLevel = initialTarget;
        _hasAttackedThisStop = true;
        ApplyScreenFX(_currentFxLevel);

        // 2. Seguir la barra de forma interpolada; si baja a 0, queda topado en fxMinFloor
        while (_isTimeStopped)
        {
            float step = 1f - Mathf.Exp(-fxFollowSpeed * Time.unscaledDeltaTime);
            _currentFxLevel = Mathf.Lerp(_currentFxLevel, _barTargetLevel, step);
            ApplyScreenFX(_currentFxLevel);
            yield return null;
        }

        _fxCoroutine = null;
    }

    private IEnumerator FxReleaseRoutine(float duration)
    {
        float start = _currentFxLevel;

        if (duration <= 0f || Mathf.Approximately(start, 0f))
        {
            _currentFxLevel = 0f;
            ApplyScreenFX(0f);
            _fxCoroutine = null;
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float eased = 1f - Mathf.Pow(1f - t, 2f);
            _currentFxLevel = Mathf.Lerp(start, 0f, eased);
            ApplyScreenFX(_currentFxLevel);
            yield return null;
        }

        _currentFxLevel = 0f;
        ApplyScreenFX(0f);
        _fxCoroutine = null;
    }

    private void ApplyScreenFX(float level)
    {
        float clamped = Mathf.Clamp01(level);

        if (_chromatic != null)
        {
            bool active = clamped > 0.001f;
            _chromatic.active = active;
            _chromatic.intensity.Override(Mathf.Lerp(0f, maxChromaticAberration, clamped));
        }

        if (_lens != null)
        {
            bool active = clamped > 0.001f;
            _lens.active = active;
            _lens.intensity.Override(Mathf.Lerp(0f, maxLensDistortion, clamped));
            _lens.scale.Override(Mathf.Lerp(1f, maxLensScale, clamped));
        }
    }

    private void CallFadeOut()
    {
        StartLightFade(_defaultIntensity * darkFactor, fadeOutTime);
    }

    private void CallFadeIn()
    {
        StartLightFade(_defaultIntensity, fadeInTime);
    }

    private void StartLightFade(float targetIntensity, float duration)
    {
        if (backGroundLight == null || !isActiveAndEnabled)
            return;

        if (_lightFadeCoroutine != null)
        {
            StopCoroutine(_lightFadeCoroutine);
            _lightFadeCoroutine = null;
        }

        _lightFadeCoroutine = StartCoroutine(FadeLightIntensity(backGroundLight.intensity, targetIntensity, duration));
    }

    private IEnumerator FadeLightIntensity(float from, float to, float duration)
    {
        if (duration <= 0f || Mathf.Approximately(from, to))
        {
            backGroundLight.intensity = to;
            _lightFadeCoroutine = null;
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            backGroundLight.intensity = Mathf.Lerp(from, to, t);
            yield return null;
        }

        backGroundLight.intensity = to;
        _lightFadeCoroutine = null;
    }

    private void RestartWarp(float from, float to)
    {
        if (_rend == null || _shockWaveRenderer == null)
            return;

        if (_warpCoroutine != null)
        {
            StopCoroutine(_warpCoroutine);
            _warpCoroutine = null;
        }

        _warpCoroutine = StartCoroutine(WarpCoroutine(from, to));
    }

    private void StopWarpImmediate(float resetDistance)
    {
        if (_warpCoroutine != null)
        {
            StopCoroutine(_warpCoroutine);
            _warpCoroutine = null;
        }

        SetShockwaveFloat(WaveDistance, resetDistance);

        if (_shockWaveRenderer != null)
            _shockWaveRenderer.SetActive(false);
    }

    private IEnumerator WarpCoroutine(float from, float to)
    {
        _shockWaveRenderer.SetActive(true);

        Vector2 viewportPos = GetViewportOrigin();
        SetShockwaveVector(RingSpawn, viewportPos);
        SetShockwaveFloat(WaveDistance, from);

        if (shockwaveTime <= 0f)
        {
            SetShockwaveFloat(WaveDistance, to);
            _shockWaveRenderer.SetActive(false);
            _warpCoroutine = null;
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < shockwaveTime)
        {
            elapsed += Time.unscaledDeltaTime;
            float normalized = Mathf.Clamp01(elapsed / shockwaveTime);
            float curved = warpCurve.Evaluate(normalized);
            float currentDistance = Mathf.Lerp(from, to, curved);

            SetShockwaveFloat(WaveDistance, currentDistance);
            yield return null;
        }

        SetShockwaveFloat(WaveDistance, to);
        _shockWaveRenderer.SetActive(false);
        _warpCoroutine = null;
    }

    private Vector2 GetViewportOrigin()
    {
        Camera mainCam = Camera.main;
        if (mainCam == null)
            return new Vector2(0.5f, 0.5f);

        Vector3 vp = mainCam.WorldToViewportPoint(transform.position);
        return new Vector2(vp.x, vp.y);
    }

    private void SetShockwaveFloat(int propertyId, float value)
    {
        if (_rend == null) return;
        _rend.GetPropertyBlock(_mpb);
        _mpb.SetFloat(propertyId, value);
        _rend.SetPropertyBlock(_mpb);
    }

    private void SetShockwaveVector(int propertyId, Vector2 value)
    {
        if (_rend == null) return;
        _rend.GetPropertyBlock(_mpb);
        _mpb.SetVector(propertyId, value);
        _rend.SetPropertyBlock(_mpb);
    }

    public void ResetEffectsImmediate()
    {
        if (_warpCoroutine != null)
        {
            StopCoroutine(_warpCoroutine);
            _warpCoroutine = null;
        }

        if (_lightFadeCoroutine != null)
        {
            StopCoroutine(_lightFadeCoroutine);
            _lightFadeCoroutine = null;
        }

        if (_fxCoroutine != null)
        {
            StopCoroutine(_fxCoroutine);
            _fxCoroutine = null;
        }

        _isTimeStopped = false;
        _hasAttackedThisStop = false;
        _currentFxLevel = 0f;
        _latestBarPercent = 1f;
        _barTargetLevel = 1f;

        SetShockwaveFloat(WaveDistance, -0.6f);
        if (_shockWaveRenderer != null)
            _shockWaveRenderer.SetActive(false);

        if (backGroundLight != null)
            backGroundLight.intensity = _defaultIntensity;

        ApplyScreenFX(0f);
    }

    private void OnDisable()
    {
        ResetEffectsImmediate();
    }       
}