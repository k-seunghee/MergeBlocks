using System.Collections;
using System.Linq;
using UnityEngine;

public class BlockMergeEffect : MonoBehaviour
{
    [Tooltip("모든 파티클 종료 후 여유 시간(초)")]
    public float extraLifePadding = 0.05f;

    private ParticleSystem[] _systems;

    void Awake()
    {
        _systems = GetComponentsInChildren<ParticleSystem>(true);
        foreach (var ps in _systems)
        {
            if (ps == null) continue;
            var main = ps.main;
            main.loop = false; // 한 번만 재생
        }
    }

    void OnEnable()
    {
        PlayAndAutoDestroy();
    }

    public void PlayAndAutoDestroy()
    {
        foreach (var ps in _systems)
            if (ps != null) ps.Play(true);

        StartCoroutine(CoAutoDestroy());
    }

    IEnumerator CoAutoDestroy()
    {
        while (_systems.Any(ps => ps != null && ps.IsAlive(true)))
            yield return null;

        yield return new WaitForSeconds(extraLifePadding);
        Destroy(gameObject);
    }
}
