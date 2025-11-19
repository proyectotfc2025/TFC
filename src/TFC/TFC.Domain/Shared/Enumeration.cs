using System.Reflection;


namespace TFC.Domain.Shared;


public abstract class Enumeration<TEnum> : IEquatable<Enumeration<TEnum>>
where TEnum : Enumeration<TEnum>
{
    private static readonly Dictionary<int, TEnum> Enumerations = CreateEnumerations();
    public int Id {get; protected init;}
    public string Name {get; protected init;} = string.Empty;

    public Enumeration(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public static TEnum? FromValue(int id)
    {
        return Enumerations.TryGetValue(id, out TEnum? enumerations) 
        ? enumerations 
        : default;
    }

    public static TEnum? FromName(string name)
    {
        return Enumerations.Values.SingleOrDefault(x => x.Name == name);
    }

    public static List<TEnum> GetValues()
    {
        return Enumerations.Values.ToList();    
    }

    public bool Equals(Enumeration<TEnum>? other)
    {
        if(other is null)
        {
            return false;
        }

        return GetType() == other.GetType() && Id == other.Id;
    }

    public override bool Equals(object? obj)
    {
        return obj is Enumeration<TEnum> other && Equals(other);
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }

    public override string ToString()
    {
        return Name;
    }

    public static Dictionary<int, TEnum> CreateEnumerations()
    {
        var enumerationType = typeof(TEnum);
        var filedsForType = enumerationType.GetFields(
            BindingFlags.Public |
            BindingFlags.Static |
            BindingFlags.FlattenHierarchy
        ).Where(FieldInfo => enumerationType.IsAssignableFrom(FieldInfo.FieldType))
        .Select(FieldInfo => (TEnum) FieldInfo.GetValue(default)!);

        return filedsForType.ToDictionary(x => x.Id);
    }
}