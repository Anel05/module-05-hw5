using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hw5.Builder
{
    public class HtmlReportBuilder : IReportBuilder
    {
        private Report _report = new Report();

        public void SetHeader(string header)
        {
            _report.Header = $"<h1>{header}</h1>";
        }

        public void SetContent(string content)
        {
            _report.Content = $"<p>{content}</p>";
        }

        public void SetFooter(string footer)
        {
            _report.Footer = $"<footer>{footer}</footer>";
        }

        public Report GetReport()
        {
            return _report;
        }
    }
}
