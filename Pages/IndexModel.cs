using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using appManuescrito.Models;
using appManuescrito.Data;

namespace appManuescrito.Pages
{
    
public class IndexModel : PageModel
{
    private readonly ServicoSer _servico;

    public IndexModel(ServicoSer servico)
        {
            _servico = servico;
        }
        public List<Ser> Seres { get; set; } = new();

        public void OnGet()
        {
            Seres = _servico.PuxarSeres();
        }
        public IActionResult OnPostDeletar(int id)
        {
            _servico.DeletarSer(id);
            return RedirectToPage();
        }
}
}

