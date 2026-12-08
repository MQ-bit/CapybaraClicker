using System;
using NUnit.Framework;

// Attendance 엔티티의 읽기 규칙(받을 수 있는가, 오늘 받을 칸, 체크로 보일 칸 수)과 수령 규칙을 확인하는 테스트.
public class AttendanceTests
{
    private static readonly DateTime Today = new DateTime(2026, 1, 15);
    private static readonly DateTime Yesterday = Today.AddDays(-1);
    private static readonly DateTime Tomorrow = Today.AddDays(1);

    [Test]
    public void 생성자_3칸과_어제_날짜로_만들면_ClaimedCount는_3이고_LastClaimDate는_어제다()
    {
        // 준비와 실행: 3칸과 어제 날짜로 출석을 만든다.
        Attendance attendance = new Attendance(3, Yesterday);

        // 확인: 받은 칸 수는 3, 마지막 수령 날짜는 어제여야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(3));
        Assert.That(attendance.LastClaimDate, Is.EqualTo(Yesterday));
    }

    [Test]
    public void CanClaim_0칸이고_날짜가_없으면_true를_돌려준다()
    {
        // 준비: 처음 출석하는 상태(0칸, 날짜 없음)를 만든다.
        Attendance attendance = new Attendance();

        // 실행: 오늘 받을 수 있는지 묻는다.
        bool result = attendance.CanClaim(Today);

        // 확인: 받을 수 있어야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void GetClaimableDay_0칸이고_날짜가_없으면_1을_돌려준다()
    {
        // 준비: 처음 출석하는 상태(0칸, 날짜 없음)를 만든다.
        Attendance attendance = new Attendance();

        // 실행: 오늘 받을 칸을 묻는다.
        int? day = attendance.GetClaimableDay(Today);

        // 확인: 1일차여야 한다.
        Assert.That(day, Is.EqualTo(1));
    }

    [Test]
    public void GetCheckedCount_0칸이고_날짜가_없으면_0을_돌려준다()
    {
        // 준비: 처음 출석하는 상태(0칸, 날짜 없음)를 만든다.
        Attendance attendance = new Attendance();

        // 실행: 체크로 보일 칸 수를 묻는다.
        int count = attendance.GetCheckedCount(Today);

        // 확인: 0이어야 한다.
        Assert.That(count, Is.EqualTo(0));
    }

    [Test]
    public void CanClaim_3칸이고_마지막_수령이_오늘이면_false를_돌려준다()
    {
        // 준비: 3칸이고 오늘 받은 상태를 만든다.
        Attendance attendance = new Attendance(3, Today);

        // 실행: 오늘 받을 수 있는지 묻는다.
        bool result = attendance.CanClaim(Today);

        // 확인: 받을 수 없어야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void GetClaimableDay_3칸이고_마지막_수령이_오늘이면_null을_돌려준다()
    {
        // 준비: 3칸이고 오늘 받은 상태를 만든다.
        Attendance attendance = new Attendance(3, Today);

        // 실행: 오늘 받을 칸을 묻는다.
        int? day = attendance.GetClaimableDay(Today);

        // 확인: 받을 칸이 없어야(null) 한다.
        Assert.That(day, Is.Null);
    }

    [Test]
    public void GetCheckedCount_3칸이고_마지막_수령이_오늘이면_3을_돌려준다()
    {
        // 준비: 3칸이고 오늘 받은 상태를 만든다.
        Attendance attendance = new Attendance(3, Today);

        // 실행: 체크로 보일 칸 수를 묻는다.
        int count = attendance.GetCheckedCount(Today);

        // 확인: 3이어야 한다.
        Assert.That(count, Is.EqualTo(3));
    }

    [Test]
    public void CanClaim_3칸이고_마지막_수령이_어제이면_true를_돌려준다()
    {
        // 준비: 3칸이고 어제 받은 상태를 만든다.
        Attendance attendance = new Attendance(3, Yesterday);

        // 실행: 오늘 받을 수 있는지 묻는다.
        bool result = attendance.CanClaim(Today);

        // 확인: 받을 수 있어야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void GetClaimableDay_3칸이고_마지막_수령이_어제이면_4를_돌려준다()
    {
        // 준비: 3칸이고 어제 받은 상태를 만든다.
        Attendance attendance = new Attendance(3, Yesterday);

        // 실행: 오늘 받을 칸을 묻는다.
        int? day = attendance.GetClaimableDay(Today);

        // 확인: 4일차여야 한다.
        Assert.That(day, Is.EqualTo(4));
    }

    [Test]
    public void GetCheckedCount_3칸이고_마지막_수령이_어제이면_3을_돌려준다()
    {
        // 준비: 3칸이고 어제 받은 상태를 만든다.
        Attendance attendance = new Attendance(3, Yesterday);

        // 실행: 체크로 보일 칸 수를 묻는다.
        int count = attendance.GetCheckedCount(Today);

        // 확인: 3이어야 한다.
        Assert.That(count, Is.EqualTo(3));
    }

    [TestCase(0)]
    [TestCase(7)]
    public void 생성자_0칸과_7칸은_예외_없이_만들어진다(int claimedCount)
    {
        // 실행과 확인: 경계의 칸 수로 만들어도 예외가 나지 않아야 한다.
        Assert.DoesNotThrow(() => new Attendance(claimedCount, Yesterday));
    }

    [Test]
    public void 생성자_시각이_들어_있는_날짜예_14시_30분를_주면_LastClaimDate는_시각이_0시인_같은_날이다()
    {
        // 준비와 실행: 오늘 14시 30분을 마지막 수령 날짜로 준다.
        Attendance attendance = new Attendance(3, Today.AddHours(14).AddMinutes(30));

        // 확인: 시각이 0시인 오늘이어야 한다.
        Assert.That(attendance.LastClaimDate, Is.EqualTo(Today));
    }

    [Test]
    public void CanClaim_마지막_수령이_한참_전_과거7일_전이면_true를_돌려준다()
    {
        // 준비: 7일 전에 받은 상태를 만든다.
        Attendance attendance = new Attendance(3, Today.AddDays(-7));

        // 실행: 오늘 받을 수 있는지 묻는다.
        bool result = attendance.CanClaim(Today);

        // 확인: 받을 수 있어야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void CanClaim_마지막_수령이_미래내일이면_true를_돌려준다()
    {
        // 준비: 마지막 수령 날짜가 내일인 상태를 만든다.
        Attendance attendance = new Attendance(3, Tomorrow);

        // 실행: 오늘 받을 수 있는지 묻는다.
        bool result = attendance.CanClaim(Today);

        // 확인: 받을 수 있어야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void CanClaim_마지막_수령이_오늘_0시이고_today가_오늘_14시_30분이면_false를_돌려준다()
    {
        // 준비: 오늘 0시에 받은 상태를 만든다.
        Attendance attendance = new Attendance(3, Today);

        // 실행: 오늘 14시 30분으로 받을 수 있는지 묻는다.
        bool result = attendance.CanClaim(Today.AddHours(14).AddMinutes(30));

        // 확인: 같은 날이라 받을 수 없어야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void GetClaimableDay_마지막_수령이_미래이면_ClaimedCount_나머지_7_더하기_1을_돌려준다_3칸이면_4()
    {
        // 준비: 3칸이고 마지막 수령 날짜가 내일인 상태를 만든다.
        Attendance attendance = new Attendance(3, Tomorrow);

        // 실행: 오늘 받을 칸을 묻는다.
        int? day = attendance.GetClaimableDay(Today);

        // 확인: 3 % 7 + 1 = 4일차여야 한다.
        Assert.That(day, Is.EqualTo(4));
    }

    [Test]
    public void GetClaimableDay_7칸이고_마지막_수령이_어제이면_1을_돌려준다_새_바퀴()
    {
        // 준비: 7칸을 모두 받았고 어제 받은 상태를 만든다.
        Attendance attendance = new Attendance(7, Yesterday);

        // 실행: 오늘 받을 칸을 묻는다.
        int? day = attendance.GetClaimableDay(Today);

        // 확인: 새 바퀴의 1일차여야 한다.
        Assert.That(day, Is.EqualTo(1));
    }

    [Test]
    public void GetCheckedCount_7칸이고_마지막_수령이_어제이면_0을_돌려준다_새_바퀴_첫_열람()
    {
        // 준비: 7칸을 모두 받았고 어제 받은 상태를 만든다.
        Attendance attendance = new Attendance(7, Yesterday);

        // 실행: 체크로 보일 칸 수를 묻는다.
        int count = attendance.GetCheckedCount(Today);

        // 확인: 새 바퀴라 0이어야 한다.
        Assert.That(count, Is.EqualTo(0));
    }

    [Test]
    public void GetCheckedCount_7칸이고_마지막_수령이_오늘이면_7을_돌려준다()
    {
        // 준비: 7칸째를 오늘 받은 상태를 만든다.
        Attendance attendance = new Attendance(7, Today);

        // 실행: 체크로 보일 칸 수를 묻는다.
        int count = attendance.GetCheckedCount(Today);

        // 확인: 7이어야 한다.
        Assert.That(count, Is.EqualTo(7));
    }

    [Test]
    public void GetClaimableDay_7칸이고_마지막_수령이_오늘이면_null을_돌려준다()
    {
        // 준비: 7칸째를 오늘 받은 상태를 만든다.
        Attendance attendance = new Attendance(7, Today);

        // 실행: 오늘 받을 칸을 묻는다.
        int? day = attendance.GetClaimableDay(Today);

        // 확인: 받을 칸이 없어야(null) 한다.
        Assert.That(day, Is.Null);
    }

    [Test]
    public void 생성자_claimedCount가_마이너스_1이면_ArgumentOutOfRangeException을_던진다()
    {
        // 실행과 확인: -1칸으로 만들면 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Attendance(-1));
    }

    [Test]
    public void 생성자_claimedCount가_8이면_ArgumentOutOfRangeException을_던진다()
    {
        // 실행과 확인: 8칸으로 만들면 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Attendance(8));
    }

    [Test]
    public void TryClaim_0칸이고_날짜가_없으면_오늘_수령할_때_true를_돌려준다()
    {
        // 준비: 처음 출석하는 상태(0칸, 날짜 없음)를 만든다.
        Attendance attendance = new Attendance();

        // 실행: 오늘 수령한다.
        bool result = attendance.TryClaim(Today);

        // 확인: 수령에 성공해야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void TryClaim_0칸이고_날짜가_없으면_오늘_수령한_뒤_ClaimedCount는_1이다()
    {
        // 준비: 처음 출석하는 상태(0칸, 날짜 없음)를 만든다.
        Attendance attendance = new Attendance();

        // 실행: 오늘 수령한다.
        attendance.TryClaim(Today);

        // 확인: 받은 칸 수는 1이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
    }

    [Test]
    public void TryClaim_0칸이고_날짜가_없으면_오늘_수령한_뒤_LastClaimDate는_오늘이다()
    {
        // 준비: 처음 출석하는 상태(0칸, 날짜 없음)를 만든다.
        Attendance attendance = new Attendance();

        // 실행: 오늘 수령한다.
        attendance.TryClaim(Today);

        // 확인: 마지막 수령 날짜는 오늘이어야 한다.
        Assert.That(attendance.LastClaimDate, Is.EqualTo(Today));
    }

    [Test]
    public void TryClaim_0칸이고_날짜가_없으면_오늘_수령한_뒤_CanClaim오늘은_false다()
    {
        // 준비: 처음 출석하는 상태(0칸, 날짜 없음)를 만든다.
        Attendance attendance = new Attendance();

        // 실행: 오늘 수령한다.
        attendance.TryClaim(Today);

        // 확인: 오늘은 더 받을 수 없어야 한다.
        Assert.That(attendance.CanClaim(Today), Is.False);
    }

    [Test]
    public void TryClaim_3칸이고_마지막_수령이_어제이면_오늘_수령한_뒤_ClaimedCount는_4다()
    {
        // 준비: 3칸을 어제 받은 상태를 만든다.
        Attendance attendance = new Attendance(3, Yesterday);

        // 실행: 오늘 수령한다.
        attendance.TryClaim(Today);

        // 확인: 받은 칸 수는 4여야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(4));
    }

    [Test]
    public void TryClaim_6칸이고_마지막_수령이_어제이면_오늘_수령한_뒤_ClaimedCount는_7이다()
    {
        // 준비: 6칸을 어제 받은 상태를 만든다.
        Attendance attendance = new Attendance(6, Yesterday);

        // 실행: 오늘 수령한다.
        attendance.TryClaim(Today);

        // 확인: 받은 칸 수는 7이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(7));
    }

    [Test]
    public void TryClaim_7칸이고_마지막_수령이_어제이면_오늘_수령한_뒤_ClaimedCount는_1이다_새_바퀴()
    {
        // 준비: 7칸을 어제 받은 상태를 만든다.
        Attendance attendance = new Attendance(7, Yesterday);

        // 실행: 오늘 수령한다.
        attendance.TryClaim(Today);

        // 확인: 새 바퀴의 첫 칸이라 받은 칸 수는 1이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
    }

    [Test]
    public void 시각이_든_날짜오늘_14시_30분로_수령하면_LastClaimDate는_시각이_0시인_오늘이다()
    {
        // 준비: 처음 출석하는 상태와 오늘 14시 30분을 만든다.
        Attendance attendance = new Attendance();
        DateTime todayAfternoon = Today.AddHours(14).AddMinutes(30);

        // 실행: 시각이 든 날짜로 수령한다.
        attendance.TryClaim(todayAfternoon);

        // 확인: 마지막 수령 날짜는 시각이 0시인 오늘이어야 한다.
        Assert.That(attendance.LastClaimDate, Is.EqualTo(Today));
    }

    [Test]
    public void TryClaim_1칸이고_마지막_수령이_오늘이면_다시_수령할_때_false를_돌려준다()
    {
        // 준비: 오늘 1칸을 받은 상태를 만든다.
        Attendance attendance = new Attendance(1, Today);

        // 실행: 같은 날 다시 수령한다.
        bool result = attendance.TryClaim(Today);

        // 확인: 거부되어야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void TryClaim_1칸이고_마지막_수령이_오늘이면_다시_수령해도_ClaimedCount는_1_그대로다()
    {
        // 준비: 오늘 1칸을 받은 상태를 만든다.
        Attendance attendance = new Attendance(1, Today);

        // 실행: 같은 날 다시 수령한다.
        attendance.TryClaim(Today);

        // 확인: 받은 칸 수는 1 그대로여야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
    }

    [Test]
    public void TryClaim_1칸이고_마지막_수령이_오늘이면_다시_수령해도_LastClaimDate는_오늘_그대로다()
    {
        // 준비: 오늘 1칸을 받은 상태를 만든다.
        Attendance attendance = new Attendance(1, Today);

        // 실행: 같은 날 다시 수령한다.
        attendance.TryClaim(Today);

        // 확인: 마지막 수령 날짜는 오늘 그대로여야 한다.
        Assert.That(attendance.LastClaimDate, Is.EqualTo(Today));
    }

    [Test]
    public void CanClaim_1칸이고_마지막_수령이_어제이면_true를_돌려준다()
    {
        // 준비: 어제 1칸을 받은 상태를 만든다.
        Attendance attendance = new Attendance(1, Yesterday);

        // 실행: 오늘 받을 수 있는지 묻는다.
        bool result = attendance.CanClaim(Today);

        // 확인: 날짜가 바뀌었으니 받을 수 있어야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void GetClaimableDay_1칸이고_마지막_수령이_어제이면_2를_돌려준다()
    {
        // 준비: 어제 1칸을 받은 상태를 만든다.
        Attendance attendance = new Attendance(1, Yesterday);

        // 실행: 오늘 받을 칸을 묻는다.
        int? result = attendance.GetClaimableDay(Today);

        // 확인: 다음 칸인 2여야 한다.
        Assert.That(result, Is.EqualTo(2));
    }

    [Test]
    public void TryClaim_1칸이고_마지막_수령이_어제이면_오늘_수령한_뒤_ClaimedCount는_2다()
    {
        // 준비: 어제 1칸을 받은 상태를 만든다.
        Attendance attendance = new Attendance(1, Yesterday);

        // 실행: 오늘 수령한다.
        attendance.TryClaim(Today);

        // 확인: 받은 칸 수는 2여야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(2));
    }

    [Test]
    public void GetClaimableDay_2칸이고_마지막_수령이_어제인_출석을_오늘_수령한_뒤_오늘_받을_칸은_null이다()
    {
        // 준비: 어제 2칸을 받은 상태를 만들고 오늘 수령한다.
        Attendance attendance = new Attendance(2, Yesterday);
        attendance.TryClaim(Today);

        // 실행: 오늘 받을 칸을 다시 묻는다.
        int? result = attendance.GetClaimableDay(Today);

        // 확인: 오늘은 이미 받았으니 받을 칸이 없어야 한다.
        Assert.That(result, Is.Null);
    }

    [Test]
    public void CanClaim_2칸이고_마지막_수령이_사흘_전이면_true를_돌려준다()
    {
        // 준비: 사흘 전에 2칸을 받은 상태(하루 이상 거름)를 만든다.
        Attendance attendance = new Attendance(2, Today.AddDays(-3));

        // 실행: 오늘 받을 수 있는지 묻는다.
        bool result = attendance.CanClaim(Today);

        // 확인: 받을 수 있어야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void GetClaimableDay_2칸이고_마지막_수령이_사흘_전이면_3을_돌려준다1로_돌아가지_않는다()
    {
        // 준비: 사흘 전에 2칸을 받은 상태(하루 이상 거름)를 만든다.
        Attendance attendance = new Attendance(2, Today.AddDays(-3));

        // 실행: 오늘 받을 칸을 묻는다.
        int? result = attendance.GetClaimableDay(Today);

        // 확인: 거른 날이 있어도 진행이 이어져 3이어야 한다.
        Assert.That(result, Is.EqualTo(3));
    }

    [Test]
    public void CanClaim_마지막_수령이_오늘_0시이고_today가_오늘_23시_59분_59초이면_false를_돌려준다()
    {
        // 준비: 오늘 0시에 받은 상태를 만든다.
        Attendance attendance = new Attendance(3, Today);

        // 실행: 오늘 자정 직전(23시 59분 59초)으로 받을 수 있는지 묻는다.
        bool result = attendance.CanClaim(Today.AddDays(1).AddSeconds(-1));

        // 확인: 아직 같은 날이라 받을 수 없어야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void CanClaim_마지막_수령이_오늘_0시이고_today가_내일_0시이면_true를_돌려준다()
    {
        // 준비: 오늘 0시에 받은 상태를 만든다.
        Attendance attendance = new Attendance(3, Today);

        // 실행: 자정 직후(내일 0시)로 받을 수 있는지 묻는다.
        bool result = attendance.CanClaim(Tomorrow);

        // 확인: 날짜가 바뀌었으니 받을 수 있어야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void GetCheckedCount_6칸이고_마지막_수령이_어제인_출석을_오늘_수령한_뒤_오늘_체크로_보일_칸_수는_7이다()
    {
        // 준비: 어제 6칸을 받은 상태를 만들고 오늘 7일차를 수령한다.
        Attendance attendance = new Attendance(6, Yesterday);
        attendance.TryClaim(Today);

        // 실행: 오늘 체크로 보일 칸 수를 묻는다.
        int result = attendance.GetCheckedCount(Today);

        // 확인: 7칸이 모두 체크로 보여야 한다.
        Assert.That(result, Is.EqualTo(7));
    }

    [Test]
    public void CanClaim_6칸이고_마지막_수령이_어제인_출석을_오늘_수령한_뒤_오늘은_false를_돌려준다()
    {
        // 준비: 어제 6칸을 받은 상태를 만들고 오늘 7일차를 수령한다.
        Attendance attendance = new Attendance(6, Yesterday);
        attendance.TryClaim(Today);

        // 실행: 오늘 다시 받을 수 있는지 묻는다.
        bool result = attendance.CanClaim(Today);

        // 확인: 오늘은 더 받을 수 없어야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void CanClaim_7칸이고_마지막_수령이_오늘이면_false를_돌려준다()
    {
        // 준비: 오늘 7칸을 다 받은 상태를 만든다.
        Attendance attendance = new Attendance(7, Today);

        // 실행: 오늘 받을 수 있는지 묻는다.
        bool result = attendance.CanClaim(Today);

        // 확인: 받을 수 없어야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void CanClaim_7칸이고_마지막_수령이_어제이면_true를_돌려준다()
    {
        // 준비: 어제 7칸을 다 받은 상태를 만든다.
        Attendance attendance = new Attendance(7, Yesterday);

        // 실행: 오늘 받을 수 있는지 묻는다.
        bool result = attendance.CanClaim(Today);

        // 확인: 새 바퀴의 1일차를 받을 수 있어야 한다.
        Assert.That(result, Is.True);
    }
}
