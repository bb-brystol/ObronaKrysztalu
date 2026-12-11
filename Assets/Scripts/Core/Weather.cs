using UnityEngine;

public static class Weather
{
    public static void Create(SeasonStyle style, Transform parent, Vector3 center, float width, float height)
    {
        if (style.ParticleRate <= 0f) return;
        GameObject go = new GameObject("Weather");
        go.transform.SetParent(parent, false);
        go.transform.position = center + Vector3.up * 7f;
        ParticleSystem particles = go.AddComponent<ParticleSystem>();
        particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        ParticleSystem.MainModule main = particles.main;
        main.loop = true;
        main.duration = 10f;
        main.prewarm = true;
        main.startLifetime = 8f / style.FallSpeed;
        main.startSpeed = 0f;
        main.startSize = new ParticleSystem.MinMaxCurve(0.07f, 0.13f);
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        main.startColor = new ParticleSystem.MinMaxGradient(style.ParticleA, style.ParticleB);
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 2000;
        ParticleSystem.EmissionModule emission = particles.emission;
        emission.rateOverTime = style.ParticleRate;
        ParticleSystem.ShapeModule shape = particles.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(width + 16f, 0.5f, height + 16f);
        ParticleSystem.VelocityOverLifetimeModule velocity = particles.velocityOverLifetime;
        velocity.enabled = true;
        velocity.space = ParticleSystemSimulationSpace.World;
        velocity.x = new ParticleSystem.MinMaxCurve(-0.25f, 0.45f);
        velocity.y = new ParticleSystem.MinMaxCurve(-style.FallSpeed * 1.2f, -style.FallSpeed * 0.8f);
        velocity.z = new ParticleSystem.MinMaxCurve(-0.25f, 0.25f);
        ParticleSystem.RotationOverLifetimeModule rotation = particles.rotationOverLifetime;
        rotation.enabled = true;
        rotation.z = new ParticleSystem.MinMaxCurve(-2f, 2f);
        ParticleSystemRenderer renderer = go.GetComponent<ParticleSystemRenderer>();
        renderer.sharedMaterial = Palette.Line();
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        particles.Play();
    }
}
