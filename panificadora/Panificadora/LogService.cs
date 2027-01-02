using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace Panificadora
{
    // Serviço centralizado de auditoria que grava ações na tabela LOG_AUDITORIA
    public static class LogService
    {
        public static void Registrar(string acao, string entidade, string detalhes)
        {
            if (SessaoAtual.IdUsuario <= 0) return;

            try
            {
                using (var conexao = Conexao.Abrir())
                using (var cmd = new MySqlCommand(
                    "INSERT INTO LOG_AUDITORIA (id_usuario, acao, entidade, detalhes) " +
                    "VALUES (@id_usuario, @acao, @entidade, @detalhes)", conexao))
                {
                    cmd.Parameters.AddWithValue("@id_usuario", SessaoAtual.IdUsuario);
                    cmd.Parameters.AddWithValue("@acao", Truncate(acao, 50));
                    cmd.Parameters.AddWithValue("@entidade", Truncate(entidade, 50));
                    if (string.IsNullOrWhiteSpace(detalhes))
                        cmd.Parameters.AddWithValue("@detalhes", DBNull.Value);
                    else
                        cmd.Parameters.AddWithValue("@detalhes", Truncate(detalhes, 255));

                    cmd.ExecuteNonQuery();
                }
            }
            catch
            {
                // Evita interromper fluxos operacionais caso ocorra falha ao gravar auditoria
            }
        }

        public static DataTable Listar(DateTime? dataInicio, DateTime? dataFim, string usuarioFiltro, string acaoFiltro)
        {
            using (var conexao = Conexao.Abrir())
            {
                string sql =
                    "SELECT l.id_log AS Id, l.data_hora AS DataHora, u.nome AS Usuario, u.login AS Login, " +
                    "u.perfil AS Perfil, l.acao AS Acao, l.entidade AS Entidade, l.detalhes AS Detalhes " +
                    "FROM LOG_AUDITORIA l " +
                    "JOIN USUARIO u ON u.id_usuario = l.id_usuario " +
                    "WHERE 1=1 ";

                if (dataInicio.HasValue)
                    sql += "AND DATE(l.data_hora) >= @dataInicio ";
                if (dataFim.HasValue)
                    sql += "AND DATE(l.data_hora) <= @dataFim ";
                if (!string.IsNullOrWhiteSpace(usuarioFiltro))
                    sql += "AND (u.nome LIKE @usuario OR u.login LIKE @usuario) ";
                if (!string.IsNullOrWhiteSpace(acaoFiltro))
                    sql += "AND (l.acao LIKE @acao OR l.entidade LIKE @acao) ";

                sql += "ORDER BY l.data_hora DESC, l.id_log DESC LIMIT 500";

                using (var cmd = new MySqlCommand(sql, conexao))
                {
                    if (dataInicio.HasValue)
                        cmd.Parameters.AddWithValue("@dataInicio", dataInicio.Value.Date);
                    if (dataFim.HasValue)
                        cmd.Parameters.AddWithValue("@dataFim", dataFim.Value.Date);
                    if (!string.IsNullOrWhiteSpace(usuarioFiltro))
                        cmd.Parameters.AddWithValue("@usuario", "%" + usuarioFiltro.Trim() + "%");
                    if (!string.IsNullOrWhiteSpace(acaoFiltro))
                        cmd.Parameters.AddWithValue("@acao", "%" + acaoFiltro.Trim() + "%");

                    var tabela = new DataTable();
                    tabela.Load(cmd.ExecuteReader());
                    return tabela;
                }
            }
        }

        private static string Truncate(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return "";
            string trimmed = value.Trim();
            return trimmed.Length <= maxLength ? trimmed : trimmed.Substring(0, maxLength);
        }
    }
}
