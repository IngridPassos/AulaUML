using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using appIntegracaoUML.Models;

namespace appIntegracaoUML.Business
{
    public class PontoService
    {
        public void RegistrarPonto(ControleDePonto ponto)
        {

        }

        public decimal CalcularHorasExtras(TimeSpan entrada, TimeSpan saida)
        {
            TimeSpan jornadaNormal = new TimeSpan(8, 0, 0);
            TimeSpan horasTrabalhadas = saida - entrada;

            return horasTrabalhadas > jornadaNormal
                ? (decimal)(horasTrabalhadas - jornadaNormal).TotalHours
                : 0;
        }
    }
}
