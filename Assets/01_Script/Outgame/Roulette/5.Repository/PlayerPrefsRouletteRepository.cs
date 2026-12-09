using System;
using System.Globalization;
using UnityEngine;

// 계정 이메일별로 룰렛 상태를 PlayerPrefs에서 불러오는 저장소.
public class PlayerPrefsRouletteRepository : IRouletteRepository
{
    private const string SpinCountKey = "Roulette_SpinCount";
    private const string LastSpinDateKey = "Roulette_LastSpinDate";
    private const string DateFormat = "yyyy-MM-dd";

    // 모든 키 앞에 붙여 계정마다 저장 자리를 나누는 이메일.
    private readonly string _email;

    // 불러온 룰렛에 넘길 하루 횟수(보상 표에서).
    private readonly int _dailySpinCount;

    public PlayerPrefsRouletteRepository(string email, int dailySpinCount)
    {
        // 이메일이 없으면 계정을 나눌 수 없다.
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("이메일이 비어 있습니다.", nameof(email));
        }

        // 키에 붙일 이메일과 룰렛에 넘길 하루 횟수를 기억한다.
        _email = email;
        _dailySpinCount = dailySpinCount;
    }

    public Roulette Load()
    {
        // 돌린 횟수와 마지막으로 돌린 날짜 글자를 읽는다. 값이 없으면 0회와 빈 글자다.
        int spinCount = PlayerPrefs.GetInt(GetKey(SpinCountKey), 0);
        string savedDate = PlayerPrefs.GetString(GetKey(LastSpinDateKey), string.Empty);

        // 날짜 글자가 있으면 yyyy-MM-dd로 읽어 보고, 읽지 못하면 깨진 날짜로 본다.
        bool hasDate = savedDate.Length > 0;
        DateTime parsedDate = default;
        bool isDateBroken = hasDate && !DateTime.TryParseExact(savedDate, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate);

        // 횟수가 0~하루 횟수 밖이거나, 0회인데 날짜가 있거나 1회 이상인데 날짜가 없으면 깨진 값이다.
        bool isOutOfRange = spinCount < 0 || spinCount > _dailySpinCount;
        bool isMismatched = spinCount == 0 ? hasDate : !hasDate;

        // 하나라도 깨졌으면 둘 다 처음 상태(0회, 날짜 없음)로 돌린다.
        if (isDateBroken || isOutOfRange || isMismatched)
        {
            return new Roulette(_dailySpinCount);
        }

        // 읽은 값으로 룰렛 상태를 만든다.
        return new Roulette(_dailySpinCount, spinCount, hasDate ? parsedDate : (DateTime?)null);
    }

    public void Save(IReadOnlyRoulette roulette)
    {
        // 저장할 룰렛이 없으면 저장할 수 없다.
        if (roulette == null)
        {
            throw new ArgumentNullException(nameof(roulette), "저장할 룰렛이 비어 있습니다.");
        }

        // 날짜는 기기 언어와 상관없이 다시 같은 값으로 읽히는 yyyy-MM-dd 글자로 바꾼다. 날짜가 없으면 빈 글자다.
        string savedDate = roulette.LastSpinDate?.ToString(DateFormat, CultureInfo.InvariantCulture) ?? string.Empty;

        // 두 값을 함께 적고 디스크에 쓴다.
        PlayerPrefs.SetInt(GetKey(SpinCountKey), roulette.SpinCount);
        PlayerPrefs.SetString(GetKey(LastSpinDateKey), savedDate);
        PlayerPrefs.Save();
    }

    // 계정마다 다른 PlayerPrefs 키({이메일}_Roulette_...)를 만드는 유일한 곳.
    private string GetKey(string name)
    {
        // 이메일과 값 이름을 붙여 계정마다 다른 키를 만든다.
        return _email + "_" + name;
    }
}
