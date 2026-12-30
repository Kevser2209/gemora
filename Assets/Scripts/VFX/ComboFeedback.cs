public static class ComboFeedback
{
    public static bool ShouldShow(int cascadeIndex)
    {
        return cascadeIndex >= 2;
    }

    public static string GetLabelKey(int cascadeIndex)
    {
        if (cascadeIndex <= 1)
        {
            return string.Empty;
        }

        if (cascadeIndex == 2)
        {
            return LocKeys.FeedbackGreat;
        }

        if (cascadeIndex == 3)
        {
            return LocKeys.FeedbackAmazing;
        }

        return LocKeys.FeedbackIncredible;
    }

    public static string GetLabel(int cascadeIndex)
    {
        string key = GetLabelKey(cascadeIndex);
        return string.IsNullOrEmpty(key) ? string.Empty : GameLocalization.Get(key);
    }
}
