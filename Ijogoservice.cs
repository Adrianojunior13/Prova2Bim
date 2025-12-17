using Dominio.Entidades;

namespace Application.Interfaces
{
    public interface IJogoService
    {
        void RegistrarJogo(Jogo jogo);
        IEnumerable<Jogo> ListarTodosJogos();
    }
}
