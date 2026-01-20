using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using appIntegracaoUML.Models;

namespace appIntegracaoUML.Business
{
    public class PagamentoService
    {
        public FolhaDePagamento GerarFolha(Funcionario funcionario, decimal horasExtras)
        {
            var folha = new FolhaDePagamento
            {
                FuncionarioId = funcionario.Id,
                Data = DateTime.Now,
                SalarioBase = funcionario.Salario,
                HorasExtras = horasExtras * 20,
                Descontos = 100
            };

            return folha;
        }
    }
}
