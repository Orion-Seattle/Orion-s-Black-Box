namespace OBB.Core;

/// <summary>Человек или коллектив. Известно хотя бы одно из имён.</summary>
public class Person
{
    public int Id { get; set; }
    public string? NameRu { get; set; }
    public string? NameOriginal { get; set; }

    public ICollection<Credit> Credits { get; } = [];
}
