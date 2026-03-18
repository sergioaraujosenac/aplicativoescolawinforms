using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace plicativo_Escola
{

    public class Conexao
    {

        string server = "localhost";
        string database = "aplicativoescola";
        string user = "root";
        string password = "";
        public MySqlConnection conexao;

        public void abrirconexao()
        {
            try
            {

                string caminhoconexao = $"server={server};database={database};user={user};password={password}";
                conexao = new MySqlConnection(caminhoconexao);

            
                conexao.Open();

            }
            catch (Exception ex)
            {
                MessageBox.Show("erro ao abrir a conexao:" + ex.Message);

            }


        }
        public void fecharconexao()
        {


            string caminhoconexao = $"server={server};database={database};user={user};password={password}";
            conexao = new MySqlConnection(caminhoconexao);

            try
            {
                conexao.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show("erro ao fechar a conexao:" + ex.Message);

            }


        }

    }
}