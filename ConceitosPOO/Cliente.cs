using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConceitosPOO
{
    public class Cliente
    {
        private string _nome;
        private string _cpf;
        private string Nome 
        {
            get
            {  
                return _nome; 
            }
            set
            {
                if (value.Length != 0)
                    _nome = value;
                else
                    throw new Exception("O nome não pode estar vazio");
            }
        }
        private string Cpf
        { 
            get => _cpf;
            set
            {
                if (value.Length == 11)
                    _cpf = value;
                else
                {
                    throw new Exception("O CPF dece ter exatamente 11 digitos!");
                }
            }
        }
    }
}