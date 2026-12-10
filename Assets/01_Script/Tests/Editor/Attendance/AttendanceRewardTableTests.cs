using System;
using NUnit.Framework;

// AttendanceRewardTable의 CSV 읽기(Parse), 검사 규칙, 보상 읽기를 확인하는 테스트.
public class AttendanceRewardTableTests
{
    private const string Header = "day,type,amount\n";

    // 게임 서버(capybara-server)의 tables/attendance_rewards.csv와 같은 내용.
    private const string ServerCsv = Header
        + "1,Gold,100\n2,Gold,100\n3,Gem,5\n4,Gold,100\n5,Gold,100\n6,Gem,5\n7,Gem,100\n";

    // Parse가 FormatException을 던지는지 확인하고 그 메시지를 돌려준다.
    private static string ParseError(string csv)
    {
        FormatException exception = Assert.Throws<FormatException>(() => AttendanceRewardTable.Parse(csv));
        return exception.Message;
    }

    [Test]
    public void 서버_CSV에서_1일차를_읽으면_골드_100이다()
    {
        // 준비: 서버 CSV를 읽는다.
        AttendanceRewardTable table = AttendanceRewardTable.Parse(ServerCsv);

        // 실행과 확인: 1일차 보상이 골드 100이어야 한다.
        Assert.That(table.GetReward(1), Is.EqualTo(new Currency(CurrencyType.Gold, 100)));
    }

    [Test]
    public void 서버_CSV에서_3일차를_읽으면_젬_5다()
    {
        // 준비: 서버 CSV를 읽는다.
        AttendanceRewardTable table = AttendanceRewardTable.Parse(ServerCsv);

        // 실행과 확인: 3일차 보상이 젬 5여야 한다.
        Assert.That(table.GetReward(3), Is.EqualTo(new Currency(CurrencyType.Gem, 5)));
    }

    [Test]
    public void 서버_CSV에서_7일차를_읽으면_젬_100이다()
    {
        // 준비: 서버 CSV를 읽는다.
        AttendanceRewardTable table = AttendanceRewardTable.Parse(ServerCsv);

        // 실행과 확인: 7일차 보상이 젬 100이어야 한다.
        Assert.That(table.GetReward(7), Is.EqualTo(new Currency(CurrencyType.Gem, 100)));
    }

    [Test]
    public void BOM과_CRLF_줄바꿈이_있어도_같은_표로_읽는다()
    {
        // 준비: 엑셀이 내보낸 것처럼 BOM을 붙이고 줄바꿈을 CRLF로 바꾼다.
        string csv = "﻿" + ServerCsv.Replace("\n", "\r\n");

        // 실행: 읽는다.
        AttendanceRewardTable table = AttendanceRewardTable.Parse(csv);

        // 확인: 양 끝 칸이 서버 CSV와 같아야 한다.
        Assert.That(table.GetReward(1), Is.EqualTo(new Currency(CurrencyType.Gold, 100)));
        Assert.That(table.GetReward(7), Is.EqualTo(new Currency(CurrencyType.Gem, 100)));
    }

    [Test]
    public void 줄_순서가_섞여도_day_값의_칸에_넣는다()
    {
        // 준비: 7일차 줄을 맨 앞에 둔다.
        string csv = Header + "7,Gem,100\n1,Gold,1\n2,Gold,2\n3,Gold,3\n4,Gold,4\n5,Gold,5\n6,Gold,6\n";

        // 실행: 읽는다.
        AttendanceRewardTable table = AttendanceRewardTable.Parse(csv);

        // 확인: 1일차는 골드 1, 7일차는 젬 100이어야 한다.
        Assert.That(table.GetReward(1), Is.EqualTo(new Currency(CurrencyType.Gold, 1)));
        Assert.That(table.GetReward(7), Is.EqualTo(new Currency(CurrencyType.Gem, 100)));
    }

