using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace plicativo_Escola
{
    public class Aluno
    {
        public string nomeAluno { get; set; }
        public string dataNascimentoAluno { get; set; }
        public string nomeResponsavel { get; set; }
        public string dataNascimentoResponsavel { get; set; }
        public string turmas { get; set; }
        public string  _idAluno { get; set; }
        public string _telefoneResponsavel { get; set; }
        public string  _cpfResponsavel{ get; set; }

        public string cpfAluno { get; set; }

        Conexao conexao= new Conexao();
        string sql;
        MySqlCommand comando;
        public Aluno(string nomeAlunofrm, string dataNascimentoAlunofrm, string nomeResponsavelfrm, string dataNascimentoResponsavelfrm, string turmasfrm, string _idAlunofrm, string _telefoneResponsavelfrm, string _cpfResponsavelfrm )
        {
           nomeAluno = nomeAlunofrm;
            dataNascimentoAluno = dataNascimentoAlunofrm;
            nomeResponsavel = nomeResponsavelfrm;
            dataNascimentoResponsavel = dataNascimentoResponsavelfrm;
            _telefoneResponsavel = _telefoneResponsavelfrm;
            _cpfResponsavel = _cpfResponsavelfrm;

        }
         
          public void CadastrarAluno()
        {

            try
            {
                Conexao conexao = new Conexao();
                conexao.abrirconexao();
                string sql = "INSERT INTO aluno (nomeAluno, dataNascimentoAluno, nomeResponsavel, dataNascimentoResponsavel, _telefoneResponsavel, cpfResponsavel) VALUES  (@nomeAluno, @dataNascimentoAluno, @nomeResponsavel, @dataNascimentoResponsavel, @_telefoneResponsavel, @_cpfResponsavel ) ";

                
                comando = new MySqlCommand(sql, conexao.conexao);
                comando.Parameters.AddWithValue("@nomeAluno", nomeAluno);
                comando.Parameters.AddWithValue("@dataNascimentoAluno", dataNascimentoAluno);
                comando.Parameters.AddWithValue("nomeResponsavel", nomeResponsavel);
                comando.Parameters.AddWithValue("_telefoneResponsavel", _telefoneResponsavel);
                comando.Parameters.AddWithValue("@_cpfResponsavel", _cpfResponsavel);
                comando.Parameters.AddWithValue("@turmas",turmas);
                
                comando.Parameters.AddWithValue("_idAluno", _idAluno);
                MessageBox.Show("Aluno Cadastrado com sucesso!");


            }catch
            (Exception ex)
            {
                MessageBox.Show("erro ao cadastrar Aluno. erro:" + ex.Message);
                conexao.fecharconexao();


            }
        }

    }












}

