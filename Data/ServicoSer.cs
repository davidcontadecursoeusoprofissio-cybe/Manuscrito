using appManuscrito.Models;
using Microsoft.EntityFrameworkCore;
namespace appManuescrito.Data
{
    public class ServicoSer
    {
        private readonly AppDbContext _context;

        public ServicoSer(AppDbContext context)
        {
            _context = context;
        }
        public List<Ser> PuxarSeres()
        {
            return _context.Seres.Include(s => s.Habilidades).ToList();
        }

        public void AdicionarSer(Ser ser)
        {
            _context.Seres.Add(ser);
            _context.SaveChanges();
        }
        public Ser? BuscarPorId(int id)
        {
            return _context.Seres.Include(s => s.Habilidades).FirstOrDefault(s => s.Id == id);
        }
        
    }
}