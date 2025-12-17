using Application.Interfaces;
using Dominio.Entidades;
using Repositorio.Interfaces;

namespace Application.Services
{
    public class JogoService : IJogoService
    {
        private readonly IJogoRepositorio _repositorio;

        public JogoService(IJogoRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        public void RegistrarJogo(Jogo jogo)
        {
            jogo.DataJogo = DateTime.Now;
            _repositorio.RegistrarJogo(jogo);
        }

        public IEnumerable<Jogo> ListarTodosJogos()
        {
            return _repositorio.ListarTodosJogos();
        }
    }
}
