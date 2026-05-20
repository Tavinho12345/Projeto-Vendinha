using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Vendinha.Models;
using Vendinha.Service;

namespace ConsoleApp1.Controllers
{
    public class ClienteController
    {


        private ClienteService clienteService = new ClienteService();

        public void Executar()
        {
            while (true)
            {
                Console.WriteLine("\n1 - Cadastrar Cliente");
                Console.WriteLine("2 - Listar Clientes");
                Console.WriteLine("3 - Adicionar Divida");
                Console.WriteLine("4 - Pagar Divida");
                Console.WriteLine("0 - Sair");

                Console.Write("Escolha: ");
                int opcao = int.Parse(Console.ReadLine());

                if (opcao == 1)
                {
                    CadastrarCliente();
                }
                else if (opcao == 2)
                {
                    ListarClientes();
                }

                else if (opcao == 3)
                {
                    Console.WriteLine("Digite o CPF cliente");
                    var cpf = Console.ReadLine();

                    Console.WriteLine("Digite o valor da divida");
                    decimal valor = decimal.Parse(Console.ReadLine());

                    clienteService.AdicionarDivida(cpf, valor);

                }


                else if (opcao == 4)
                {
                    Console.WriteLine("Digite o CPF do cliente:");
                    var cpf = Console.ReadLine();

                    clienteService.PagarDivida(cpf);
                }



                else if (opcao == 0)
                {
                    return;
                }
                else
                {
                    Console.WriteLine("Opção inválida.");
                }
            }
        }

        private void CadastrarCliente()
        {
            Console.WriteLine("Digite o nome:");
            var nome = Console.ReadLine();

            Console.WriteLine("Digite o CPF:");
            var cpf = Console.ReadLine();

            if (cpf.Length != 11)
            {
                Console.WriteLine("Cpf invalido");
                return;
            }


            Console.WriteLine("Digite o email:");
            var email = Console.ReadLine();

            if (!email.Contains("@"))
            {
                Console.WriteLine("Email invalido");
                return;
            }



            Console.WriteLine("Digite a data de nascimento:");
            DateTime dataNascimento = DateTime.Parse(Console.ReadLine());

            Cliente cliente = new Cliente();

            cliente.Nome = nome;
            cliente.CPF = cpf;
            cliente.Email = email;
            cliente.DataNascimento = dataNascimento;

            clienteService.CadastrarCliente(cliente);
        }

        private void ListarClientes()
        {
            var clientes = clienteService.ListarClientes();

            foreach (var cliente in clientes)
            {
                Console.WriteLine("=======================");
                Console.WriteLine($"Nome: {cliente.Nome}");
                Console.WriteLine($"CPF: {cliente.CPF}");
                Console.WriteLine($"Email: {cliente.Email}");
                Console.WriteLine($"Idade: {cliente.Idade}");


                if (cliente.Dividas.Count == 0)
                {
                    Console.WriteLine("Nenhuma divida");

                }
                else
                {
                    foreach (var divida in cliente.Dividas)
                    {
                        Console.WriteLine($"Valor da divida: R$ {divida.Valor}");

                        if (divida.Paga)
                        {
                            Console.WriteLine("Status: Paga");
                        }
                        else
                        {
                            Console.WriteLine("Status: Em aberto");
                        }
                     }
                    
                   }
               }
          }
      } 
 }
