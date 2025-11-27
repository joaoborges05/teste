using System;

namespace ConsumodeAguas.Models;

public class ConsumoAgua
{
    public int Id { get; set; }
    public string? cpf { get; set; }
    public int mes { get; set; }
    public int ano { get; set; }
    public double m3consumidos { get; set; }
    public string? Bandeira { get; set; }
    public bool possuiESgoto { get; set; }

    public double ConsumoFaturado{ get; set; }
    public double tarifa { get; set; }
    public double ValorAgua { get; set; }
    public double adicionalBandeira { get; set; }
    public double taxaEsgoto { get; set; }
    public double total{ get; set; }
}
