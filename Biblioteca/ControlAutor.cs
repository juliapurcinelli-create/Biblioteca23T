using Google.Protobuf.WellKnownTypes;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca
{
     class ControlAutor
    {
        DAOAutor autor;
        public int opcao;
        public ControlAutor()
        {
           this.autor = new DAOAutor();// abrindo a conexao BD
          
        
        }//fim do construtor 

        // mostrar MENU 

        public void MostrarMenu()
        {

            Console.WriteLine("-------Menu--------\n\n" +
                              "\n 0.Sair"               +
                              "\n 1.Cadastrar"          +
                              "\n 2.Consultar Tudo"       +
                              "\n 3.Consultar por Codigo" +
                              "\n 4.Atualizar "         +
                              "\n 5.Excluir"            +
                              "\n Escolha uma das opçoes acima: " );

            this.opcao=Convert.ToInt32( Console.ReadLine());   
                                                          
        }// fim do metodo 

        public void ExecutarOperacao()
        {
            do
               { 
                    this.MostrarMenu(); //Mostrar as opçoes disponiveis 
                    switch (this.opcao)
                  {
                    case 0:
                        Console.WriteLine("Obrigado!");
                        break;
                    case 1:
                        Console.WriteLine("cadastrar Autor!");
                        // formulario de cadastro 
                        Console.WriteLine("informe o nome do autor: ");
                        string nome = Console.ReadLine();

                        Console.WriteLine("informe o gênero do autor: ");
                        string genero = Console.ReadLine();

                        Console.WriteLine("informe o endereço do autor");
                        string endereco = Console.ReadLine();

                        this.autor.Inserir(nome, genero, endereco);

                        break;
                    case 2:
                        Console.WriteLine("Consultar Tudo - Autor !");
                        //chamar metodo 
                        Console.WriteLine(this.autor.ConsultarTudo()  );
                        break;
                    case 3:
                        Console.WriteLine(" Consulta por codigo- Autor");
                        // pedir o codigo 
                        Console.WriteLine("informe um codigo:");
                        int codigo= Convert.ToInt32(Console.ReadLine());        
                        //chamar o metodo 
                        Console.WriteLine(this.autor.ConsultarPorCodigo(codigo));  
                        break;
                    case 4:
                        Console.WriteLine("Atualizar  Autor");
                        Console.WriteLine(" informe o codigo do autor que deseja atualizar");   
                        codigo= Convert.ToInt32(Console.ReadLine());



                        //// criar um menu para atualizaçao ]
                        Console.WriteLine(" escolha qual campo deseja atualizar" +
                                          "\n 1.Nome"                            +
                                          "\n 2.Genero"                          +
                                          "\n 3.Endereço");
                        int opcaoCampo= Convert.ToInt32(Console.ReadLine());
                        string campo = "";
                        // Escolha 
                         switch ( opcaoCampo)
                            {
                                case 1:
                                campo = "Nome ";
                                break;
                                case 2:
                                campo = "Genero";
                                break;  
                                case 3:
                                campo = "Endereço";
                                break;  

                            default:
                                Console.WriteLine(" Não é possivel atualizar! Escolha um campo Válido");
                                break;
                               
                        }// fim do escolha 

                        // pedir um novo dado 
                        Console.WriteLine($"informe um novo {campo}");
                        String novoDado= Console.ReadLine();    
                        Console.WriteLine(this.autor.Atualizar(codigo,campo,novoDado));//chamar o método atualizar
                                          
                        break;
                    case 5:
                        Console.WriteLine( " Excluir Autor");
                        // solicitar um codigo 
                        Console.WriteLine("informe o autor que deseja excluir");
                        codigo= Convert.ToInt32(Console.ReadLine());        

                        Console.WriteLine(this.autor.Deletar(codigo));  
                        break;

                    default:
                        Console.WriteLine("Código informado é inválido!");
                        break;                   
            }// fim do esolha 
        } while(this.opcao !=0); 

        }//fim do metodo 

    } // fim do controlAutor 
}//fim da classe 
