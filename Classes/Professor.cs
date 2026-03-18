using Org.BouncyCastle.Crypto.Digests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using System.Windows.Forms;
using System.Drawing.Text;

namespace plicativo_Escola
{
    public class Professor
    {
        public string nome { get; set; }
        public string dataNascimento { get; set; }
        protected string estado { get; set; }
        protected string cidade { get; set; }
        private string usuario { get; set; }
        private string senha { get; set; }
        private string telefone { get; set; }
        private string cpf { get; set; }

        Conexao conexao = new Conexao();
        string sql;
        MySqlCommand comando;
        public Professor(string nomeConst, string dataNascimentoConst, string estadoConst, string cidadeConst, string cpfConst, string telefoneConst, string usuarioConst, string senhaConst)
        {
            nome = nomeConst;
            dataNascimento = dataNascimentoConst;
            estado = estadoConst;
            cidade = cidadeConst;
            cpf = cpfConst;
            telefone = telefoneConst;
            usuario = usuarioConst;
            senha = senhaConst;

        }


        public void CadastrarProfessor()
        {
            Console.WriteLine("nome dentro da função cadastrar: "+ nome);
            try
            {
                conexao.abrirconexao();
                sql = "INSERT INTO professor (nome, dataNascimento, telefone, cpf, estado, cidade, usuario, senha) VALUES (@nome, @dataNascimento, @telefone, @cpf, @estado, @cidade, @usuario, @senha)";
                comando = new MySqlCommand(sql, conexao.conexao);
                comando.Parameters.AddWithValue("@nome", nome);
                comando.Parameters.AddWithValue("@dataNascimento", dataNascimento);
                comando.Parameters.AddWithValue("@telefone", telefone);
                comando.Parameters.AddWithValue("@cpf", cpf);
                comando.Parameters.AddWithValue("@estado", estado);
                comando.Parameters.AddWithValue("@cidade", cidade);
                comando.Parameters.AddWithValue("@usuario", usuario);
                comando.Parameters.AddWithValue("@senha", senha);
                comando.ExecuteNonQuery();
                MessageBox.Show("Professor Cadastrado com sucesso!");
                conexao.fecharconexao();

            }
            catch (Exception ex)
            {
                MessageBox.Show("erro ao cadastrar professor. erro:" + ex.Message);
                conexao.fecharconexao();

            }
        }

    }
}


            




