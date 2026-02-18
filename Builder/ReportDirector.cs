using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hw5.Builder
{
    public class ReportDirector
    {
        public void ConstructReport(IReportBuilder builder)
        {
            builder.SetHeader("Отчет за 2026 год");
            builder.SetContent("Выручка выросла на 25%");
            builder.SetFooter("Конец отчета");
        }

    }
}
