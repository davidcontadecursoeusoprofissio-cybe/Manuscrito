using appManuescrito.Models;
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
        public void Editar(Ser ser)
        {
            var existente = _context.Seres.Include(s => s.Habilidades).FirstOrDefault(s => s.Id == ser:Id);
            if (existente != null)
            {
                _context.Entry(existente).CurrentValues.SetValues(ser);
                _context.SaveChanges();
            }
        }
        public void AdicinarHabilidade(int serId, Habilidade habilidade)
        {
            var ser = _context.Seres.Find(serId);
            if (ser != null)
            {
                habilidade.SerId = serId;
                _context.Habilidades.Add(habilidade);
                _context.SaveChanges();
            }
        }
        public List<Habilidade> PuxarHabilidades(int serId)
        {
            return _context.Habilidades.Where(h => h.SerId == serId).ToList();
        }
        public Habilidade? BuscarHabilidadePorId(int id)
        {
            return _context.Habilidades.FirstOrDefault(h => h.Id == id);
        }
        public void EditarHabilidade(Habilidade habilidade)
        {
            var existente = _context.Habilidades.FirstOrDefault(h => h.Id == habilidade.Id);
            if (existente != null)
            {
                _context.Entry(existente).CurrentValues.SetValues(habilidade);
                _context.SaveChanges();
            }
        }
        public void DeletarHabilidade(int id)
        {
            var habilidade = _context.Habilidades.Find(id);
            if(habilidade != null)
            {
                _context.Habilidades.Remove(habilidade);
                _context.SaveChanges();
            }
        }
        public void DeletarSer(int id)
        {
            var ser = _context.Seres.Include(s => s.Habilidades).FirstOrDefault(s => s.Id == id);
            if (ser != null)
            {
                _context.Seres.Remove(ser);
                _context.SaveChanges();
            }
        }
    }
}