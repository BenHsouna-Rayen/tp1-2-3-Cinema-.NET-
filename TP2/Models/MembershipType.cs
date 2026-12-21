using System.ComponentModel.DataAnnotations;

namespace TP2.Models;

public class MembershipType
{
     public int Id { get; set; }
    [Microsoft.Build.Framework.Required, StringLength(50)]
    public string Name { get; set; } = "";
    public int DiscountRate { get; set; }
}