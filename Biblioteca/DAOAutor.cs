using Google.Protobuf.WellKnownTypes;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca
{     

    class DAOAutor
    {
        public MySqlConnection conexao; // criando a variavel que representa o banco 
        public string dados;
        public string comando;
        public int []codigo;
        public string []nome;
        public string []genero;
        public string []endereco;
        public int i;
        public int contar;
        public string msg;
        public DAOAutor()
        { 
                  // conexao com o banco de dados 
            conexao = new MySqlConnection("server=localhost;DataBase=registro;Uid=root;Password=;Convert Zero DateTime=True");
            try
            {
                conexao.Open();// abir a conexao 
                Console.WriteLine("conectado com SUCESSO!!");
              

            }
            catch (Exception erro) 
            { 
              Console.WriteLine($" algo deu errado!\n\n {erro}");
                conexao.Close();// fechar a conexao com BD
            } // fim do try_catch 
                                

        }// fim do construtor 

        // inserir o dado no banco 

        public void Inserir(string nome, string genero, string endereco)
        {
            try

            {
                this.dados = $"('','{nome}','{genero}','{endereco}')";
                this.comando = $" Insert into autor(codigo,nome,genero,endereco) values{this.dados}";
                //inserir o comando no BD
                MySqlCommand sql = new MySqlCommand(this.comando, this.conexao);
                string resultado = "" + sql.ExecuteNonQuery();// executando comando 
                Console.WriteLine($" inserido com SUCESSO!\n\n {resultado}");


            }
            catch (Exception erro)
            {

                Console.WriteLine($" algo deu ERRADO \n\n{erro}");
           
            }//fim do cath 
            }// fim do metodo

        // preencher vetor---- coletar os dados do banco e preencher o vetor 
        public void PreencherVetor()
        {
            string query = "select * from autor";// buscando todos os dados da tabela autor 
                                                // isntanciar os vetores 
            this.codigo = new int[100];
            this.nome = new string[100];
            this.genero = new string[100];
            this.endereco = new string[100];

            // preencher os vetores com valores padroes 
            for (int i = 0; i < 100; i++)
            {

                this.codigo[i] = 0;
                this.nome[i] = "";
                this.genero[i] = "";
                this.endereco[i] = "";

            }// fim do for 

            //executar comando do SQL
            MySqlCommand coletar = new MySqlCommand(query, this.conexao);
            //leitura do dado do banco 
            MySqlDataReader leitura = coletar.ExecuteReader();  // percorre o banco e traz os dados 

            //zerar o contador 
            i= 0;   
            while ( leitura.Read())
            {

                this.codigo[i]=Convert.ToInt32(leitura["codigo"]);
                this.nome[i]= leitura["nome"] + "";
                this.genero[i]=leitura["genero"] + "";
                this.endereco[i] = leitura["endereco"] + "";
                i++;
                this.contar++; // informar quantos dados tem no banco 

            }// fim do while 

            leitura.Close(); // encerrando o processo de busca 


        }//fim do metodo 

        public string ConsultarTudo()
        {

            PreencherVetor();// para preencher todos os dados do vetor 
            this.msg = "";
            for (i = 0; i < this.contar; i++)
            {
                this.msg += $"\n Código:{this.codigo[i]}" +
                            $"\n Nome: {this.nome[i]}" +
                            $"\nGênero: {this.genero[i]}" +
                            $"\nEndereço:{this.endereco[i]} \n\n";
            } 
            return this.msg;

        } // fim do metodo consultarTudo 



        public string ConsultarPorCodigo(int codigo)
        {

            PreencherVetor();// para preencher todos os dados do vetor 
            this.msg = "";
            for (i = 0; i < this.contar; i++)
            {
                if (this.codigo[i] == codigo)
                {
                    this.msg += $"\n Código:{this.codigo[i]}" +
                                $"\n Nome: {this.nome[i]}" +
                                $"\nGênero: {this.genero[i]}" +
                                $"\nEndereço:{this.endereco[i]} \n\n";

                    return this.msg;
                }//fim do IF
            }// fim do FOR 
            return "codigo informado não existe!"; 

        } // fim do metodo consultarTudo 

        public string Atualizar (int codigo, string campo,string novoDado)
        {

            try
            {
                string query = $"update autor set {campo}='{novoDado}' where codigo = '{codigo}'";
                //executar o comando 
                MySqlCommand sql = new MySqlCommand(query,this.conexao);
                string resultado="" + sql.ExecuteNonQuery() ; // comando de inserçao do banco 
                return $"Atualizado com Sucesso \n\n {resultado}";


            }catch (Exception erro)
            {
                return $"Algo deu errado \n\n{erro}";

            }





        }

        public string Deletar (int codigo)
        {

            try
            {
                string query = $"delete from autor where codigo set = '{codigo}'";
                //executar o comando 
                MySqlCommand sql = new MySqlCommand(query, this.conexao);
                string resultado = "" + sql.ExecuteNonQuery(); // comando de inserçao do banco 
                return $"Deletado  com Sucesso \n\n {resultado}";


            }
            catch (Exception erro)
            {
                return $"Algo deu errado \n\n{erro}";

            }





        }





    } // fim da classe 
}//fim do projeto 
