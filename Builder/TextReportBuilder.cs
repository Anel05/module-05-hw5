using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hw5.Builder
{
    public class TextReportBuilder : IReportBuilder
    {
        private Report _report = new Report();

        public void SetHeader(string header)
        {
            _report.Header = $"*** {header} ***";
        }

        public void SetContent(string content)
        {
            _report.Content = content;
        }

        public void SetFooter(string footer)
        {
            _report.Footer = $"--- {footer} ---";
        }

        public Report GetReport()
        {
            return _report;
        }
    }
}
