using System;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class PooledParticleEffect : MonoBehaviour
{
    private ParticleSystem particleSystem;
    private ParticleSystemRenderer particleRenderer;
    private Action<PooledParticleEffect> releaseCallback;
    private bool isReleased = true;

    public ParticleSystem ParticleSystem => particleSystem;
    public ParticleSystemRenderer ParticleRenderer => particleRenderer;
    public bool IsReleased => isReleased;

    public void CacheComponents()
    {
        if (particleSystem == null)
        {
            particleSystem = GetComponent<ParticleSystem>();
        }

        if (particleRenderer == null)
        {
            particleRenderer = GetComponent<ParticleSystemRenderer>();
        }
    }

    public void BindReleaseCallback(Action<PooledParticleEffect> callback)
    {
        releaseCallback = callback;
    }

    public void PrepareForPlay()
    {
        CacheComponents();
        isReleased = false;

        if (particleSystem == null)
        {
            return;
        }

        particleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        particleSystem.Clear(true);

        ParticleSystem.MainModule main = particleSystem.main;
        main.playOnAwake = false;
        main.loop = false;
        main.stopAction = ParticleSystemStopAction.Callback;
    }

    public void PrepareForPool()
    {
        CacheComponents();

        if (particleSystem != null)
        {
            particleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            particleSystem.Clear(true);
        }

        isReleased = true;
    }

    private void OnParticleSystemStopped()
    {
        if (isReleased)
        {
            return;
        }

        isReleased = true;
        releaseCallback?.Invoke(this);
    }
}
