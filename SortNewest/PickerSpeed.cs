namespace SortNewest;

internal enum PickerSpeed
{
    Fast,
    Normal,
    Slow
}

internal sealed record PickerSpeedOption(PickerSpeed Speed, string DisplayName, int DelayMs)
{
    // Slower settings also wait longer before retrying a click or giving up.
    internal long RetryMs => Math.Max(800, DelayMs * 6);
    internal long ConfirmRetryMs => Math.Max(400, DelayMs * 3);
    internal long TimeoutMs => Math.Max(3600, DelayMs * 24);
}

internal static class PickerSpeedOptions
{
    internal static IReadOnlyList<PickerSpeedOption> All { get; } =
    [
        new(PickerSpeed.Fast, "Fast", 40),
        new(PickerSpeed.Normal, "Normal", 150),
        new(PickerSpeed.Slow, "Slow", 300)
    ];

    internal static PickerSpeedOption From(PickerSpeed speed) =>
        All.FirstOrDefault(option => option.Speed == speed) ?? All[0];
}
