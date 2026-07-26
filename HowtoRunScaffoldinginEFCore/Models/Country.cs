using System;
using System.Collections.Generic;

namespace HowtoRunScaffoldinginEFCore.Models;

public partial class Country
{
    public int CountryId { get; set; }

    public string CountryName { get; set; } = null!;

    public virtual ICollection<Person> People { get; set; } = new List<Person>();
}
