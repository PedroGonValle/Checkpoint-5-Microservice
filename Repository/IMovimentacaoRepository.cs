using Domain;

namespace Repository
{
    public interface IMovimentacaoRepository
    {
        Task<IEnumerable<MovimentacaoEstoque>> GetAllMovimentacoesAsync();
        Task<int> AddMovimentacaoAsync(MovimentacaoEstoque movimentacaoEstoque);
        Task UpdateMovimentacaoAsync(MovimentacaoEstoque movimentacaoEstoque);
        Task DeleteMovimentacaoAsync(int id);
    }
}