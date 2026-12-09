using System;
using NUnit.Framework;

// Roulette 엔티티의 생성자 검사와 읽기 규칙(오늘 돌린 횟수, 남은 횟수, 돌릴 수 있는가)을 확인하는 테스트.
public class RouletteTests
{
    private const int DailySpinCount = 3;

    private static readonly DateTime Today = new DateTime(2026, 1, 15);
    private static readonly DateTime Yesterday = Today.AddDays(-1);
    private static readonly DateTime Tomorrow = Today.AddDays(1);

    [Test]
    public void 하루_횟수_3_2회_마지막_날짜_2026년_1월_15일_15시로_만들면_하루_횟수_3_2회_시각_없는_2026년_1월_15일을_가진다()
    {
        // 준비와 실행: 하루 횟수 3, 2회, 15시가 붙은 날짜로 룰렛을 만든다.
        Roulette roulette = new Roulette(3, 2, new DateTime(2026, 1, 15, 15, 0, 0));

        // 확인: 받은 값을 그대로 들고, 날짜의 시각은 버려야 한다.
        Assert.That(roulette.DailySpinCount, Is.EqualTo(3));
        Assert.That(roulette.SpinCount, Is.EqualTo(2));
        Assert.That(roulette.LastSpinDate, Is.EqualTo(new DateTime(2026, 1, 15)));
    }

    [Test]
    public void 처음_상태_0회_날짜_없음이면_0을_돌려준다()
    {
        // 준비: 처음 상태(0회, 날짜 없음)를 만든다.
        Roulette roulette = new Roulette(DailySpinCount);

        // 실행: 오늘 돌린 횟수를 묻는다.
        int count = roulette.GetTodaySpinCount(Today);

        // 확인: 0이어야 한다.
        Assert.That(count, Is.EqualTo(0));
    }

    [Test]
    public void 하루_횟수_3이고_처음_상태면_3을_돌려준다()
    {
        // 준비: 하루 횟수 3인 처음 상태를 만든다.
        Roulette roulette = new Roulette(3);

        // 실행: 오늘 남은 횟수를 묻는다.
        int remaining = roulette.GetRemainingCount(Today);

        // 확인: 3이어야 한다.
        Assert.That(remaining, Is.EqualTo(3));
    }

