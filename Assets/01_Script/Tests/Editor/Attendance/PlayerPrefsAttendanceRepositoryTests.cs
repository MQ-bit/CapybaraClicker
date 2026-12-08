using System;
using System.Globalization;
using NUnit.Framework;
using UnityEngine;

// PlayerPrefsAttendanceRepository의 생성자 검사와 저장·불러오기(계정별 키, 날짜 형식)를 확인하는 테스트.
public class PlayerPrefsAttendanceRepositoryTests
{
    private const string EmailA = "a@test.com";
    private const string EmailB = "b@test.com";
    private const string ClaimedCountKeyA = EmailA + "_Attendance_ClaimedCount";
    private const string LastClaimDateKeyA = EmailA + "_Attendance_LastClaimDate";

    private static readonly DateTime SavedDate = new DateTime(2026, 3, 5);

    // 테스트가 바꾼 문화권을 되돌리려고 시작할 때의 문화권을 기억한다.
    private CultureInfo _originalCulture;

    [SetUp]
    public void SetUp()
    {
        // 지금 문화권을 기억한다.
        _originalCulture = CultureInfo.CurrentCulture;
    }

    [TearDown]
    public void TearDown()
    {
        // 바꾼 문화권을 되돌린다.
        CultureInfo.CurrentCulture = _originalCulture;

        // 테스트용 이메일의 출석 키를 지워 Editor의 PlayerPrefs에 남기지 않는다.
        foreach (string email in new[] { EmailA, EmailB })
        {
            PlayerPrefs.DeleteKey(email + "_Attendance_ClaimedCount");
            PlayerPrefs.DeleteKey(email + "_Attendance_LastClaimDate");
        }

        PlayerPrefs.Save();
    }

    [Test]
    public void 이메일_a_test_com으로_1칸과_2026_03_05를_저장하면_a_test_com_Attendance_ClaimedCount는_정수_1이다()
    {
        // 준비: 이메일 A의 저장소를 만든다.
        PlayerPrefsAttendanceRepository repository = new PlayerPrefsAttendanceRepository(EmailA);

        // 실행: 1칸과 2026-03-05를 저장한다.
        repository.Save(new Attendance(1, SavedDate));

        // 확인: 받은 칸 수 키에 정수 1이 있어야 한다.
        Assert.That(PlayerPrefs.GetInt(ClaimedCountKeyA, -1), Is.EqualTo(1));
    }

    [Test]
    public void 이메일_a_test_com으로_1칸과_2026_03_05를_저장하면_a_test_com_Attendance_LastClaimDate는_문자열_2026_03_05다()
    {
        // 준비: 이메일 A의 저장소를 만든다.
        PlayerPrefsAttendanceRepository repository = new PlayerPrefsAttendanceRepository(EmailA);

        // 실행: 1칸과 2026-03-05를 저장한다.
        repository.Save(new Attendance(1, SavedDate));

        // 확인: 날짜 키에 문자열 2026-03-05가 있어야 한다.
        Assert.That(PlayerPrefs.GetString(LastClaimDateKeyA, null), Is.EqualTo("2026-03-05"));
    }

    [Test]
    public void Load_1칸과_2026_03_05를_저장한_뒤_같은_이메일로_불러오면_ClaimedCount는_1이다()
    {
        // 준비: 이메일 A로 1칸과 2026-03-05를 저장한다.
        new PlayerPrefsAttendanceRepository(EmailA).Save(new Attendance(1, SavedDate));

        // 실행: 같은 이메일로 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 받은 칸 수는 1이어야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(1));
    }

    [Test]
    public void Load_1칸과_2026_03_05를_저장한_뒤_같은_이메일로_불러오면_LastClaimDate는_2026_03_05다()
    {
        // 준비: 이메일 A로 1칸과 2026-03-05를 저장한다.
        new PlayerPrefsAttendanceRepository(EmailA).Save(new Attendance(1, SavedDate));

        // 실행: 같은 이메일로 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 마지막 수령 날짜는 2026-03-05여야 한다.
        Assert.That(loaded.LastClaimDate, Is.EqualTo(SavedDate));
    }

    [Test]
    public void 현재_문화권이_ar_SA일_때_2026_03_05를_저장하면_날짜_키는_문자열_2026_03_05다()
    {
        // 준비: 날짜 형식이 다른 문화권으로 바꾸고 이메일 A의 저장소를 만든다.
        CultureInfo.CurrentCulture = new CultureInfo("ar-SA");
        PlayerPrefsAttendanceRepository repository = new PlayerPrefsAttendanceRepository(EmailA);

        // 실행: 1칸과 2026-03-05를 저장한다.
        repository.Save(new Attendance(1, SavedDate));

        // 확인: 날짜 키에 문자열 2026-03-05가 있어야 한다.
        Assert.That(PlayerPrefs.GetString(LastClaimDateKeyA, null), Is.EqualTo("2026-03-05"));
    }

