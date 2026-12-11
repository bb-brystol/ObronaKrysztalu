using System.Collections.Generic;
using UnityEngine;

public static class WaveGenerator
{
    public const int WaveCount = 20;
    public const int BossEvery = 5;

    public static bool IsBossWave(int waveNumber)
    {
        return waveNumber % BossEvery == 0;
    }

    public static List<WaveDefinition> Build(int difficulty)
    {
        List<WaveDefinition> waves = new List<WaveDefinition>();
        for (int number = 1; number <= WaveCount; number++) waves.Add(BuildWave(number, difficulty));
        return waves;
    }

    static WaveDefinition BuildWave(int number, int difficulty)
    {
        WaveDefinition wave = new WaveDefinition();
        int stage = number + difficulty * 2;
        float progress = (number - 1) / (float)(WaveCount - 1);
        float interval = Mathf.Lerp(1.1f, 0.4f, progress);
        int baseCount = 6 + Mathf.RoundToInt(number * 1.1f) + difficulty * 2;
        bool final = number == WaveCount;
        if (final) baseCount = Mathf.RoundToInt(baseCount * 1.4f);
        EnemyKind primary = KindFor(number, stage);
        Add(wave, primary, CountFor(primary, baseCount), interval * IntervalFactor(primary), 0f);
        if (stage >= 3)
        {
            EnemyKind secondary = KindFor(number + 2, stage);
            if (secondary == primary) secondary = stage >= 5 ? EnemyKind.Tank : EnemyKind.Runner;
            Add(wave, secondary, CountFor(secondary, baseCount / 2), interval * IntervalFactor(secondary), 3f);
        }
        if (stage >= 9 && number % 3 == 0) Add(wave, EnemyKind.Healer, 1 + number / 6, 2.5f, 2f);
        if (IsBossWave(number)) AddBosses(wave, number, baseCount);
        return wave;
    }

    static EnemyKind KindFor(int number, int stage)
    {
        switch (number % 4)
        {
            case 0:
                return stage >= 5 ? EnemyKind.Tank : EnemyKind.Scout;
            case 2:
                return stage >= 3 ? EnemyKind.Runner : EnemyKind.Scout;
            case 3:
                return stage >= 6 ? EnemyKind.Splitter : stage >= 3 ? EnemyKind.Runner : EnemyKind.Scout;
            default:
                return EnemyKind.Scout;
        }
    }

    static int CountFor(EnemyKind kind, int baseCount)
    {
        switch (kind)
        {
            case EnemyKind.Tank:
                return Mathf.Max(1, baseCount / 3);
            case EnemyKind.Splitter:
            case EnemyKind.Healer:
                return Mathf.Max(1, baseCount / 2);
            default:
                return Mathf.Max(1, baseCount);
        }
    }

    static float IntervalFactor(EnemyKind kind)
    {
        switch (kind)
        {
            case EnemyKind.Tank:
                return 2.5f;
            case EnemyKind.Splitter:
            case EnemyKind.Healer:
                return 1.5f;
            case EnemyKind.Runner:
                return 0.7f;
            default:
                return 1f;
        }
    }

    static void AddBosses(WaveDefinition wave, int number, int baseCount)
    {
        if (number == WaveCount)
        {
            Add(wave, EnemyKind.Mothership, 1, 1f, 4f);
            Add(wave, EnemyKind.Cruiser, 2, 5f, 8f);
            Add(wave, EnemyKind.Tank, Mathf.Max(3, baseCount / 3), 1.4f, 6f);
            Add(wave, EnemyKind.Healer, 4, 2f, 10f);
            return;
        }
        int cruisers = number / BossEvery;
        Add(wave, EnemyKind.Cruiser, cruisers, 4f, 5f);
    }

    static void Add(WaveDefinition wave, EnemyKind kind, int count, float interval, float delay)
    {
        wave.Groups.Add(new SpawnGroup { Kind = kind, Count = count, Interval = interval, Delay = delay, Path = -1 });
    }
}
