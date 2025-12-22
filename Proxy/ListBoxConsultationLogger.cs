using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proxy
{
    public class ListBoxConsultationLogger : IConsultationLogger
    {
        private readonly ListBox _listBox;

        public ListBoxConsultationLogger(ListBox listBox) => _listBox = listBox;

        public void LogRequest(FAQQuestion question)
        {
            _listBox.Items.Add($"→ Запит: {question}");
        }

        public void LogResponse(ConsultationResult result)
        {
            _listBox.Items.Add($"← Відповідь ({result.Source}): {result.Answer}");
        }
    }
}
