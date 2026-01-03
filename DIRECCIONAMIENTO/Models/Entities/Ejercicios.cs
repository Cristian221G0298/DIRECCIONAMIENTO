using System;
using System.Collections.Generic;

namespace DIRECCIONAMIENTO.Models.Entities;

public partial class Ejercicios
{
    public int Id { get; set; }

    public string Ip { get; set; } = null!;

    public int Cidr { get; set; }

    public int Subredes { get; set; }

    public string Resultado { get; set; } = null!;
}
