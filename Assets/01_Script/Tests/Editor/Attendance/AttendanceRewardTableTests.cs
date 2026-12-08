using System;
using System.Collections.Generic;
using System.Globalization;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

// AttendanceRewardTableSO의 보상 읽기와 검사 규칙(Validate)을 확인하는 테스트.
public class AttendanceRewardTableTests
{
    private const string AssetPath = "Assets/07_Data/AttendanceRewardTable.asset";

    // 테스트에서 만든 표. 테스트가 끝나면 지운다.
    private readonly List<AttendanceRewardTableSO> _tables = new List<AttendanceRewardTableSO>();

    [TearDown]
    public void TearDown()
    {
        // 만든 표를 모두 지운다.
        foreach (AttendanceRewardTableSO table in _tables)
        {
            Object.DestroyImmediate(table);
        }

        _tables.Clear();
    }

    // 기획 값 표는 고치지 않고 JSON으로 직렬화 필드 _rewards를 채워 만든다.
    private AttendanceRewardTableSO CreateTable(params (CurrencyType Type, double Amount)[] rewards)
    {
        // 보상 줄마다 {"_type":종류,"_amount":수량} JSON을 만든다.
        string[] items = new string[rewards.Length];
        for (int i = 0; i < rewards.Length; i++)
        {
            items[i] = "{\"_type\":" + (int)rewards[i].Type
                + ",\"_amount\":" + rewards[i].Amount.ToString("R", CultureInfo.InvariantCulture) + "}";
        }

        // 표를 만들고 보상 목록을 채운 뒤, 끝나면 지우도록 기억해 둔다.
        AttendanceRewardTableSO table = ScriptableObject.CreateInstance<AttendanceRewardTableSO>();
        JsonUtility.FromJsonOverwrite("{\"_rewards\":[" + string.Join(",", items) + "]}", table);
        _tables.Add(table);
        return table;
    }

    // 정의서 3장의 7칸 값으로 표를 만든다.
    private AttendanceRewardTableSO CreateValidTable()
    {
        return CreateTable(
            (CurrencyType.Gold, 100), (CurrencyType.Gold, 100), (CurrencyType.Gem, 5),
            (CurrencyType.Gold, 100), (CurrencyType.Gold, 100), (CurrencyType.Gem, 5),
            (CurrencyType.Gem, 100));
    }

    // 실제 보상 표 에셋을 읽는다. 없으면 이유를 적고 실패한다.
    private static AttendanceRewardTableSO LoadAsset()
    {
        AttendanceRewardTableSO asset = AssetDatabase.LoadAssetAtPath<AttendanceRewardTableSO>(AssetPath);
        Assert.That(asset, Is.Not.Null, "에셋이 없습니다: " + AssetPath);
        return asset;
    }

    [Test]
    public void 에셋에서_1일차를_읽으면_골드_100이다()
    {
        // 준비: 실제 보상 표 에셋을 읽는다.
        AttendanceRewardTableSO table = LoadAsset();

        // 실행: 1일차 보상을 읽는다.
        Currency reward = table.GetReward(1);

        // 확인: 골드 100이어야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gold, 100)));
    }

    [Test]
    public void 에셋에서_3일차를_읽으면_젬_5다()
    {
        // 준비: 실제 보상 표 에셋을 읽는다.
        AttendanceRewardTableSO table = LoadAsset();

        // 실행: 3일차 보상을 읽는다.
        Currency reward = table.GetReward(3);

        // 확인: 젬 5여야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gem, 5)));
    }

    [Test]
    public void 에셋에서_7일차를_읽으면_젬_100이다()
    {
        // 준비: 실제 보상 표 에셋을 읽는다.
        AttendanceRewardTableSO table = LoadAsset();

        // 실행: 7일차 보상을 읽는다.
        Currency reward = table.GetReward(7);

        // 확인: 젬 100이어야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gem, 100)));
    }

    [Test]
    public void 항목_7개_수량_모두_0_초과_종류_Gold_또는_Gem인_표는_빈_목록을_돌려준다()
    {
        // 준비: 규칙에 맞는 7칸 표를 만든다.
        AttendanceRewardTableSO table = CreateValidTable();

        // 실행: 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTableSO.Validate(table);

        // 확인: 틀린 점이 없어야 한다.
        Assert.That(errors, Is.Empty);
    }

    [Test]
    public void 에셋은_빈_목록을_돌려준다()
    {
        // 준비: 실제 보상 표 에셋을 읽는다.
        AttendanceRewardTableSO table = LoadAsset();

        // 실행: 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTableSO.Validate(table);

        // 확인: 틀린 점이 없어야 한다.
        Assert.That(errors, Is.Empty);
    }

    [Test]
    public void GetReward_1일차와_7일차_양_끝는_예외_없이_읽힌다()
    {
        // 준비: 7칸 표를 만든다.
        AttendanceRewardTableSO table = CreateValidTable();

        // 실행과 확인: 양 끝 칸을 읽어도 예외가 나지 않아야 한다.
        Assert.DoesNotThrow(() => table.GetReward(1));
        Assert.DoesNotThrow(() => table.GetReward(7));
    }

