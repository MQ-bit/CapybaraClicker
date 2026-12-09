using System;
using System.Collections.Generic;
using System.Globalization;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

// RouletteRewardTableSO의 보상 읽기, 하루 횟수, 검사 규칙(Validate)을 확인하는 테스트.
public class RouletteRewardTableTests
{
    private const string AssetPath = "Assets/07_Data/RouletteRewardTable.asset";

    // 테스트에서 만든 표. 테스트가 끝나면 지운다.
    private readonly List<RouletteRewardTableSO> _tables = new List<RouletteRewardTableSO>();

    [TearDown]
    public void TearDown()
    {
        // 만든 표를 모두 지운다.
        foreach (RouletteRewardTableSO table in _tables)
        {
            Object.DestroyImmediate(table);
        }

        _tables.Clear();
    }

    // 기획 값 표는 고치지 않고 JSON으로 직렬화 필드 _rewards와 _dailySpinCount를 채워 만든다.
    private RouletteRewardTableSO CreateTable(int dailySpinCount, params (CurrencyType Type, double Amount, int Weight)[] rewards)
    {
        // 보상 줄마다 {"_type":종류,"_amount":수량,"_weight":가중치} JSON을 만든다.
        string[] items = new string[rewards.Length];
        for (int i = 0; i < rewards.Length; i++)
        {
            items[i] = "{\"_type\":" + (int)rewards[i].Type
                + ",\"_amount\":" + rewards[i].Amount.ToString("R", CultureInfo.InvariantCulture)
                + ",\"_weight\":" + rewards[i].Weight + "}";
        }

        // 표를 만들고 보상 목록과 하루 횟수를 채운 뒤, 끝나면 지우도록 기억해 둔다.
        RouletteRewardTableSO table = ScriptableObject.CreateInstance<RouletteRewardTableSO>();
        JsonUtility.FromJsonOverwrite(
            "{\"_rewards\":[" + string.Join(",", items) + "],\"_dailySpinCount\":" + dailySpinCount + "}", table);
        _tables.Add(table);
        return table;
    }

    // 정의서 3장의 여섯 줄을 고르게 바꿔 끼우려고 줄 목록으로 돌려준다.
    private static (CurrencyType Type, double Amount, int Weight)[] ValidRewards()
    {
        return new[]
        {
            (CurrencyType.Gem, 1.0, 35), (CurrencyType.Gem, 2.0, 25), (CurrencyType.Gem, 3.0, 20),
            (CurrencyType.Gem, 5.0, 12), (CurrencyType.Gem, 10.0, 6), (CurrencyType.Gem, 30.0, 2),
        };
    }

    // 실제 보상 표 에셋을 읽는다. 없으면 이유를 적고 실패한다.
    private static RouletteRewardTableSO LoadAsset()
    {
        RouletteRewardTableSO asset = AssetDatabase.LoadAssetAtPath<RouletteRewardTableSO>(AssetPath);
        Assert.That(asset, Is.Not.Null, "에셋이 없습니다: " + AssetPath);
        return asset;
    }

    [TestCase(0, 1)]
    [TestCase(3, 5)]
    [TestCase(5, 30)]
    public void 보상_표_에셋에서_칸_0_3_5를_읽으면_젬_1_젬_5_젬_30이다(int slice, double amount)
    {
        // 준비: 실제 보상 표 에셋을 읽는다.
        RouletteRewardTableSO table = LoadAsset();

        // 실행: 칸의 보상을 읽는다.
        Currency reward = table.GetReward(slice);

        // 확인: 그 칸의 젬 수량이어야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gem, amount)));
    }

    [Test]
    public void 보상_표_에셋의_하루_횟수는_3이다()
    {
        // 준비: 실제 보상 표 에셋을 읽는다.
        RouletteRewardTableSO table = LoadAsset();

        // 실행과 확인: 하루 횟수는 3이어야 한다.
        Assert.That(table.DailySpinCount, Is.EqualTo(3));
    }