    [Test]
    public void 수량이_0점5인_칸은_규칙에_맞는다()
    {
        // 준비: 3일차 수량이 0.5인 CSV를 만든다.
        string csv = ServerCsv.Replace("3,Gem,5", "3,Gem,0.5");

        // 실행: 읽는다.
        AttendanceRewardTable table = AttendanceRewardTable.Parse(csv);

        // 확인: 3일차가 젬 0.5여야 한다.
        Assert.That(table.GetReward(3), Is.EqualTo(new Currency(CurrencyType.Gem, 0.5)));
    }

    [Test]
    public void 칸_이름_줄이_없으면_칸_이름을_알리는_FormatException을_던진다()
    {
        // 실행과 확인: 칸 이름 없이 값만 있으면 칸 이름 이유가 나와야 한다.
        Assert.That(ParseError("1,Gold,100\n"), Does.Contain("칸 이름"));
    }

    [Test]
    public void null을_주면_칸_이름을_알리는_FormatException을_던진다()
    {
        // 실행과 확인: 비어 있으면 칸 이름 이유가 나와야 한다.
        Assert.That(ParseError(null), Does.Contain("칸 이름"));
    }

    [Test]
    public void 여섯_줄만_있으면_7일차가_없다는_이유를_알린다()
    {
        // 준비: 6줄만 있는 CSV를 만든다.
        string csv = ServerCsv.Replace("7,Gem,100\n", string.Empty);

        // 실행과 확인: 7일차가 없다는 이유가 나와야 한다.
        Assert.That(ParseError(csv), Does.Contain("7일차 줄이 없습니다"));
    }

    [Test]
    public void 같은_일차가_두_번_나오면_두_번_나온다는_이유를_알린다()
    {
        // 준비: 3일차 줄을 하나 더 넣는다.
        string csv = ServerCsv + "3,Gem,5\n";

        // 실행과 확인: 3일차가 두 번 나온다는 이유가 나와야 한다.
        Assert.That(ParseError(csv), Does.Contain("3일차 줄이 두 번"));
    }

    [Test]
    public void 일차가_8이면_일차_범위를_알린다()
    {
        // 준비: 8일차 줄을 더한다.
        string csv = ServerCsv + "8,Gold,100\n";

        // 실행과 확인: 일차 범위 1~7 이유가 나와야 한다.
        Assert.That(ParseError(csv), Does.Contain("1~7"));
    }

    [Test]
    public void 수량이_0인_칸이_있으면_그_칸_번호를_알린다()
    {
        // 준비: 3일차 수량을 0으로 바꾼다.
        string csv = ServerCsv.Replace("3,Gem,5", "3,Gem,0");

        // 실행과 확인: 3일차 이유가 나와야 한다.
        Assert.That(ParseError(csv), Does.Contain("3일차: 수량"));
    }

    [Test]
    public void 수량이_음수인_칸이_있으면_그_칸_번호를_알린다()
    {
        // 준비: 2일차 수량을 음수로 바꾼다.
        string csv = ServerCsv.Replace("2,Gold,100", "2,Gold,-100");

        // 실행과 확인: 2일차 이유가 나와야 한다.
        Assert.That(ParseError(csv), Does.Contain("2일차: 수량"));
    }

    [Test]
    public void 수량이_NaN인_칸이_있으면_그_칸_번호를_알린다()
    {
        // 준비: 5일차 수량을 NaN으로 바꾼다.
        string csv = ServerCsv.Replace("5,Gold,100", "5,Gold,NaN");

        // 실행과 확인: 5일차 이유가 나와야 한다.
        Assert.That(ParseError(csv), Does.Contain("5일차: 수량"));
    }

    [Test]
    public void 수량이_숫자가_아니면_그_칸_번호를_알린다()
    {
        // 준비: 4일차 수량을 글자로 바꾼다.
        string csv = ServerCsv.Replace("4,Gold,100", "4,Gold,abc");

        // 실행과 확인: 4일차 이유가 나와야 한다.
        Assert.That(ParseError(csv), Does.Contain("4일차: 수량"));
    }

