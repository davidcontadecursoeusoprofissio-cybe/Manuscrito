





























using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Hosting;
using appManuescrito.Models;
using appManuescrito.Data;
using System.IO;
using System.Linq;

namespace appManuescrito.Pages
{
    public class DetalhesModel : PageModel
    {
        private readonly ServicoSer _servico;
        private readonly IWebHostEnvironment _environment;

        public DetalhesModel(
            ServicoSer servico,
            IWebHostEnvironment environment)
        {
            _servico = servico;
            _environment = environment;
        }

        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        [BindProperty]
        public Ser? Ser { get; set; }

        [BindProperty]
        public IFormFile? NovaImagem { get; set; }


        // CARREGAR SER

        public IActionResult OnGet()
        {
            Ser = _servico.BuscarPorId(Id);

            if (Ser == null)
            {
                return NotFound();
            }

            return Page();
        }


        // EDITAR INFORMAÇÕES

        public async Task<IActionResult> OnPostEditarInformacoesAsync()
        {
            if (Ser == null)
            {
                return NotFound();
            }

            var existente = _servico.BuscarPorId(Id);

            if (existente == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(Ser.Nome))
            {
                ModelState.AddModelError(
                    "Ser.Nome",
                    "O nome do ser é obrigatório."
                );

                Ser.Imagem = existente.Imagem;

                return Page();
            }

            // Preserva a imagem caso nenhuma nova seja enviada.
            Ser.Imagem = existente.Imagem;

            // Atualiza a imagem se houver um novo arquivo.
            if (NovaImagem != null && NovaImagem.Length > 0)
            {
                string extensao = Path.GetExtension(
                    NovaImagem.FileName
                ).ToLowerInvariant();

                if (!ExtensaoValida(extensao))
                {
                    ModelState.AddModelError(
                        "NovaImagem",
                        "Formato de imagem inválido."
                    );

                    return Page();
                }

                string imagemAntiga = existente.Imagem ?? "";

                Ser.Imagem = await SalvarImagemAsync(
                    NovaImagem,
                    extensao
                );

                ExcluirArquivoImagem(imagemAntiga);
            }

            // Atualiza as informações e habilidades.
            _servico.Editar(Ser);

            return RedirectToPage("/Detalhes", new { id = Id });
        }


        // SALVAR IMAGEM

        private async Task<string> SalvarImagemAsync(
            IFormFile arquivo,
            string extensao)
        {
            string pasta = Path.Combine(
                _environment.WebRootPath,
                "imagens"
            );

            Directory.CreateDirectory(pasta);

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
                await arquivo.CopyToAsync(stream);
            }

            return "/imagens/" + nomeArquivo;
        }


        // EXCLUIR IMAGEM ANTIGA

        private void ExcluirArquivoImagem(string caminhoImagem)
        {
            if (string.IsNullOrWhiteSpace(caminhoImagem))
            {
                return;
            }

            string nomeArquivo = Path.GetFileName(caminhoImagem);

            string caminho = Path.Combine(
                _environment.WebRootPath,
                "imagens",
                nomeArquivo
            );

            if (System.IO.File.Exists(caminho))
            {
                System.IO.File.Delete(caminho);
            }
        }


        // VALIDAR IMAGEM

        private bool ExtensaoValida(string extensao)
        {
            string[] permitidas =
            {
                ".jpg",
                ".jpeg",
                ".png",
                ".gif",
                ".webp"
            };

            return permitidas.Contains(extensao);
        }
    }
}



































































































































































































