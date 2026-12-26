namespace Turkish.HRSolutions.SalaryCalculator.Tests.Reference;

/// <summary>
/// The tables that the state publishes for a year.
/// </summary>
/// <param name="Year">The year.</param>
/// <param name="Tariff">The income tax on wages up to each limit, as the tariff states it: "for 190,000 TRY of 400,000 TRY 28,500 TRY".</param>
/// <param name="TopRate">The rate above the last limit.</param>
/// <param name="Disability">The monthly deduction for the first, second and third degree.</param>
/// <param name="Wages">The gross minimum wage and the SGK ceiling, with the first month in which they apply.</param>
internal sealed record OfficialYear(
    int Year,
    (decimal Limit, decimal Tax)[] Tariff,
    decimal TopRate,
    decimal[] Disability,
    (int Month, decimal Minimum, decimal Ceiling)[] Wages)
{
    /// <summary>
    /// Tariff: Income Tax Law, article 103, wages (yontemymm.com.tr, "Gelir Vergisi Tarifesi"). Disability: article 31 (Revenue
    /// Administration for 2021 to 2026, muhasebetr.com before). Wages: Law 5510, article 82 (dengeakademi.com). Read on 2026-12-26.
    /// The page of the tariffs has misprints in 2019 (36,250) and 2025 (293,300 and 1,378,800): they contradict its own rates
    /// and Income Tax Communiqué 329.
    /// </summary>
    public static IReadOnlyList<OfficialYear> All { get; } =
    [
        new(2016, [(12_600, 1_890), (30_000, 5_370), (110_000, 26_970)], 0.35m, [900, 460, 210], [(1, 1_647m, 10_705.50m)]),
        new(2017, [(13_000, 1_950), (30_000, 5_350), (110_000, 26_950)], 0.35m, [900, 470, 210], [(1, 1_777.50m, 13_331.40m)]),
        new(2018, [(14_800, 2_220), (34_000, 6_060), (120_000, 29_280)], 0.35m, [1_000, 530, 240], [(1, 2_029.50m, 15_221.40m)]),
        new(2019, [(18_000, 2_700), (40_000, 7_100), (148_000, 36_260)], 0.35m, [1_200, 650, 290], [(1, 2_558.40m, 19_188m)]),
        new(2020, [(22_000, 3_300), (49_000, 8_700), (180_000, 44_070), (600_000, 191_070)], 0.4m, [1_400, 790, 350], [(1, 2_943m, 22_072.50m)]),
        new(2021, [(24_000, 3_600), (53_000, 9_400), (190_000, 46_390), (650_000, 207_390)], 0.4m, [1_500, 860, 380], [(1, 3_577.50m, 26_831.40m)]),
        new(2022, [(32_000, 4_800), (70_000, 12_400), (250_000, 61_000), (880_000, 281_500)], 0.4m, [2_000, 1_170, 500], [(1, 5_004m, 37_530m), (7, 6_471m, 48_532.50m)]),
        new(2023, [(70_000, 10_500), (150_000, 26_500), (550_000, 134_500), (1_900_000, 607_000)], 0.4m, [4_400, 2_600, 1_100], [(1, 10_008m, 75_060m), (7, 13_414.50m, 100_608.90m)]),
        new(2024, [(110_000, 16_500), (230_000, 40_500), (870_000, 213_300), (3_000_000, 958_800)], 0.4m, [6_900, 4_000, 1_700], [(1, 20_002.50m, 150_018.90m)]),
        new(2025, [(158_000, 23_700), (330_000, 58_100), (1_200_000, 293_000), (4_300_000, 1_378_000)], 0.4m, [9_900, 5_700, 2_400], [(1, 26_005.50m, 195_041.40m)]),
        new(2026, [(190_000, 28_500), (400_000, 70_500), (1_500_000, 367_500), (5_300_000, 1_697_500)], 0.4m, [12_000, 7_000, 3_000], [(1, 33_030m, 297_270m)]),
    ];
}
