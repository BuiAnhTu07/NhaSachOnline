using System.ComponentModel.DataAnnotations;

namespace NhaSachOnline.Models;

public partial class User
{
    public bool IsPasswordHashed { get; set; }

    [ConcurrencyCheck]
    public Guid SessionVersion { get; set; } = Guid.NewGuid();
}
