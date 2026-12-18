

namespace appManuescrito.Models
{
    public class Ser
    {
        public int Id { get; set;}


        public List<string> NomeDoCriador { get; set;} = new List<string>();
        public DateOnly DataDeCriacao { get; set;}
        public DateOnly DataDeUltimaAtualizacaoDaCriacao { get; set;}

    
        
        public string TipoDeSer { get; set;} = string.Empty;
        public string Nome { get; set;} = string.Empty;
        public int Idade { get; set;}
        public double Altura { get; set;}
        public double Peso { get; set;}
        public double Inteligencia { get; set; }
        public double Velocidade { get; set;}
        public double Forca { get; set;}
        public string DescricaoDoPersonagem { get; set;} = string.Empty;

        public string Habilidade{get; set;} = string.Empty;
        public string DescricaoDaHabilidade { get; set;} = string.Empty;

        public int AnoDeNascimento { get; set;}
        public string DescricaoDoAnoDeNascimento { get; set;}


        public int AnoDeMorte { get; set;}
        public string DescricaoDoAnoDeMorte { get; set;} = string.Empty;


        public string Local{get; set;} = string.Empty;
        public string DescricaoDoLocal { get; set; } = string.Empty;

        public string? Imagem { get; set;} 

        public List<Habilidade> Habilidades { get; set; } = new List<Habilidade>();


    }
}
