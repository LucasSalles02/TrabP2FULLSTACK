using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SistemaEventos.Dominio.Entidades;


namespace SistemaEventos.Repositorio.Repositorios
{
    public interface IEventoRepositorio
    {
        void Adicionar(Evento evento);
        List<Evento> ObterTodos();
        Evento? ObterPorId(int id);
        void Atualizar(Evento evento);
        void Remover(int id);
        void Salvar();
    }
}