    [Test]
    public void 정의서_3장의_여섯_줄과_하루_횟수_3인_표면_빈_목록을_돌려준다()
    {
        // 준비: 정의서 3장의 값으로 표를 만든다.
        RouletteRewardTableSO table = CreateTable(3, ValidRewards());

        // 실행: 검사한다.
        IReadOnlyList<string> errors = RouletteRewardTableSO.Validate(table);

        // 확인: 틀린 점이 없어야 한다.
        Assert.That(errors, Is.Empty);
    }

    [Test]
    public void 가중치가_모두_1이고_하루_횟수가_1이면_가중치_합이_100이_아니어도_빈_목록을_돌려준다()
    {
        // 준비: 가중치가 모두 1(합 6)이고 하루 횟수가 1인 표를 만든다.
        RouletteRewardTableSO table = CreateTable(1,
            (CurrencyType.Gem, 1, 1), (CurrencyType.Gem, 2, 1), (CurrencyType.Gem, 3, 1),
            (CurrencyType.Gem, 5, 1), (CurrencyType.Gem, 10, 1), (CurrencyType.Gem, 30, 1));

        // 실행: 검사한다.
        IReadOnlyList<string> errors = RouletteRewardTableSO.Validate(table);

        // 확인: 틀린 점이 없어야 한다.
        Assert.That(errors, Is.Empty);
    }

    [TestCase(-1)]
    [TestCase(6)]
    public void 칸_마이너스_1_또는_6이면_ArgumentOutOfRangeException을_던진다(int slice)
    {
        // 준비: 규칙에 맞는 표를 만든다.
        RouletteRewardTableSO table = CreateTable(3, ValidRewards());

        // 실행과 확인: 0~5 밖의 칸을 읽으면 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => table.GetReward(slice));
    }

