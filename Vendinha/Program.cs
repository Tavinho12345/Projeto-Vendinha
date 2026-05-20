using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using ConsoleApp1.Controllers;

class Program
{
    static void Main(string[] args)
    {
        var controller = new ClienteController();
        controller.Executar();
    }
}