using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace Panificadora
{
    // Classe de acesso a dados para a tabela USUARIO
    public static class UsuarioDAO
    {
        // Busca um usuário por login e hash de senha; retorna null se as credenciais não conferirem
        public static Usuario Autenticar(string login, string senhaPura)
        {
            string hash = SessaoAtual.GerarHashSha256(senhaPura);

            using (var conexao = Conexao.Abrir())
            using (var cmd = new MySqlCommand(
                "SELECT id_usuario, nome, login, perfil, ativo " +
                "FROM USUARIO WHERE login = @login AND senha_hash = @hash LIMIT 1", conexao))
            {
                cmd.Parameters.AddWithValue("@login", (login ?? "").Trim());
                cmd.Parameters.AddWithValue("@hash", hash);

                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        return null;

                    return new Usuario
                    {
                        Id = Convert.ToInt32(reader["id_usuario"]),
                        Nome = reader["nome"].ToString(),
                        Login = reader["login"].ToString(),
                        Perfil = reader["perfil"].ToString(),
                        Ativo = Convert.ToBoolean(reader["ativo"])
                    };
                }
            }
        }

        public static DataTable Listar(string busca)
        {
            using (var conexao = Conexao.Abrir())
            using (var cmd = new MySqlCommand(
                "SELECT id_usuario AS Id, nome AS Nome, login AS Login, perfil AS Perfil, ativo AS Ativo " +
                "FROM USUARIO WHERE nome LIKE @busca OR login LIKE @busca ORDER BY nome", conexao))
            {
                cmd.Parameters.AddWithValue("@busca", "%" + (busca ?? "").Trim() + "%");
                var tabela = new DataTable();
                tabela.Load(cmd.ExecuteReader());
                return tabela;
            }
        }

        public static void Inserir(Usuario u)
        {
            string hash = SessaoAtual.GerarHashSha256(u.Senha);

            using (var conexao = Conexao.Abrir())
            using (var cmd = new MySqlCommand(
                "INSERT INTO USUARIO (nome, login, senha_hash, perfil, ativo) " +
                "VALUES (@nome, @login, @hash, @perfil, @ativo)", conexao))
            {
                cmd.Parameters.AddWithValue("@nome", u.Nome.Trim());
                cmd.Parameters.AddWithValue("@login", u.Login.Trim());
                cmd.Parameters.AddWithValue("@hash", hash);
                cmd.Parameters.AddWithValue("@perfil", u.Perfil);
                cmd.Parameters.AddWithValue("@ativo", u.Ativo ? 1 : 0);
                cmd.ExecuteNonQuery();
            }
        }

        public static void Atualizar(Usuario u)
        {
            using (var conexao = Conexao.Abrir())
            {
                bool alterarSenha = !string.IsNullOrWhiteSpace(u.Senha);
                string sql = alterarSenha
                    ? "UPDATE USUARIO SET nome = @nome, login = @login, senha_hash = @hash, perfil = @perfil, ativo = @ativo WHERE id_usuario = @id"
                    : "UPDATE USUARIO SET nome = @nome, login = @login, perfil = @perfil, ativo = @ativo WHERE id_usuario = @id";

                using (var cmd = new MySqlCommand(sql, conexao))
                {
                    cmd.Parameters.AddWithValue("@nome", u.Nome.Trim());
                    cmd.Parameters.AddWithValue("@login", u.Login.Trim());
                    if (alterarSenha)
                        cmd.Parameters.AddWithValue("@hash", SessaoAtual.GerarHashSha256(u.Senha));
                    cmd.Parameters.AddWithValue("@perfil", u.Perfil);
                    cmd.Parameters.AddWithValue("@ativo", u.Ativo ? 1 : 0);
                    cmd.Parameters.AddWithValue("@id", u.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
