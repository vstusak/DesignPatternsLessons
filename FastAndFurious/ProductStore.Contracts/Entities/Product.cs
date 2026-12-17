using System.ComponentModel.DataAnnotations;

namespace ProductFuriousStore.Contracts.Entities;

public record Product()
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Price { get; set; }
    //[property: System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "nvarchar(3)")]
    [MaxLength(3)]
    public string Currency { get; set; }
    public int CategoryCode { get; set; }
}