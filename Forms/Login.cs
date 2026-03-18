using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace plicativo_Escola
{
    public partial class frmLogin : Form
    {
        string sql;
        MySqlCommand comando;
        Conexao conexao = new Conexao();
        public frmLogin()
        {
            InitializeComponent();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            //codigo para login
            try
            {
                //criar uma variavel chamada conexao do tipo Conexao
                
                conexao.abrirconexao();

                sql = "SELECT * FROM professor WHERE usuario=@usuario AND senha=@senha";
                comando = new MySqlCommand(sql, conexao.conexao);

                MySqlDataAdapter adapter = new MySqlDataAdapter();
                MySqlDataReader reader = null;
                adapter.SelectCommand = comando;
                comando.Parameters.AddWithValue("@usuario", txtUsuario.Text);
                comando.Parameters.AddWithValue("@senha", txtSenha.Text);
                reader = comando.ExecuteReader();


                if (reader.Read())
                {
                    MessageBox.Show("Login realizado com secssso!");
                    SessãoSistema.idUsuario = reader["cpf"].ToString();
                    SessãoSistema.nomeUsuario = reader["nome"].ToString();
                    reader.Close();
                    conexao.fecharconexao();
                    this.Hide();
                    frmPrincipal menuPrincipal = new frmPrincipal();
                    menuPrincipal.ShowDialog();
                    this.Dispose();
                }
                else
                { 
                    MessageBox.Show("Erro ao realizar login. Tente novamente. ");
                    conexao.fecharconexao();
                }
            
            }catch (Exception ex)
            {
                MessageBox.Show("Erro ao realizar login.Erro:" + ex.Message);
                conexao.fecharconexao();
            }

        }

        private void btnCadastro_Click(object sender, EventArgs e)
        {
            //abrir tela cadastro
            //instanciar essa tela = new nome();
            //chamar ela para ser exibida
            //dizer que quando fechada deve liberar a memória - dispose

            frmCadastro telaCadastro = new frmCadastro();
            telaCadastro.ShowDialog();
            telaCadastro.Dispose();


            

        }
    }
}