    [TestCase(5)]
    [TestCase(7)]
    public void 줄이_5개_또는_7개면_줄_수가_6이어야_한다는_오류를_돌려준다(int rowCount)
    {
        // 준비: 정의서 값을 앞에서부터 되풀이해 rowCount줄 표를 만든다.
        (CurrencyType Type, double Amount, int Weight)[] valid = ValidRewards();
        (CurrencyType Type, double Amount, int Weight)[] rows = new (CurrencyType, double, int)[rowCount];
        for (int i = 0; i < rowCount; i++)
        {
            rows[i] = valid[i % valid.Length];
        }

        RouletteRewardTableSO table = CreateTable(3, rows);

        // 실행: 검사한다.
        IReadOnlyList<string> errors = RouletteRewardTableSO.Validate(table);

        // 확인: 줄 수 오류가 들어 있어야 한다.
        Assert.That(errors, Has.Some.Contains("줄 수"));
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void 수량이_0_또는_마이너스_1인_줄이_있으면_그_칸_번호가_든_오류를_돌려준다(double amount)
    {
        // 준비: 칸 2의 수량만 바꾼 표를 만든다.
        (CurrencyType Type, double Amount, int Weight)[] rows = ValidRewards();
        rows[2].Amount = amount;
        RouletteRewardTableSO table = CreateTable(3, rows);

        // 실행: 검사한다.
        IReadOnlyList<string> errors = RouletteRewardTableSO.Validate(table);

        // 확인: 칸 2가 적힌 오류가 들어 있어야 한다.
        Assert.That(errors, Has.Some.Contains("칸 2"));
    }

    [Test]
    public void 가중치가_0인_줄이_있으면_그_칸_번호가_든_오류를_돌려준다()
    {
        // 준비: 칸 4의 가중치만 0으로 바꾼 표를 만든다.
        (CurrencyType Type, double Amount, int Weight)[] rows = ValidRewards();
        rows[4].Weight = 0;
        RouletteRewardTableSO table = CreateTable(3, rows);

        // 실행: 검사한다.
        IReadOnlyList<string> errors = RouletteRewardTableSO.Validate(table);

        // 확인: 칸 4가 적힌 오류가 들어 있어야 한다.
        Assert.That(errors, Has.Some.Contains("칸 4"));
    }

    [Test]
    public void 종류가_Count인_줄이_있으면_그_칸_번호가_든_오류를_돌려준다()
    {
        // 준비: 칸 1의 종류만 Count로 바꾼 표를 만든다.
        (CurrencyType Type, double Amount, int Weight)[] rows = ValidRewards();
        rows[1].Type = CurrencyType.Count;
        RouletteRewardTableSO table = CreateTable(3, rows);

        // 실행: 검사한다.
        IReadOnlyList<string> errors = RouletteRewardTableSO.Validate(table);

        // 확인: 칸 1이 적힌 오류가 들어 있어야 한다.
        Assert.That(errors, Has.Some.Contains("칸 1"));
    }

    [Test]
    public void 하루_횟수가_0이면_하루_횟수_오류를_돌려준다()
    {
        // 준비: 여섯 줄은 맞고 하루 횟수만 0인 표를 만든다.
        RouletteRewardTableSO table = CreateTable(0, ValidRewards());

        // 실행: 검사한다.
        IReadOnlyList<string> errors = RouletteRewardTableSO.Validate(table);

        // 확인: 하루 횟수 오류가 들어 있어야 한다.
        Assert.That(errors, Has.Some.Contains("하루 횟수"));
    }

    [Test]
    public void 표가_null이면_연결되지_않았다는_오류_하나를_돌려준다()
    {
        // 실행: 표 없이 검사한다.
        IReadOnlyList<string> errors = RouletteRewardTableSO.Validate(null);

        // 확인: 연결 오류 하나만 있어야 한다.
        Assert.That(errors, Has.Count.EqualTo(1));
        Assert.That(errors[0], Does.Contain("연결"));
    }

    [Test]
    public void 가중치가_35_25_20_12_6_2인_표면_100이다()
    {
        // 준비: 정의서 3장의 여섯 줄로 표를 만든다.
        RouletteRewardTableSO table = CreateTable(3, ValidRewards());

        // 실행: 가중치 합을 읽는다.
        int totalWeight = table.TotalWeight;

        // 확인: 35 + 25 + 20 + 12 + 6 + 2 = 100이어야 한다.
        Assert.That(totalWeight, Is.EqualTo(100));
    }

    [TestCase(0, 0)]
    [TestCase(34, 0)]
    [TestCase(35, 1)]
    [TestCase(59, 1)]
    [TestCase(60, 2)]
    [TestCase(79, 2)]
    [TestCase(80, 3)]
    [TestCase(91, 3)]
    [TestCase(92, 4)]
    [TestCase(97, 4)]
    [TestCase(98, 5)]
    [TestCase(99, 5)]
    public void 가중치_35_25_20_12_6_2인_표에서_굴린_값_0_34_35_59_60_79_80_91_92_97_98_99면_칸_0_0_1_1_2_2_3_3_4_4_5_5다(int roll, int expectedSlice)
    {
        // 준비: 정의서 3장의 여섯 줄로 표를 만든다.
        RouletteRewardTableSO table = CreateTable(3, ValidRewards());

        // 실행: 굴린 값으로 칸을 고른다.
        int slice = table.PickSlice(roll);

        // 확인: 누적 가중치 구간의 칸이어야 한다.
        Assert.That(slice, Is.EqualTo(expectedSlice));
    }

    [TestCase(-1)]
    [TestCase(100)]
    public void 굴린_값_마이너스_1_또는_100이면_ArgumentOutOfRangeException을_던진다(int roll)
    {
        // 준비: 가중치 합이 100인 표를 만든다.
        RouletteRewardTableSO table = CreateTable(3, ValidRewards());

        // 실행과 확인: 0~99 밖의 굴린 값이면 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => table.PickSlice(roll));
    }
}
