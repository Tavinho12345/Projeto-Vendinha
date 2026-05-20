using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Vendinha.Models;
using System.Linq;

namespace Vendinha.Service
{
    internal class ClienteService
    {

        // lista para armazenar os clientes //
        private List<Cliente> clientes = new List<Cliente>();


        // metodo de cadastro dos clientes
        public void CadastrarCliente(Cliente cliente)
        {
            // verificando se ja existe um cpf igual
            if (clientes.Any(c => c.CPF == cliente.CPF))
            {
                Console.WriteLine("CPF já cadastrado.");
                return;
            }


            // adiciona clientes na lista
            clientes.Add(cliente);
            Console.WriteLine("Cliente cadastrado com sucesso!");
        }


        // metodo para listar clientes
        public List<Cliente> ListarClientes()
        {
            return clientes;

        }
        // metodo para adicionar dividas


        public void AdicionarDivida(string cpf, decimal valor)
        {


            // procura o cliente pelo cpf
            var cliente = clientes.FirstOrDefault(c => c.CPF == cpf);

            // verirfica se o cliete ja existe
            if (cliente == null)
            {
                Console.WriteLine("Cliente não encontrado.");
                return;
            }


            // aqui verificamos se o cliente ja possui alguma divida em aberto
            bool possuiDividaAberta = cliente.Dividas.Any(d => d.Paga == false);

            if (possuiDividaAberta)
            {
                Console.WriteLine("Cliente já possui dívida em aberto.");
                return;
            }

            // aqui cria uma divida nova caso nao possua uma divida 
            Divida divida = new Divida();

            divida.Valor = valor;
            divida.Paga = false;
            divida.DataCriacao = DateTime.Now;

            cliente.Dividas.Add(divida);


            Console.WriteLine("Dívida adicionada com sucesso.");

        }


            // metodo para pagar a divida
            public void PagarDivida(string cpf)
        {
            var cliente = clientes.FirstOrDefault(c => c.CPF == cpf);

            if (cliente == null)
            {
                Console.WriteLine("Cliente não encontrado.");
                return;
            }

            var divida = cliente.Dividas.FirstOrDefault(d => d.Paga == false);

            if (divida == null)
            {
                Console.WriteLine("Cliente não possui dívida em aberto.");
                return;
            }


            // marca a divida como paga
            divida.Paga = true;

            // definindo a data do pagamento
            divida.DataPagamento = DateTime.Now;

         
            Console.WriteLine("Dívida paga com sucesso.");
        
                
            
               }

            }
        }







    

