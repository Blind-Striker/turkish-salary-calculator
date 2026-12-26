namespace Turkish.HRSolutions.SalaryCalculatorApi.Contracts;

/// <summary>
/// R&amp;D settings for Law 5746 employee types.
/// </summary>
/// <param name="EducationTypeId">Education type ID (1=Other, 2=Doctorate, 3=Masters or bachelor in fundamental sciences, 4=Masters in fundamental sciences).</param>
public sealed record RnDSettingsDto(int EducationTypeId = 1);
