using System;
using System.Globalization;
using NUnit.Framework;
using UnityEngine;

// PlayerPrefsRouletteRepository의 생성자 검사, 저장과 불러오기, 계정·문화권별 동작을 확인하는 테스트.
public class PlayerPrefsRouletteRepositoryTests
{
    private const string Email = "a@test.com";
    private const string OtherEmail = "b@test.com";
    private const int DailySpinCount = 3;

    private static readonly DateTime SavedDate = new DateTime(2026, 3, 5);

    // 테스트가 바꾼 문화권을 되돌리려고 시작 때의 문화권을 기억해 둔다.
    private CultureInfo _originalCulture;

    // 테스트용 이메일 두 개의 룰렛 키를 지워 Editor의 PlayerPrefs에 남기지 않는다.
    private static void DeleteKeys()
    {
        foreach (string email in new[] { Email, OtherEmail })
        {
            PlayerPrefs.DeleteKey(email + "_Roulette_SpinCount");
            PlayerPrefs.DeleteKey(email + "_Roulette_LastSpinDate");
        }

        PlayerPrefs.Save();
    }

    [SetUp]
    public void SetUp()
    {
        // 시작 때의 문화권을 기억한다.
        _originalCulture = CultureInfo.CurrentCulture;
    }

    [TearDown]
    public void TearDown()
    {
        // 테스트가 남긴 키를 지우고 문화권을 되돌린다.
        DeleteKeys();
        CultureInfo.CurrentCulture = _originalCulture;
    }

    [Test]
    public void 저장값이_없는_이메일이면_0회와_날짜_없음을_돌려준다()
    {
        // 준비: 이 이메일의 저장값을 모두 지우고 저장소를 만든다.
        DeleteKeys();
        PlayerPrefsRouletteRepository repository = new PlayerPrefsRouletteRepository(Email, DailySpinCount);

        // 실행: 불러온다.
        Roulette roulette = repository.Load();

        // 확인: 0회이고 날짜가 없어야 한다.
        Assert.That(roulette.SpinCount, Is.EqualTo(0));
        Assert.That(roulette.LastSpinDate, Is.Null);
    }

    [TestCase(null)]
    [TestCase("")]
    public void 이메일이_null이거나_비었으면_ArgumentException을_던진다(string email)
    {
        // 실행과 확인: 이메일 없이 만들면 인자 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new PlayerPrefsRouletteRepository(email, DailySpinCount));
    }

    [Test]
    public void Save_2회와_2026년_3월_5일을_저장하면_이메일이_붙은_횟수_키에_정수_2가_생긴다()
    {
        // 준비: 저장소와 2회, 2026년 3월 5일인 룰렛을 만든다.
        PlayerPrefsRouletteRepository repository = new PlayerPrefsRouletteRepository(Email, DailySpinCount);

        // 실행: 저장한다.
        repository.Save(new Roulette(DailySpinCount, 2, SavedDate));

        // 확인: 이메일이 붙은 횟수 키에 2가 있어야 한다.
        Assert.That(PlayerPrefs.GetInt(Email + "_Roulette_SpinCount", -1), Is.EqualTo(2));
    }

    [Test]
    public void Save_2회와_2026년_3월_5일을_저장하면_이메일이_붙은_날짜_키에_20260305_글자가_생긴다()
    {
        // 준비: 저장소와 2회, 2026년 3월 5일인 룰렛을 만든다.
        PlayerPrefsRouletteRepository repository = new PlayerPrefsRouletteRepository(Email, DailySpinCount);

        // 실행: 저장한다.
        repository.Save(new Roulette(DailySpinCount, 2, SavedDate));

        // 확인: 이메일이 붙은 날짜 키에 yyyy-MM-dd 글자가 있어야 한다.
        Assert.That(PlayerPrefs.GetString(Email + "_Roulette_LastSpinDate", string.Empty), Is.EqualTo("2026-03-05"));
    }

