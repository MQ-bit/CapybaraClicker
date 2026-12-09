using System;
using NUnit.Framework;
using UnityEngine;

// PlayerPrefsRouletteRepository의 생성자 검사와 저장값이 없을 때의 불러오기를 확인하는 테스트.
public class PlayerPrefsRouletteRepositoryTests
{
    private const string Email = "a@test.com";
    private const int DailySpinCount = 3;

    // 테스트용 이메일의 룰렛 키를 지워 Editor의 PlayerPrefs에 남기지 않는다.
    private static void DeleteKeys()
    {
        PlayerPrefs.DeleteKey(Email + "_Roulette_SpinCount");
        PlayerPrefs.DeleteKey(Email + "_Roulette_LastSpinDate");
        PlayerPrefs.Save();
    }

    [TearDown]
    public void TearDown()
    {
        // 테스트가 남긴 키를 지운다.
        DeleteKeys();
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
}
