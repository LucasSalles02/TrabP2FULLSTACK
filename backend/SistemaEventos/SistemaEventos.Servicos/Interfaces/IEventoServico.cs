using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SistemaEventos.Dominio.Entidades;


namespace SistemaEventos.Servico.Interfaces
{
    public interface IEventoServico
    {
        List<Evento> ObterTodos();
        Evento? ObterPorId(int id);
        Evento Adicionar(Evento evento);
        void Atualizar(Evento evento);
        void Remover(int id);
    }
}
