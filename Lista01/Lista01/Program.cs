using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lista01
{
    class Nome
    {
        public string MeuNome { get; set; }

        public Nome()
        {
            MeuNome = string.Empty;
        }

        public Nome(string Name)
        {
            MeuNome = Name;
        }

        public void printNome()
        {
            Console.WriteLine(MeuNome);
        }
        
    }

    public class Program
    {
        
        static void Main(string[] args)
        {
            List<Nome> listNomes = new List<Nome>();
            for (int i=1;i<10;i++)
            {
                string n1 = "Nome_" + i.ToString();
                Nome nome = new Nome(n1);
                listNomes.Add(nome);
            }

            foreach (Nome nome in listNomes)
            {
                nome.printNome(); 
            }
        }
    }
}
