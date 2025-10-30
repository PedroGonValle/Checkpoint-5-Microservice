using Dapper;
using Domain;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
    public class MovimentacaoRepository : IMovimentacaoRepository
    {
        private readonly MySqlConnection _connection;
        public MovimentacaoRepository(string connectionString)
        {
            _connection = new MySqlConnection(connectionString);
        }

        public async Task<IEnumerable<MovimentacaoEstoque>> GetAllMovimentacoesAsync()
        {
            await _connection.OpenAsync();
            string sql = "SELECT codigo, tipo, quantidade, datamovimentacao, lote, datavalidade FROM movimentacaoestoque;";
            var movimentacoes = await _connection.QueryAsync<MovimentacaoEstoque>(sql);
            await _connection.CloseAsync();
            return movimentacoes;
        }

        public async Task<int> AddMovimentacaoAsync(MovimentacaoEstoque movimentacaoEstoque)
        {
            if (movimentacaoEstoque == null)
                throw new ArgumentNullException(nameof(movimentacaoEstoque), "Movimentação inválida.");
            await _connection.OpenAsync();
            string sql = @"
                INSERT INTO movimentacaoestoque (tipo, quantidade, datamovimentacao, lote, datavalidade)
                VALUES (@Tipo, @Quantidade, @DataMovimentacao, @Lote, @DataValidade);
                SELECT LAST_INSERT_ID();
            ";
            var id = await _connection.ExecuteScalarAsync<int>(sql, movimentacaoEstoque);
            await _connection.CloseAsync();
            return id;
        }

        public async Task UpdateMovimentacaoAsync(MovimentacaoEstoque movimentacaoEstoque)
        {
            if (movimentacaoEstoque == null || movimentacaoEstoque.Codigo <= 0)
                throw new ArgumentException("Movimentação inválida.", nameof(movimentacaoEstoque));
            await _connection.OpenAsync();
            string sql = @"
                UPDATE movimentacaoestoque
                SET tipo = @Tipo, quantidade = @Quantidade, datamovimentacao = @DataMovimentacao, lote = @Lote, datavalidade = @DataValidade
                WHERE codigo = @Codigo;
            ";
            await _connection.ExecuteAsync(sql, movimentacaoEstoque);
            await _connection.CloseAsync();
        }

        public async Task DeleteMovimentacaoAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("ID inválido.", nameof(id));
            await _connection.OpenAsync();
            string sql = "DELETE FROM movimentacaoestoque WHERE codigo = @Codigo;";
            await _connection.ExecuteAsync(sql, new { Id = id });
            await _connection.CloseAsync();
        }
    }
}