    [Test]
    public void Load_2회와_2026년_3월_5일을_저장한_이메일로_불러오면_2회와_2026년_3월_5일이_돌아온다()
    {
        // 준비: 2회, 2026년 3월 5일을 저장한다.
        PlayerPrefsRouletteRepository repository = new PlayerPrefsRouletteRepository(Email, DailySpinCount);
        repository.Save(new Roulette(DailySpinCount, 2, SavedDate));

        // 실행: 같은 이메일로 불러온다.
        Roulette roulette = new PlayerPrefsRouletteRepository(Email, DailySpinCount).Load();

        // 확인: 저장한 값이 그대로 돌아와야 한다.
        Assert.That(roulette.SpinCount, Is.EqualTo(2));
        Assert.That(roulette.LastSpinDate, Is.EqualTo(SavedDate));
    }

    [Test]
    public void 현재_문화권이_arSA일_때_2026년_3월_5일을_저장하면_날짜_키에_20260305_글자가_생긴다()
    {
        // 준비: 날짜 형식이 다른 문화권으로 바꾸고 저장소를 만든다. 문화권은 TearDown에서 되돌린다.
        CultureInfo.CurrentCulture = new CultureInfo("ar-SA");
        PlayerPrefsRouletteRepository repository = new PlayerPrefsRouletteRepository(Email, DailySpinCount);

        // 실행: 저장한다.
        repository.Save(new Roulette(DailySpinCount, 2, SavedDate));

        // 확인: 문화권과 상관없이 yyyy-MM-dd 글자여야 한다.
        Assert.That(PlayerPrefs.GetString(Email + "_Roulette_LastSpinDate", string.Empty), Is.EqualTo("2026-03-05"));
    }

    [Test]
    public void 현재_문화권이_arSA일_때_저장하고_불러오면_2026년_3월_5일이_돌아온다()
    {
        // 준비: 날짜 형식이 다른 문화권으로 바꾸고 저장한다. 문화권은 TearDown에서 되돌린다.
        CultureInfo.CurrentCulture = new CultureInfo("ar-SA");
        PlayerPrefsRouletteRepository repository = new PlayerPrefsRouletteRepository(Email, DailySpinCount);
        repository.Save(new Roulette(DailySpinCount, 2, SavedDate));

        // 실행: 불러온다.
        Roulette roulette = repository.Load();

        // 확인: 같은 날짜로 돌아와야 한다.
        Assert.That(roulette.LastSpinDate, Is.EqualTo(SavedDate));
    }

    [Test]
    public void 이메일_A로_2회를_저장하고_이메일_B로_불러오면_0회와_날짜_없음이다()
    {
        // 준비: 이메일 A로 2회를 저장한다.
        new PlayerPrefsRouletteRepository(Email, DailySpinCount).Save(new Roulette(DailySpinCount, 2, SavedDate));

        // 실행: 이메일 B로 불러온다.
        Roulette roulette = new PlayerPrefsRouletteRepository(OtherEmail, DailySpinCount).Load();

        // 확인: B는 처음 상태여야 한다.
        Assert.That(roulette.SpinCount, Is.EqualTo(0));
        Assert.That(roulette.LastSpinDate, Is.Null);
    }

    [Test]
    public void 이메일_A로_2회를_저장하고_이메일_B로_불러온_뒤_A로_불러오면_2회다()
    {
        // 준비: 이메일 A로 2회를 저장하고 B로 불러온다.
        new PlayerPrefsRouletteRepository(Email, DailySpinCount).Save(new Roulette(DailySpinCount, 2, SavedDate));
        new PlayerPrefsRouletteRepository(OtherEmail, DailySpinCount).Load();

        // 실행: 다시 A로 불러온다.
        Roulette roulette = new PlayerPrefsRouletteRepository(Email, DailySpinCount).Load();

        // 확인: A의 2회가 그대로여야 한다.
        Assert.That(roulette.SpinCount, Is.EqualTo(2));
    }

    [Test]
    public void 저장할_룰렛이_null이면_ArgumentNullException을_던진다()
    {
        // 준비: 저장소를 만든다.
        PlayerPrefsRouletteRepository repository = new PlayerPrefsRouletteRepository(Email, DailySpinCount);

        // 실행과 확인: null을 저장하면 인자 null 예외가 나야 한다.
        Assert.Throws<ArgumentNullException>(() => repository.Save(null));
    }
}
