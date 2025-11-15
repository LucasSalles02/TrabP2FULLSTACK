using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SistemaEventos.Dominio.Entidades;
using SistemaEventos.Repositorio.Contexto;

namespace SistemaEventos.Repositorio.Repositorios
{
    public class EventoRepositorio : IEventoRepositorio
    {
        private readonly AplicacaoDbContext _context;

        public EventoRepositorio(AplicacaoDbContext context)
        {
            _context = context;
        }

        public void Adicionar(Evento evento)
        {
            _context.Eventos.Add(evento);
        }

        public List<Evento> ObterTodos()
        {
            return _context.Eventos.ToList();
        }

        public Evento? ObterPorId(int id)
        {
            return _context.Eventos.FirstOrDefault(e => e.Id == id);
        }

        public void Atualizar(Evento evento)
        {
            _context.Eventos.Update(evento);
        }

        public void Remover(int id)
        {
            var evento = ObterPorId(id);
            if (evento != null)
                _context.Eventos.Remove(evento);
        }

        public void Salvar()
        {
            _context.SaveChanges();
        }
    }
}