    [Test]
    public void 현재_문화권이_ar_SA일_때_2026_03_05를_저장하고_불러오면_LastClaimDate는_2026_03_05다()
    {
        // 준비: 날짜 형식이 다른 문화권으로 바꾸고 이메일 A로 1칸과 2026-03-05를 저장한다.
        CultureInfo.CurrentCulture = new CultureInfo("ar-SA");
        new PlayerPrefsAttendanceRepository(EmailA).Save(new Attendance(1, SavedDate));

        // 실행: 같은 이메일로 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 마지막 수령 날짜는 2026-03-05여야 한다.
        Assert.That(loaded.LastClaimDate, Is.EqualTo(SavedDate));
    }

    [Test]
    public void 이메일_A로_3칸을_저장한_뒤_이메일_B로_불러오면_ClaimedCount는_0이다()
    {
        // 준비: 이메일 A로 3칸을 저장한다.
        new PlayerPrefsAttendanceRepository(EmailA).Save(new Attendance(3, SavedDate));

        // 실행: 이메일 B로 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailB).Load();

        // 확인: B의 받은 칸 수는 0이어야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(0));
    }

    [Test]
    public void 이메일_A로_3칸을_저장한_뒤_이메일_B로_불러오면_LastClaimDate는_null이다()
    {
        // 준비: 이메일 A로 3칸을 저장한다.
        new PlayerPrefsAttendanceRepository(EmailA).Save(new Attendance(3, SavedDate));

        // 실행: 이메일 B로 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailB).Load();

        // 확인: B의 마지막 수령 날짜는 없어야 한다.
        Assert.That(loaded.LastClaimDate, Is.Null);
    }

    [Test]
    public void 이메일_A로_3칸을_저장하고_B로_불러온_뒤_A로_불러오면_ClaimedCount는_3이다()
    {
        // 준비: 이메일 A로 3칸을 저장하고 B로 한 번 불러온다.
        new PlayerPrefsAttendanceRepository(EmailA).Save(new Attendance(3, SavedDate));
        new PlayerPrefsAttendanceRepository(EmailB).Load();

        // 실행: 이메일 A로 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: A의 받은 칸 수는 3이어야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(3));
    }

    [Test]
    public void Load_0칸이고_날짜가_없는_출석을_저장하고_불러오면_LastClaimDate는_null이다()
    {
        // 준비: 이메일 A로 처음 출석하는 상태(0칸, 날짜 없음)를 저장한다.
        new PlayerPrefsAttendanceRepository(EmailA).Save(new Attendance());

        // 실행: 같은 이메일로 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 마지막 수령 날짜는 없어야 한다.
        Assert.That(loaded.LastClaimDate, Is.Null);
    }

    [Test]
    public void Save_0칸이고_날짜가_없는_출석을_이메일_a_test_com으로_저장하면_a_test_com_Attendance_LastClaimDate_키가_빈_문자열로_있다()
    {
        // 준비: 이메일 A의 저장소를 만든다.
        PlayerPrefsAttendanceRepository repository = new PlayerPrefsAttendanceRepository(EmailA);

        // 실행: 처음 출석하는 상태(0칸, 날짜 없음)를 저장한다.
        repository.Save(new Attendance());

        // 확인: 날짜 키가 빈 문자열로 있어야 한다. 키가 없으면 기본값 "없음"이 나와 실패한다.
        Assert.That(PlayerPrefs.GetString(LastClaimDateKeyA, "없음"), Is.EqualTo(string.Empty));
    }

    [Test]
    public void 이메일이_null이면_ArgumentException을_던진다()
    {
        // 실행과 확인: 이메일 null로 만들면 인자 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new PlayerPrefsAttendanceRepository(null));
    }

    [Test]
    public void 이메일이_빈_문자열이면_ArgumentException을_던진다()
    {
        // 실행과 확인: 빈 이메일로 만들면 인자 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new PlayerPrefsAttendanceRepository(string.Empty));
    }

    [Test]
    public void null을_저장하면_ArgumentNullException을_던진다()
    {
        // 준비: 이메일 A의 저장소를 만든다.
        PlayerPrefsAttendanceRepository repository = new PlayerPrefsAttendanceRepository(EmailA);

        // 실행과 확인: null을 저장하면 인자 null 예외가 나야 한다.
        Assert.Throws<ArgumentNullException>(() => repository.Save(null));
    }
}