    [Test]
    public void 종류가_Count인_칸이_있으면_그_칸_번호를_알린다()
    {
        // 준비: 6일차 종류를 Count로 바꾼다.
        string csv = ServerCsv.Replace("6,Gem,5", "6,Count,5");

        // 실행과 확인: 6일차 이유가 나와야 한다.
        Assert.That(ParseError(csv), Does.Contain("6일차: 보상 종류"));
    }

    [Test]
    public void 종류를_숫자_0으로_적으면_골드로_읽지_않고_그_칸_번호를_알린다()
    {
        // 준비: 1일차 종류를 enum 숫자 값인 0으로 바꾼다.
        string csv = ServerCsv.Replace("1,Gold,100", "1,0,100");

        // 실행과 확인: 1일차 이유가 나와야 한다.
        Assert.That(ParseError(csv), Does.Contain("1일차: 보상 종류"));
    }

    [Test]
    public void 칸이_모자란_줄이_있으면_칸이_모자라다는_이유를_알린다()
    {
        // 준비: 2일차 줄의 수량 칸을 뺀다.
        string csv = ServerCsv.Replace("2,Gold,100", "2,Gold");

        // 실행과 확인: 칸이 모자라다는 이유가 나와야 한다.
        Assert.That(ParseError(csv), Does.Contain("칸이 모자랍니다"));
    }

    [Test]
    public void 틀린_점이_여럿이면_모든_이유를_함께_알린다()
    {
        // 준비: 1일차 수량을 0으로 바꾸고 7일차 줄을 뺀다.
        string csv = ServerCsv.Replace("1,Gold,100", "1,Gold,0").Replace("7,Gem,100\n", string.Empty);

        // 실행: 읽어서 이유를 받는다.
        string message = ParseError(csv);

        // 확인: 두 이유가 모두 들어 있어야 한다.
        Assert.That(message, Does.Contain("1일차: 수량"));
        Assert.That(message, Does.Contain("7일차 줄이 없습니다"));
    }

    [Test]
    public void GetReward_1일차와_7일차_양_끝은_예외_없이_읽힌다()
    {
        // 준비: 서버 CSV를 읽는다.
        AttendanceRewardTable table = AttendanceRewardTable.Parse(ServerCsv);

        // 실행과 확인: 양 끝 칸을 읽어도 예외가 나지 않아야 한다.
        Assert.DoesNotThrow(() => table.GetReward(1));
        Assert.DoesNotThrow(() => table.GetReward(7));
    }

    [Test]
    public void GetReward_day가_0이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 서버 CSV를 읽는다.
        AttendanceRewardTable table = AttendanceRewardTable.Parse(ServerCsv);

        // 실행과 확인: 0일차를 읽으면 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => table.GetReward(0));
    }

    [Test]
    public void GetReward_day가_8이면_허용_범위_1부터_7이_든_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 서버 CSV를 읽는다.
        AttendanceRewardTable table = AttendanceRewardTable.Parse(ServerCsv);

        // 실행: 8일차를 읽어 범위 예외를 받는다.
        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(() => table.GetReward(8));

        // 확인: 메시지에 허용 범위 1~7이 들어 있어야 한다.
        Assert.That(exception.Message, Does.Contain("1~7"));
    }

    [Test]
    public void 서버_CSV에서_2칸이고_마지막_수령이_어제인_출석의_오늘_받을_칸으로_읽으면_젬_5다()
    {
        // 준비: 서버 CSV와 2칸을 어제 받은 출석을 만든다.
        AttendanceRewardTable table = AttendanceRewardTable.Parse(ServerCsv);
        DateTime today = new DateTime(2026, 1, 15);
        Attendance attendance = new Attendance(2, today.AddDays(-1));

        // 실행: 수령 전에 오늘 받을 칸의 보상을 읽는다.
        Currency reward = table.GetReward(attendance.GetClaimableDay(today).Value);

        // 확인: 3일차 보상인 젬 5여야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gem, 5)));
    }
}
