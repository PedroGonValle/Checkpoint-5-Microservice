using Dapper;
using Domain;
using MySqlConnector;

namespace Repository
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly MySqlConnection _connection;
        public ProdutoRepository(string connectionString)
        {
            _connection = new MySqlConnection(connectionString);
        }

        public async Task<IEnumerable<Produto>> GetAllProdutosAsync()
        {
            await _connection.OpenAsync();
            string sql = "SELECT codigo, nome, categoria, preco, qtdmin, datacriacao FROM produto;";
            var produtos = await _connection.QueryAsync<Produto>(sql);
            await _connection.CloseAsync();
            return produtos;
        }

        public async Task<int> AddProdutoAsync(Produto produto)
        {
            if (produto == null)
                throw new ArgumentNullException(nameof(produto), "Produto inválido.");
            await _connection.OpenAsync();
            string sql = @"
                INSERT INTO produto (nome, categoria, preco, qtdmin, datacriacao)
                VALUES (@Nome, @Categoria, @Preco, @QtdMin, @DataCriacao);
                SELECT LAST_INSERT_ID();
            ";
            var id = await _connection.ExecuteScalarAsync<int>(sql, produto);
            await _connection.CloseAsync();
            return id;
        }

        public async Task UpdateProdutoAsync(Produto produto)
        {
            if (produto == null || produto.Codigo <= 0)
                throw new ArgumentException("Produto inválido.", nameof(produto));
            await _connection.OpenAsync();
            string sql = @"
                UPDATE produto
                SET nome = @Nome, categoria = @Categoria, preco = @Preco, qtdmin = @QtdMin, datacriacao = @DataCriacao
                WHERE codigo = @Codigo;
            ";
            await _connection.ExecuteAsync(sql, produto);
            await _connection.CloseAsync();
        }

        public async Task DeleteProdutoAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("ID inválido.", nameof(id));
            await _connection.OpenAsync();
            string sql = "DELETE FROM produto WHERE codigo = @Codigo;";
            await _connection.ExecuteAsync(sql, new { Id = id });
            await _connection.CloseAsync();
        }
    }
}

