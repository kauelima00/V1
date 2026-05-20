using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LojaDeTenis
{
    internal class Clienteinfo
    {
       public string Nome;
       public string Cpf;
       public string Email;
        public string Telefone;

        public Clienteinfo(string nome, string cpf, string email, string telefone)
        {
            Nome =  nome;
            Cpf = cpf;
            Email = email;
            Telefone = telefone;
        }
    }
}
