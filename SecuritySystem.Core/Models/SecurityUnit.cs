using System;
using System.Text.Json.Serialization;

namespace SecuritySystem.Core;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(Guard), typeDiscriminator: "guard")]
[JsonDerivedType(typeof(Camera), typeDiscriminator: "camera")]
[JsonDerivedType(typeof(Dog), typeDiscriminator: "dog")]
public abstract class SecurityUnit : IEntity, IAlertable
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    // Зручні властивості для прив'язки в UI (WPF DataGrid)
    [JsonIgnore]
    public string UnitType => GetType().Name switch
    {
        nameof(Guard) => "Охоронець",
        nameof(Camera) => "Камера",
        nameof(Dog) => "Собака",
        _ => GetType().Name
    };

    [JsonIgnore]
    public string StatusDescription => CheckStatus();

    protected SecurityUnit() { }

    protected SecurityUnit(int id, string name)
    {
        if (id <= 0)
            throw new ArgumentException("ID повинен бути більше 0.", nameof(id));
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Ім'я не може бути порожнім.", nameof(name));

        Id = id;
        Name = name.Trim();
    }

    public abstract string CheckStatus();
    public abstract bool CanRespondInContext(ThreatContext context);
    public abstract AlertResult ProcessThreat(ThreatContext context);
}
