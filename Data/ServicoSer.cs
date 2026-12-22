
using appManuescrito.Models;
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

        // BUSCAR TODOS OS SERES
        public List<Ser> PuxarSeres()
        {
            return _context.Seres
                .Include(s => s.Habilidades)
                .ToList();
        }

        // ADICIONAR SER
        public void AdicionarSer(Ser ser)
        {
            _context.Seres.Add(ser);
            _context.SaveChanges();
        }

        // BUSCAR SER POR ID
        public Ser? BuscarPorId(int id)
        {
            return _context.Seres
                .Include(s => s.Habilidades)
                .FirstOrDefault(s => s.Id == id);
        }

        // EDITAR SER - MÉTODO ORIGINAL MANTIDO
        public void Editar(Ser ser)
        {
            var existente = _context.Seres
                .Include(s => s.Habilidades)
                .FirstOrDefault(s => s.Id == ser.Id);

            if (existente != null)
            {
                _context.Entry(existente).CurrentValues.SetValues(ser);
                _context.SaveChanges();
            }
        }

        // EDITAR SER E SUAS HABILIDADES
        public void EditarSerComHabilidades(Ser ser)
        {
            var existente = _context.Seres
                .Include(s => s.Habilidades)
                .FirstOrDefault(s => s.Id == ser.Id);

            if (existente == null)
                return;

            var hoje = DateOnly.FromDateTime(DateTime.Now);

            bool serFoiAlterado = false;

            // ATUALIZAR DADOS DO SER
            var propriedadesSer = _context.Entry(existente).Properties;

            foreach (var propriedade in propriedadesSer)
            {
                string nome = propriedade.Metadata.Name;

                if (nome == nameof(Ser.Id) ||
                    nome == nameof(Ser.DataDeCriacao) ||
                    nome == nameof(Ser.DataDeUltimaAtualizacaoDaCriacao))
                {
                    continue;
                }

                var propriedadeRecebida = typeof(Ser).GetProperty(nome);

                if (propriedadeRecebida == null)
                    continue;

                var valorNovo = propriedadeRecebida.GetValue(ser);

                if (!Equals(propriedade.CurrentValue, valorNovo))
                {
                    propriedade.CurrentValue = valorNovo;
                    serFoiAlterado = true;
                }
            }

            if (serFoiAlterado)
            {
                existente.DataDeUltimaAtualizacaoDaCriacao = hoje;
            }

            // IDENTIFICAR HABILIDADES QUE FORAM REMOVIDAS
            var idsRecebidos = ser.Habilidades
                .Where(h => h.Id > 0)
                .Select(h => h.Id)
                .ToList();

            var habilidadesRemovidas = existente.Habilidades
                .Where(h => !idsRecebidos.Contains(h.Id))
                .ToList();

            foreach (var habilidade in habilidadesRemovidas)
            {
                _context.Habilidades.Remove(habilidade);
            }

            // ADICIONAR OU ATUALIZAR HABILIDADES
            foreach (var habilidadeRecebida in ser.Habilidades)
            {
                // NOVA HABILIDADE
                if (habilidadeRecebida.Id == 0)
                {
                    habilidadeRecebida.SerId = existente.Id;
                    habilidadeRecebida.DataInicial = hoje;
                    habilidadeRecebida.DataDeAtualizacao = hoje;

                    _context.Habilidades.Add(habilidadeRecebida);
                    continue;
                }

                // HABILIDADE EXISTENTE
                var habilidadeExistente = existente.Habilidades
                    .FirstOrDefault(h => h.Id == habilidadeRecebida.Id);

                if (habilidadeExistente == null)
                    continue;

                bool habilidadeFoiAlterada = false;

                var propriedadesHabilidade =
                    _context.Entry(habilidadeExistente).Properties;

                foreach (var propriedade in propriedadesHabilidade)
                {
                    string nome = propriedade.Metadata.Name;

                    if (nome == nameof(Habilidade.Id) ||
                        nome == nameof(Habilidade.SerId) ||
                        nome == nameof(Habilidade.DataInicial) ||
                        nome == nameof(Habilidade.DataDeAtualizacao))
                    {
                        continue;
                    }

                    var propriedadeRecebida =
                        typeof(Habilidade).GetProperty(nome);

                    if (propriedadeRecebida == null)
                        continue;

                    var valorNovo =
                        propriedadeRecebida.GetValue(habilidadeRecebida);

                    if (!Equals(propriedade.CurrentValue, valorNovo))
                    {
                        propriedade.CurrentValue = valorNovo;
                        habilidadeFoiAlterada = true;
                    }
                }

                if (habilidadeFoiAlterada)
                {
                    habilidadeExistente.DataDeAtualizacao = hoje;
                }
            }

            _context.SaveChanges();
        }

        // ADICIONAR HABILIDADE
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

        // BUSCAR HABILIDADES DE UM SER
        public List<Habilidade> PuxarHabilidades(int serId)
        {
            return _context.Habilidades
                .Where(h => h.SerId == serId)
                .ToList();
        }

        // BUSCAR HABILIDADE POR ID
        public Habilidade? BuscarHabilidadePorId(int id)
        {
            return _context.Habilidades
                .FirstOrDefault(h => h.Id == id);
        }

        // EDITAR HABILIDADE
        public void EditarHabilidade(Habilidade habilidade)
        {
            var existente = _context.Habilidades
                .FirstOrDefault(h => h.Id == habilidade.Id);

            if (existente != null)
            {
                _context.Entry(existente)
                    .CurrentValues.SetValues(habilidade);

                _context.SaveChanges();
            }
        }

        // DELETAR HABILIDADE
        public void DeletarHabilidade(int id)
        {
            var habilidade = _context.Habilidades.Find(id);

            if (habilidade != null)
            {
                _context.Habilidades.Remove(habilidade);
                _context.SaveChanges();
            }
        }

        // DELETAR SER
        public void DeletarSer(int id)
        {
            var ser = _context.Seres
                .Include(s => s.Habilidades)
                .FirstOrDefault(s => s.Id == id);

            if (ser != null)
            {
                _context.Seres.Remove(ser);
                _context.SaveChanges();
            }
        }
    }
}
