using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using static UnityEngine.Rendering.DebugUI;

public enum ReputationTier
{
    VeryBad,
    Bad,
    Neutral,
    Good,
    VeryGood
}

public class CompanyReputation
{
    private int _reputationScore;

    public int ReputationScore => _reputationScore;
    public ReputationTier CurrentTier => GetReputationTier(_reputationScore);

    public CompanyReputation(int initialScore)
    {
        _reputationScore = initialScore;
    }

    public static ReputationTier GetReputationTier(int score)
    {
        if (score <= -75) return ReputationTier.VeryBad;
        if (score <= -25) return ReputationTier.Bad;
        if (score < 25) return ReputationTier.Neutral;
        if (score < 75) return ReputationTier.Good;
        return ReputationTier.VeryGood;
    }
}
