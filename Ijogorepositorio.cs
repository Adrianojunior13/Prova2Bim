using Dominio.Entidades;

namespace Repositorio.Interfaces
{
	public interface IJogoRepositorio
	{
		void RegistrarJogo(Jogo jogo);
		IEnumerable<Jogo> ListarTodosJogos();
	}
}
