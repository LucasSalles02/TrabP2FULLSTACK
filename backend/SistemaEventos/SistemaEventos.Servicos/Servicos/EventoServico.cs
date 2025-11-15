using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SistemaEventos.Dominio.Entidades;
using SistemaEventos.Servico.Interfaces;
using SistemaEventos.Repositorio.Repositorios;

namespace SistemaEventos.Servico.Servicos
{
    public class EventoServico : IEventoServico
    {
        private readonly IEventoRepositorio _repositorio;

        public EventoServico(IEventoRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        public List<Evento> ObterTodos()
        {
            return _repositorio.ObterTodos();
        }

        public Evento? ObterPorId(int id)
        {
            return _repositorio.ObterPorId(id);
        }

        public Evento Adicionar(Evento evento)
        {
            _repositorio.Adicionar(evento);
            _repositorio.Salvar();
            return evento;
        }

        public void Atualizar(Evento evento)
        {
            _repositorio.Atualizar(evento);
            _repositorio.Salvar();
        }

        public void Remover(int id)
        {
            _repositorio.Remover(id);
            _repositorio.Salvar();
        }
    }
}