using UnityEngine;

public class EffectManager : MonoBehaviour
{
    public static EffectManager Instance;

    [Header("Prefab (Root = Canvas, Child = ParticleSystem)")]
    public GameObject blockMergeFx; 
    public GameObject hammerFx;
    public GameObject boombFx;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void SpawnMergeEffectAt(GameObject praticle, RectTransform sourceRect, Color32 color)
    {
        if (!sourceRect || !praticle) return;

        // 1) 부모 캔버스 / 카메라 확보
        Canvas parentCanvas = sourceRect.GetComponentInParent<Canvas>();
        Camera cam = Camera.main;
        if (cam == null) cam = (parentCanvas && parentCanvas.worldCamera) ? parentCanvas.worldCamera : Camera.main;

        // 2) 합쳐진 블록의 화면 좌표
        Vector2 screenPos = RectTransformUtility.WorldToScreenPoint(cam, sourceRect.position);

        // 3) 프리팹 인스턴스(부모 캔버스 아래에 두어 동일 좌표/스케일 사용)
        GameObject go = Instantiate(praticle, parentCanvas ? parentCanvas.transform : null);

        SetBurstColors(go.GetComponentInChildren<ParticleSystem>(), color, Color.white);

        // 4) 이펙트 Canvas 설정: 부모와 동일하게 Screen Space - Camera, 카메라/정렬 상향
        Canvas fxCanvas = go.GetComponent<Canvas>();
        if (fxCanvas == null) fxCanvas = go.AddComponent<Canvas>();
        fxCanvas.renderMode = RenderMode.ScreenSpaceCamera;            // Overlay 금지!
        fxCanvas.worldCamera = cam;
        fxCanvas.overrideSorting = true;
        if (parentCanvas)
        {
            fxCanvas.planeDistance = parentCanvas.planeDistance;       // 동일 평면
        }
        else
        {
            fxCanvas.sortingOrder = 1000;
        }

        // 5) 위치 지정: 부모 캔버스 Rect 기준 로컬 좌표로 변환해 anchoredPosition 세팅
        RectTransform parentRt = parentCanvas
            ? (parentCanvas.transform as RectTransform)
            : (fxCanvas.transform as RectTransform);

        Vector2 localPos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRt, screenPos, cam, out localPos);

        RectTransform fxRt = fxCanvas.transform as RectTransform;
        fxRt.anchorMin = fxRt.anchorMax = new Vector2(0.5f, 0.5f);
        fxRt.pivot = new Vector2(0.5f, 0.5f);
        fxRt.anchoredPosition = localPos;
        fxRt.localScale = Vector3.one;

        // 6) 파티클 정렬(보장): 렌더러를 UI 위로
        foreach (var r in go.GetComponentsInChildren<Renderer>(true))
        {
            r.sortingLayerID = fxCanvas.sortingLayerID;
            r.sortingOrder = fxCanvas.sortingOrder + 1;
        }

        // 7) 레이어도 부모와 맞춤(카메라 CullingMask 이슈 방지)
        int targetLayer = parentCanvas ? parentCanvas.gameObject.layer : sourceRect.gameObject.layer;
        SetLayerRecursively(go, targetLayer);

        // 8) 자동 삭제(네가 쓰는 스크립트 이름 그대로)
        var auto = go.GetComponent<BlockMergeEffect>();
        if (auto) auto.PlayAndAutoDestroy();
    }

    private void SetLayerRecursively(GameObject obj, int layer)
    {
        obj.layer = layer;
        for (int i = 0; i < obj.transform.childCount; i++)
            SetLayerRecursively(obj.transform.GetChild(i).gameObject, layer);
    }

    public void SetBurstColors(ParticleSystem ps, Color32 startColor, Color32 endColor)
    {
        if (!ps) return;

        // 1) 그라디언트 생성
        var grad = new Gradient();
        grad.SetKeys(
            new GradientColorKey[]
            {
                new GradientColorKey(startColor, 0f),
                new GradientColorKey(endColor,   1f)
            },
            new GradientAlphaKey[]
            {
                new GradientAlphaKey(255, 0f),
                new GradientAlphaKey(200, 1f)
            }
        );

        // 2) 본체 Color over Lifetime
        var col = ps.colorOverLifetime;   // struct이지만 프로퍼티로 세팅하면 반영됨
        col.enabled = true;
        col.color = new ParticleSystem.MinMaxGradient(grad);

        // 3) Trails Color over Lifetime (Color over Trail)
        var trails = ps.trails;
        trails.enabled = true;
        trails.inheritParticleColor = false; // 본체 색을 따라가지 않고, 아래 그라디언트 사용
        trails.colorOverLifetime = new ParticleSystem.MinMaxGradient(grad);

    }
}