    [Test]
    public void 처음_상태면_true를_돌려준다()
    {
        // 준비: 처음 상태를 만든다.
        Roulette roulette = new Roulette(DailySpinCount);

        // 실행: 오늘 돌릴 수 있는지 묻는다.
        bool result = roulette.CanSpin(Today);

        // 확인: 돌릴 수 있어야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void GetTodaySpinCount_2회이고_마지막_날짜가_오늘이면_2를_돌려준다()
    {
        // 준비: 오늘 2회 돌린 상태를 만든다.
        Roulette roulette = new Roulette(DailySpinCount, 2, Today);

        // 실행: 오늘 돌린 횟수를 묻는다.
        int count = roulette.GetTodaySpinCount(Today);

        // 확인: 2여야 한다.
        Assert.That(count, Is.EqualTo(2));
    }

    [Test]
    public void 하루_횟수_3에_2회이고_마지막_날짜가_오늘이면_1을_돌려준다()
    {
        // 준비: 하루 횟수 3에 오늘 2회 돌린 상태를 만든다.
        Roulette roulette = new Roulette(3, 2, Today);

        // 실행: 오늘 남은 횟수를 묻는다.
        int remaining = roulette.GetRemainingCount(Today);

        // 확인: 1이어야 한다.
        Assert.That(remaining, Is.EqualTo(1));
    }

    [TestCase(0)]
    [TestCase(3)]
    public void 하루_횟수_3에_0회와_3회면_만들어진다(int spinCount)
    {
        // 실행과 확인: 범위의 양 끝 횟수로 만들어도 예외가 나지 않아야 한다.
        Assert.DoesNotThrow(() => new Roulette(3, spinCount, Today));
    }

    [Test]
    public void 하루_횟수_3에_2회이고_마지막_날짜가_오늘이면_true를_돌려준다()
    {
        // 준비: 하루 횟수 3에 오늘 2회 돌린 상태를 만든다.
        Roulette roulette = new Roulette(3, 2, Today);

        // 실행: 오늘 돌릴 수 있는지 묻는다.
        bool result = roulette.CanSpin(Today);

        // 확인: 1회 남았으니 돌릴 수 있어야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void 하루_횟수_3에_3회이고_마지막_날짜가_오늘이면_0을_돌려준다()
    {
        // 준비: 하루 횟수 3에 오늘 3회 돌린 상태를 만든다.
        Roulette roulette = new Roulette(3, 3, Today);

        // 실행: 오늘 남은 횟수를 묻는다.
        int remaining = roulette.GetRemainingCount(Today);

        // 확인: 0이어야 한다.
        Assert.That(remaining, Is.EqualTo(0));
    }

    [Test]
    public void 하루_횟수_3에_3회이고_마지막_날짜가_오늘이면_false를_돌려준다()
    {
        // 준비: 하루 횟수 3에 오늘 3회 돌린 상태를 만든다.
        Roulette roulette = new Roulette(3, 3, Today);

        // 실행: 오늘 돌릴 수 있는지 묻는다.
        bool result = roulette.CanSpin(Today);

        // 확인: 돌릴 수 없어야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void GetTodaySpinCount_3회이고_마지막_날짜가_어제면_0을_돌려준다()
    {
        // 준비: 어제 3회 돌린 상태를 만든다.
        Roulette roulette = new Roulette(DailySpinCount, 3, Yesterday);

        // 실행: 오늘 돌린 횟수를 묻는다.
        int count = roulette.GetTodaySpinCount(Today);

        // 확인: 날짜가 바뀌었으니 0이어야 한다.
        Assert.That(count, Is.EqualTo(0));
    }

    [Test]
    public void 하루_횟수_3에_3회이고_마지막_날짜가_어제면_3을_돌려준다()
    {
        // 준비: 하루 횟수 3에 어제 3회 돌린 상태를 만든다.
        Roulette roulette = new Roulette(3, 3, Yesterday);

        // 실행: 오늘 남은 횟수를 묻는다.
        int remaining = roulette.GetRemainingCount(Today);

        // 확인: 다시 3이어야 한다.
        Assert.That(remaining, Is.EqualTo(3));
    }

    [TestCase(-1)]
    [TestCase(1)]
    public void CanSpin_3회이고_마지막_날짜가_어제_또는_내일이면_true를_돌려준다(int dayOffset)
    {
        // 준비: 어제(-1) 또는 내일(+1) 날짜로 3회 돌린 상태를 만든다.
        Roulette roulette = new Roulette(DailySpinCount, 3, Today.AddDays(dayOffset));

        // 실행: 오늘 돌릴 수 있는지 묻는다.
        bool result = roulette.CanSpin(Today);

        // 확인: 오늘이 아니니 돌릴 수 있어야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void GetTodaySpinCount_2회이고_마지막_날짜가_오늘_0시일_때_오늘_23시_59분_59초로_물으면_2를_돌려준다()
    {
        // 준비: 오늘 0시에 2회 돌린 상태를 만든다.
        Roulette roulette = new Roulette(DailySpinCount, 2, Today);

        // 실행: 오늘 23시 59분 59초로 오늘 돌린 횟수를 묻는다.
        int count = roulette.GetTodaySpinCount(Today.AddHours(23).AddMinutes(59).AddSeconds(59));

        // 확인: 같은 날이니 2여야 한다.
        Assert.That(count, Is.EqualTo(2));
    }

    [Test]
    public void 하루_횟수_0이면_ArgumentOutOfRangeException을_던진다()
    {
        // 실행과 확인: 하루 횟수 0으로 만들면 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Roulette(0));
    }

    [TestCase(-1)]
    [TestCase(4)]
    public void 하루_횟수_3에_마이너스_1회_또는_4회면_ArgumentOutOfRangeException을_던진다(int spinCount)
    {
        // 실행과 확인: 0~3 밖의 횟수로 만들면 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Roulette(3, spinCount, Today));
    }

    [Test]
    public void GetTodaySpinCount_3회이고_마지막_날짜가_내일이면_0을_돌려준다()
    {
        // 준비: 내일 날짜로 3회 돌린 상태를 만든다.
        Roulette roulette = new Roulette(DailySpinCount, 3, Tomorrow);

        // 실행: 오늘 돌린 횟수를 묻는다.
        int count = roulette.GetTodaySpinCount(Today);

        // 확인: 오늘이 아니니 0이어야 한다.
        Assert.That(count, Is.EqualTo(0));
    }

    [Test]
    public void 하루_횟수_3에_3회이고_마지막_날짜가_내일이면_3을_돌려준다()
    {
        // 준비: 하루 횟수 3에 내일 날짜로 3회 돌린 상태를 만든다.
        Roulette roulette = new Roulette(3, 3, Tomorrow);

        // 실행: 오늘 남은 횟수를 묻는다.
        int remaining = roulette.GetRemainingCount(Today);

        // 확인: 오늘이 아니니 3이어야 한다.
        Assert.That(remaining, Is.EqualTo(3));
    }

    [Test]
    public void 하루_횟수_3이고_처음_상태에서_오늘_날짜로_돌리면_true를_돌려준다()
    {
        // 준비: 하루 횟수 3인 처음 상태를 만든다.
        Roulette roulette = new Roulette(3);

        // 실행: 오늘 날짜로 돌린다.
        bool result = roulette.TrySpin(Today);

        // 확인: 성공해야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void 하루_횟수_3이고_처음_상태에서_오늘_날짜로_돌리면_오늘_1회_마지막_날짜_오늘_남은_횟수_2가_된다()
    {
        // 준비: 하루 횟수 3인 처음 상태를 만든다.
        Roulette roulette = new Roulette(3);

        // 실행: 오늘 날짜로 돌린다.
        roulette.TrySpin(Today);

        // 확인: 오늘 1회, 마지막 날짜 오늘, 남은 횟수 2여야 한다.
        Assert.That(roulette.GetTodaySpinCount(Today), Is.EqualTo(1));
        Assert.That(roulette.LastSpinDate, Is.EqualTo(Today));
        Assert.That(roulette.GetRemainingCount(Today), Is.EqualTo(2));
    }

    [Test]
    public void 하루_횟수_3에_2회이고_마지막_날짜가_오늘일_때_돌리면_true를_돌려준다()
    {
        // 준비: 오늘 2회 돌린 상태를 만든다.
        Roulette roulette = new Roulette(3, 2, Today);

        // 실행: 한 번 더 돌린다.
        bool result = roulette.TrySpin(Today);

        // 확인: 마지막 한 번이 남았으니 성공해야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void 하루_횟수_3에_2회이고_마지막_날짜가_오늘일_때_돌리면_오늘_3회_남은_횟수_0_돌릴_수_없음이_된다()
    {
        // 준비: 오늘 2회 돌린 상태를 만든다.
        Roulette roulette = new Roulette(3, 2, Today);

        // 실행: 한 번 더 돌린다.
        roulette.TrySpin(Today);

        // 확인: 오늘 3회, 남은 횟수 0이고 더 돌릴 수 없어야 한다.
        Assert.That(roulette.GetTodaySpinCount(Today), Is.EqualTo(3));
        Assert.That(roulette.GetRemainingCount(Today), Is.EqualTo(0));
        Assert.That(roulette.CanSpin(Today), Is.False);
    }

    [Test]
    public void TrySpin_3회이고_마지막_날짜가_어제일_때_오늘_날짜로_돌리면_true를_돌려준다()
    {
        // 준비: 어제 3회 돌린 상태를 만든다.
        Roulette roulette = new Roulette(DailySpinCount, 3, Yesterday);

        // 실행: 오늘 날짜로 돌린다.
        bool result = roulette.TrySpin(Today);

        // 확인: 날짜가 바뀌었으니 성공해야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void TrySpin_3회이고_마지막_날짜가_어제일_때_오늘_날짜로_돌리면_오늘_1회_마지막_날짜_오늘이_된다()
    {
        // 준비: 어제 3회 돌린 상태를 만든다.
        Roulette roulette = new Roulette(DailySpinCount, 3, Yesterday);

        // 실행: 오늘 날짜로 돌린다.
        roulette.TrySpin(Today);

        // 확인: 새 날의 첫 번째라 오늘 1회, 마지막 날짜는 오늘이어야 한다.
        Assert.That(roulette.GetTodaySpinCount(Today), Is.EqualTo(1));
        Assert.That(roulette.LastSpinDate, Is.EqualTo(Today));
    }

    [Test]
    public void 처음_상태에서_오늘_15시로_돌리면_마지막_날짜는_시각_없는_오늘이다()
    {
        // 준비: 처음 상태를 만든다.
        Roulette roulette = new Roulette(DailySpinCount);

        // 실행: 오늘 15시로 돌린다.
        roulette.TrySpin(Today.AddHours(15));

        // 확인: 마지막 날짜는 시각을 버린 오늘이어야 한다.
        Assert.That(roulette.LastSpinDate, Is.EqualTo(Today));
    }

    [Test]
    public void 하루_횟수_3에_3회이고_마지막_날짜가_오늘일_때_다시_돌리면_false를_돌려준다()
    {
        // 준비: 오늘 3회를 다 돌린 상태를 만든다.
        Roulette roulette = new Roulette(3, 3, Today);

        // 실행: 다시 돌린다.
        bool result = roulette.TrySpin(Today);

        // 확인: 남은 횟수가 없으니 거부되어야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void 하루_횟수_3에_3회이고_마지막_날짜가_오늘일_때_다시_돌리면_3회와_마지막_날짜가_그대로다()
    {
        // 준비: 오늘 3회를 다 돌린 상태를 만든다.
        Roulette roulette = new Roulette(3, 3, Today);

        // 실행: 다시 돌린다.
        roulette.TrySpin(Today);

        // 확인: 거부되었으니 3회와 마지막 날짜가 그대로여야 한다.
        Assert.That(roulette.SpinCount, Is.EqualTo(3));
        Assert.That(roulette.LastSpinDate, Is.EqualTo(Today));
    }
}
