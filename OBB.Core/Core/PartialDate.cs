namespace OBB.Core;

/// <summary>
/// Дата, известная не полностью: только год, год и месяц или точный день.
/// </summary>
public sealed record PartialDate(int Year, int? Month = null, int? Day = null);