    [Test]
    public void 항목이_6개이면_항목_수가_7이어야_한다는_이유가_든_목록을_돌려준다()
    {
        // 준비: 6칸 표를 만든다.
        AttendanceRewardTableSO table = CreateTable(
            (CurrencyType.Gold, 100), (CurrencyType.Gold, 100), (CurrencyType.Gem, 5),
            (CurrencyType.Gold, 100), (CurrencyType.Gold, 100), (CurrencyType.Gem, 5));

        // 실행: 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTableSO.Validate(table);

        // 확인: 항목 수 이유가 들어 있어야 한다.
        Assert.That(errors, Has.Some.Contains("항목 수"));
    }

    [Test]
    public void 항목이_8개이면_항목_수가_7이어야_한다는_이유가_든_목록을_돌려준다()
    {
        // 준비: 8칸 표를 만든다.
        AttendanceRewardTableSO table = CreateTable(
            (CurrencyType.Gold, 100), (CurrencyType.Gold, 100), (CurrencyType.Gem, 5),
            (CurrencyType.Gold, 100), (CurrencyType.Gold, 100), (CurrencyType.Gem, 5),
            (CurrencyType.Gem, 100), (CurrencyType.Gold, 100));

        // 실행: 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTableSO.Validate(table);

        // 확인: 항목 수 이유가 들어 있어야 한다.
        Assert.That(errors, Has.Some.Contains("항목 수"));
    }

    [Test]
    public void 수량이_0인_항목이_있으면_그_칸_번호가_든_목록을_돌려준다()
    {
        // 준비: 3일차 수량이 0인 표를 만든다.
        AttendanceRewardTableSO table = CreateTable(
            (CurrencyType.Gold, 100), (CurrencyType.Gold, 100), (CurrencyType.Gem, 0),
            (CurrencyType.Gold, 100), (CurrencyType.Gold, 100), (CurrencyType.Gem, 5),
            (CurrencyType.Gem, 100));

        // 실행: 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTableSO.Validate(table);

        // 확인: 3일차가 적힌 이유가 들어 있어야 한다.
        Assert.That(errors, Has.Some.Contains("3일차"));
    }

    [Test]
    public void 수량이_0보다_아주_조금_큰_항목_0점5만_있는_표는_빈_목록을_돌려준다()
    {
        // 준비: 7칸 모두 수량이 0.5인 표를 만든다.
        AttendanceRewardTableSO table = CreateTable(
            (CurrencyType.Gold, 0.5), (CurrencyType.Gold, 0.5), (CurrencyType.Gem, 0.5),
            (CurrencyType.Gold, 0.5), (CurrencyType.Gold, 0.5), (CurrencyType.Gem, 0.5),
            (CurrencyType.Gem, 0.5));

        // 실행: 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTableSO.Validate(table);

        // 확인: 틀린 점이 없어야 한다.
        Assert.That(errors, Is.Empty);
    }

    [Test]
    public void day가_0이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 7칸 표를 만든다.
        AttendanceRewardTableSO table = CreateValidTable();

