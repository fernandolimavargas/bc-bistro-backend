public class ReimpressaoDTO
{
    public int Id { get; set; }

    public DateTime HoraVenda { get; set; }

    public string Produto { get; set; }

    public int Quantidade { get; set; }

    public decimal ValorCalculado { get; set; }

    public decimal Total { get; set; }

    public string? Observacao {get;set;}

    public int IdCategoria {get;set;}
}