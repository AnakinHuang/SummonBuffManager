using System;
using System.Globalization;
using System.Text;

namespace SummonBuffManager.Common.Hud;

internal static class StatisticsWindowPolicy
{
    internal const ulong RefreshTicks = 6;
    internal static bool RefreshDue(ulong last, ulong now) => now < last || now - last >= RefreshTicks;
    internal static int Opacity(int opacity) => Math.Clamp(opacity, 10, 100);
    internal static float StoredPosition(float value) => float.IsFinite(value) ? Math.Clamp(value, -1, 10000) : -1;
    internal static bool Fits(float width, float height) => float.IsFinite(width) && float.IsFinite(height) && width >= 380 && height >= 200;
    internal static (float X, float Y, float Width, float Height) Bounds(float width, float height, float x, float y)
    {
        width = float.IsFinite(width) ? Math.Max(1, width) : 1;
        height = float.IsFinite(height) ? Math.Max(1, height) : 1;
        float w = Math.Min(480, width), h = Math.Min(520, height);
        x = StoredPosition(x); y = StoredPosition(y);
        return (Math.Clamp(x < 0 ? width - w - 30 : x, 0, width - w),
            Math.Clamp(y < 0 ? 100 : y, 0, height - h), w, h);
    }

    internal static double FreeSlots(double used, int max) =>
        !double.IsFinite(used) || used < 0 || max < 0 ? double.NaN : Math.Max(0, max - used);
    internal static double? Utilization(double used, int max) =>
        !double.IsFinite(used) || used < 0 || max <= 0 ? null : used / max * 100d;

    // Preserve a readable prefix and whole text elements; full text is in the tooltip.
    internal static string FitText(string text, float width, Func<string, float> measure)
    {
        if (string.IsNullOrEmpty(text) || width <= 0) return "";
        if (measure(text) <= width) return text;
        const string suffix = "...";
        if (measure(suffix) > width) return "";
        var result = new StringBuilder();
        var elements = StringInfo.GetTextElementEnumerator(text);
        while (elements.MoveNext())
        {
            string element = elements.GetTextElement();
            if (measure(result.ToString() + element + suffix) > width) break;
            result.Append(element);
        }
        return result.ToString() + suffix;
    }

    // Foreign display strings are not chat markup. Remove brackets/control
    // characters and cap text elements, preserving non-ASCII names.
    internal static string PlainName(string name, int buffId)
    {
        if (string.IsNullOrWhiteSpace(name)) return "#" + buffId.ToString(CultureInfo.InvariantCulture);
        var result = new StringBuilder();
        var elements = StringInfo.GetTextElementEnumerator(name);
        int count = 0, scanned = 0;
        while (elements.MoveNext() && count < 48 && scanned++ < 256)
        {
            string element = elements.GetTextElement();
            if (element.IndexOf('[') >= 0 || element.IndexOf(']') >= 0 || char.IsControl(element, 0)) continue;
            result.Append(element);
            count++;
        }
        string text = result.ToString().Trim();
        return text.Length == 0 ? "#" + buffId.ToString(CultureInfo.InvariantCulture) : text;
    }
}