        // 실행과 확인: 0일차를 읽으면 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => table.GetReward(0));
    }

    [Test]
    public void day가_8이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 7칸 표를 만든다.
        AttendanceRewardTableSO table = CreateValidTable();

        // 실행과 확인: 8일차를 읽으면 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => table.GetReward(8));
    }

    [Test]
    public void GetReward_7칸_표에서_day가_8이면_던지는_ArgumentOutOfRangeException의_메시지에_허용_범위_1부터_7이_든다()
    {
        // 준비: 7칸 표를 만든다.
        AttendanceRewardTableSO table = CreateValidTable();

        // 실행: 8일차를 읽어 범위 예외를 받는다.
        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(() => table.GetReward(8));

        // 확인: 메시지에 허용 범위 1~7이 들어 있어야 한다.
        Assert.That(exception.Message, Does.Contain("1~7"));
    }

    [Test]
    public void null을_주면_연결되지_않았다는_한_줄이_든_목록을_돌려준다()
    {
        // 실행: 연결되지 않은 표(null)를 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTableSO.Validate(null);

        // 확인: 연결되지 않았다는 이유 한 줄만 있어야 한다.
        Assert.That(errors, Has.Count.EqualTo(1));
        Assert.That(errors[0], Does.Contain("연결되지 않았습니다"));
    }

    [Test]
    public void 수량이_음수인_항목이_있으면_그_칸_번호가_든_목록을_돌려준다()
    {
        // 준비: 2일차 수량이 음수인 표를 만든다.
        AttendanceRewardTableSO table = CreateTable(
            (CurrencyType.Gold, 100), (CurrencyType.Gold, -100), (CurrencyType.Gem, 5),
            (CurrencyType.Gold, 100), (CurrencyType.Gold, 100), (CurrencyType.Gem, 5),
            (CurrencyType.Gem, 100));

        // 실행: 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTableSO.Validate(table);

        // 확인: 2일차가 적힌 이유가 들어 있어야 한다.
        Assert.That(errors, Has.Some.Contains("2일차"));
    }

    [Test]
    public void 수량이_NaN인_항목이_있으면_그_칸_번호가_든_목록을_돌려준다()
    {
        // 준비: 5일차 수량이 NaN인 표를 만든다.
        AttendanceRewardTableSO table = CreateTable(
            (CurrencyType.Gold, 100), (CurrencyType.Gold, 100), (CurrencyType.Gem, 5),
            (CurrencyType.Gold, 100), (CurrencyType.Gold, double.NaN), (CurrencyType.Gem, 5),
            (CurrencyType.Gem, 100));

        // 실행: 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTableSO.Validate(table);

        // 확인: 5일차가 적힌 이유가 들어 있어야 한다.
        Assert.That(errors, Has.Some.Contains("5일차"));
    }

    [Test]
    public void 종류가_Count인_항목이_있으면_그_칸_번호가_든_목록을_돌려준다()
    {
        // 준비: 6일차 종류가 Count인 표를 만든다.
        AttendanceRewardTableSO table = CreateTable(
            (CurrencyType.Gold, 100), (CurrencyType.Gold, 100), (CurrencyType.Gem, 5),
            (CurrencyType.Gold, 100), (CurrencyType.Gold, 100), (CurrencyType.Count, 5),
            (CurrencyType.Gem, 100));

        // 실행: 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTableSO.Validate(table);

        // 확인: 6일차가 적힌 이유가 들어 있어야 한다.
        Assert.That(errors, Has.Some.Contains("6일차"));
    }

    [Test]
    public void 항목이_6개이고_수량이_0인_항목도_있으면_두_가지_이유가_모두_목록에_든다()
    {
        // 준비: 6칸이고 1일차 수량이 0인 표를 만든다.
        AttendanceRewardTableSO table = CreateTable(
            (CurrencyType.Gold, 0), (CurrencyType.Gold, 100), (CurrencyType.Gem, 5),
            (CurrencyType.Gold, 100), (CurrencyType.Gold, 100), (CurrencyType.Gem, 5));

        // 실행: 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTableSO.Validate(table);

        // 확인: 항목 수 이유와 1일차 수량 이유가 모두 들어 있어야 한다.
        Assert.That(errors, Has.Some.Contains("항목 수"));
        Assert.That(errors, Has.Some.Contains("1일차"));
    }

    [Test]
    public void GetReward_1부터_7일차_수량이_골드_1부터_7로_모두_다른_표에서_3칸이고_마지막_수령이_어제인_출석의_오늘_받을_칸으로_읽으면_골드_4다()
    {
        // 준비: 칸마다 수량이 다른 표와 3칸을 어제 받은 출석을 만든다.
        AttendanceRewardTableSO table = CreateTable(
            (CurrencyType.Gold, 1), (CurrencyType.Gold, 2), (CurrencyType.Gold, 3),
            (CurrencyType.Gold, 4), (CurrencyType.Gold, 5), (CurrencyType.Gold, 6),
            (CurrencyType.Gold, 7));
        DateTime today = new DateTime(2026, 1, 15);
        Attendance attendance = new Attendance(3, today.AddDays(-1));

        // 실행: 수령 전에 오늘 받을 칸의 보상을 읽는다.
        Currency reward = table.GetReward(attendance.GetClaimableDay(today).Value);

        // 확인: 4일차 보상인 골드 4여야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gold, 4)));
    }

    [Test]
    public void 에셋에서_2칸이고_마지막_수령이_어제인_출석의_오늘_받을_칸으로_읽으면_젬_5다()
    {
        // 준비: 실제 보상 표 에셋과 2칸을 어제 받은 출석을 만든다.
        AttendanceRewardTableSO table = LoadAsset();
        DateTime today = new DateTime(2026, 1, 15);
        Attendance attendance = new Attendance(2, today.AddDays(-1));

        // 실행: 수령 전에 오늘 받을 칸의 보상을 읽는다.
        Currency reward = table.GetReward(attendance.GetClaimableDay(today).Value);

        // 확인: 3일차 보상인 젬 5여야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gem, 5)));
    }

    [Test]
    public void 에셋에서_2칸이고_마지막_수령이_어제인_출석을_오늘_수령한_뒤_내일_받을_칸으로_읽으면_골드_100이다()
    {
        // 준비: 실제 보상 표 에셋과 2칸을 어제 받은 출석을 만들고 오늘 수령한다.
        AttendanceRewardTableSO table = LoadAsset();
        DateTime today = new DateTime(2026, 1, 15);
        Attendance attendance = new Attendance(2, today.AddDays(-1));
        attendance.TryClaim(today);

        // 실행: 내일 받을 칸의 보상을 읽는다.
        Currency reward = table.GetReward(attendance.GetClaimableDay(today.AddDays(1)).Value);

        // 확인: 4일차 보상인 골드 100이어야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gold, 100)));
    }
}
