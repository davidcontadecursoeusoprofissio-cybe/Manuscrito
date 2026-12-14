

namespace appManuescrito.Models
{
    public class Habilidade
    {
        public int Id { get; set;}
        public DateOnly DataInicial { get; set;}
        public DateOnly DataDeAtualizacao { get; set;}
        public string Nome{ get; set;} = string.Empty;
        public TipoHabilidade Tipo { get; set;}
        public string NomeDaHabilidade { get; set;} = string.Empty;
        public string Descricao{ get; set;} = string.Empty;
        public double Dano { get; set;}
        public double Valor{ get; set;}


        public string Fraqueza{ get; set; } = string.Empty;
        public string DescricaoDaFraqueza { get; set;} = string.Empty;

        public string OndeAHabilidadeTemEfeito{ get; set;} = string.Empty;
        public string DescricaoDoEfeitoDaHabilidade { get; set;} = string.Empty;

        public int SerId { get; set;}
        public Ser Ser { get; set; } = null!;
        
    }
    public enum TipoHabilidade
    {
        Selos,
        Magia,
        PoderEsperitual,
        PoderNormal,
        AtributoFisico

    }
}