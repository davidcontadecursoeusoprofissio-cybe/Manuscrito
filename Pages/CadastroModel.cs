

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Hosting;
using appManuescrito.Models;
using appManuescrito.Data;
using System.IO;
using System.Linq;

namespace appManuescrito.Pages
{
    public class CadastroModel : PageModel
    {
        private readonly ServicoSer _servico;
        private readonly IWebHostEnvironment _environment;

        public CadastroModel(
            ServicoSer servico,
            IWebHostEnvironment environment)
        {
            _servico = servico;
            _environment = environment;
        }

        [BindProperty]
        public Ser Ser { get; set; } = new();

        [BindProperty]
        public IFormFile? ImagemArquivo { get; set; }

        public void OnGet()
        {
            // Inicializa os campos de criadores.
            Ser.NomeDoCriador.Add(string.Empty);

            // Inicializa uma habilidade.
            Ser.Habilidades.Add(new Habilidade());

            // Define as datas iniciais.
            Ser.DataDeCriacao = DateOnly.FromDateTime(DateTime.Today);

            Ser.Habilidades[0].DataInicial =
                DateOnly.FromDateTime(DateTime.Today);
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Verifica o nome do ser.
            if (string.IsNullOrWhiteSpace(Ser.Nome))
            {
                ModelState.AddModelError(
                    "Ser.Nome",
                    "O nome do ser é obrigatório."
                );

                return Page();
            }

            // Remove criadores que não foram preenchidos.
            Ser.NomeDoCriador = Ser.NomeDoCriador
                .Where(nome => !string.IsNullOrWhiteSpace(nome))
                .ToList();

            // Remove habilidades completamente vazias.
            Ser.Habilidades = Ser.Habilidades
                .Where(h =>
                    !string.IsNullOrWhiteSpace(h.Nome) ||
                    !string.IsNullOrWhiteSpace(h.NomeDaHabilidade) ||
                    !string.IsNullOrWhiteSpace(h.Descricao) ||
                    !string.IsNullOrWhiteSpace(h.Fraqueza) ||
                    !string.IsNullOrWhiteSpace(h.OndeAHabilidadeTemEfeito))
                .ToList();

            // Datas de atualização são controladas pelo sistema.
            Ser.DataDeUltimaAtualizacaoDaCriacao =
                DateOnly.FromDateTime(DateTime.Today);

            foreach (var habilidade in Ser.Habilidades)
            {
                habilidade.DataDeAtualizacao =
                    DateOnly.FromDateTime(DateTime.Today);
            }

            // Pasta onde as imagens serão armazenadas.
            string pasta = Path.Combine(
                _environment.WebRootPath,
                "imagens"
            );

            Directory.CreateDirectory(pasta);

            // Salvar imagem.
            if (ImagemArquivo != null && ImagemArquivo.Length > 0)
            {
                string extensao = Path.GetExtension(
                    ImagemArquivo.FileName
                ).ToLowerInvariant();

                if (!ExtensaoValida(extensao))
                {
                    ModelState.AddModelError(
                        "ImagemArquivo",
                        "Formato de imagem inválido."
                    );

                    return Page();
                }

                string nomeArquivo =
                    Guid.NewGuid().ToString() + extensao;

                string caminho = Path.Combine(
                    pasta,
                    nomeArquivo
                );

                using (var stream = new FileStream(
                    caminho,
                    FileMode.Create))
                {
                    await ImagemArquivo.CopyToAsync(stream);
                }

                Ser.Imagem = "/imagens/" + nomeArquivo;
            }

            // Cadastrar o ser e suas habilidades.
            // O relacionamento é salvo pelo Entity Framework.
            _servico.AdicionarSer(Ser);

            return RedirectToPage("/Index");
        }

        private bool ExtensaoValida(string extensao)
        {
            string[] extensoesPermitidas =
            {
                ".jpg",
                ".jpeg",
                ".png",
                ".gif",
                ".webp"
            };

            return extensoesPermitidas.Contains(extensao);
        }
    }
}


























