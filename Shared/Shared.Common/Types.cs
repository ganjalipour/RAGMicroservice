namespace VatanAI.Shared.Common;

public class ID
{
    public int Value { get; set; }

    public static implicit operator int(ID id) => id.Value;
    public static implicit operator ID(int id) => new ID(id);
    public override string ToString() => $"{Value}";

    public ID()
    {
    }

    public ID(int value)
    {
        Value = value;
    }
}


public abstract class AppEntity
{
    public int Id { get; set; }
}

public abstract class TreeEntity<TEntity> : AppEntity
{
    public ICollection<TEntity> Children { get; set; }

    public TEntity Parent { get; set; }

    public int? ParentId { get; set; }
}
