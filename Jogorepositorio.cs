using Dominio.Entidades;
using Repositorio.Interfaces;

namespace Repositorio
{
    public class JogoRepositorio : IJogoRepositorio
    {
        private readonly List<Jogo> _jogos = new();

        public void RegistrarJogo(Jogo jogo)
        {
            _jogos.Add(jogo);
        }

        public IEnumerable<Jogo> ListarTodosJogos()
        {
            return _jogos;
        }
    }
}
