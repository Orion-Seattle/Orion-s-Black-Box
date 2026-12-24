namespace OBB.Core;

/// <summary>
/// Выданный номер. Строка остаётся и после удаления вещи, поэтому номер не достанется другой.
/// </summary>
public class CollectionNumber
{
    public int Number { get; set; }

    public int? ItemId { get; set; }
    public Item? Item { get; set; }

    public DateOnly? IssuedOn { get; set; }
}
