using System;
using System.Globalization;

// 큰 숫자를 1.50K, 2.30M처럼 단위를 붙여 줄여 적는 확장 메서드.
public static class NumberExtension
{
    private static readonly string[] Units = { "K", "M", "B", "T", "Qa", "Qi", "Sx", "Sp", "Oc", "No", "Dc" };

    public static string ToFormattedString(this double value)
    {
        // 음수는 부호를 떼어 두고 절댓값으로 계산한다.
        string sign = value < 0 ? "-" : "";
        double abs = Math.Abs(value);

        // 반올림해서 1000 미만이면 소수 없이 그대로 적는다.
        double whole = Math.Round(abs, MidpointRounding.AwayFromZero);
        if (whole < 1000)
        {
            return whole == 0 ? "0" : sign + whole.ToString("0", CultureInfo.InvariantCulture);
        }

        // 1000 미만이 될 때까지 나누며 단위를 고른다.
        int unitIndex = 0;
        double scaled = abs / 1000;
        while (scaled >= 1000 && unitIndex < Units.Length - 1)
        {
            scaled /= 1000;
            unitIndex++;
        }

        // 자릿수에 맞춰 반올림하고, 1000이 되면 다음 단위로 올린다.
        int decimals = GetDecimals(scaled);
        double rounded = Math.Round(scaled, decimals, MidpointRounding.AwayFromZero);
        if (rounded >= 1000 && unitIndex < Units.Length - 1)
        {
            scaled /= 1000;
            unitIndex++;
            decimals = GetDecimals(scaled);
            rounded = Math.Round(scaled, decimals, MidpointRounding.AwayFromZero);
        }

        // 반올림으로 10이나 100을 넘었으면 자릿수를 다시 정한다. 예: 9.999 → 10.0
        decimals = GetDecimals(rounded);
        rounded = Math.Round(scaled, decimals, MidpointRounding.AwayFromZero);

        // 기기 언어와 관계없이 마침표로 적는다.
        return sign + rounded.ToString("F" + decimals, CultureInfo.InvariantCulture) + Units[unitIndex];
    }

    private static int GetDecimals(double scaled)
    {
        // 100 이상은 0자리, 10 이상은 1자리, 그 아래는 2자리.
        if (scaled >= 100)
        {
            return 0;
        }

        return scaled >= 10 ? 1 : 2;
    }
}
