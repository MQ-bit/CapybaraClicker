using System;
using System.Globalization;
using UnityEngine;

// 계정 이메일별로 출석 상태를 PlayerPrefs에서 불러오고 저장하는 저장소.
public class PlayerPrefsAttendanceRepository : IAttendanceRepository
{
    private const string ClaimedCountKey = "Attendance_ClaimedCount";
    private const string LastClaimDateKey = "Attendance_LastClaimDate";
    private const string DateFormat = "yyyy-MM-dd";

    // 모든 키 앞에 붙여 계정마다 저장 자리를 나누는 이메일.
    private readonly string _email;

    public PlayerPrefsAttendanceRepository(string email)
    {
        // 이메일이 없으면 계정을 나눌 수 없다.
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("이메일이 비어 있습니다.", nameof(email));
        }

        // 키에 붙일 이메일을 기억한다.
        _email = email;
    }

    public Attendance Load()
    {
        // 받은 칸 수와 마지막 수령 날짜 글자를 읽는다. 값이 없으면 0칸과 빈 글자다.
        int claimedCount = PlayerPrefs.GetInt(GetKey(ClaimedCountKey), 0);
        string savedDate = PlayerPrefs.GetString(GetKey(LastClaimDateKey), string.Empty);

        // 날짜 글자가 없으면 날짜 없음, 있으면 yyyy-MM-dd로 읽는다. 깨진 값 처리는 이슈 5에서 더한다.
        DateTime? lastClaimDate = savedDate.Length == 0
            ? (DateTime?)null
            : DateTime.ParseExact(savedDate, DateFormat, CultureInfo.InvariantCulture);

        // 읽은 값으로 출석 상태를 만든다.
        return new Attendance(claimedCount, lastClaimDate);
    }

    public void Save(IReadOnlyAttendance attendance)
    {
        // 저장할 출석이 없으면 저장할 수 없다.
        if (attendance == null)
        {
            throw new ArgumentNullException(nameof(attendance), "저장할 출석이 비어 있습니다.");
        }

        // 날짜는 기기 언어와 상관없이 다시 같은 값으로 읽히는 yyyy-MM-dd 글자로 바꾼다. 날짜가 없으면 빈 글자다.
        string savedDate = attendance.LastClaimDate.HasValue
            ? attendance.LastClaimDate.Value.ToString(DateFormat, CultureInfo.InvariantCulture)
            : string.Empty;

        // 두 값을 함께 적고 디스크에 쓴다.
        PlayerPrefs.SetInt(GetKey(ClaimedCountKey), attendance.ClaimedCount);
        PlayerPrefs.SetString(GetKey(LastClaimDateKey), savedDate);
        PlayerPrefs.Save();
    }

    // 계정마다 다른 PlayerPrefs 키({이메일}_Attendance_...)를 만드는 유일한 곳.
    private string GetKey(string name)
    {
        // 이메일과 값 이름을 붙여 계정마다 다른 키를 만든다.
        return _email + "_" + name;
    }
}
