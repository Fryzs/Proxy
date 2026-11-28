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

        public void LogRequest(FAQQuestion question) => Add($"→ Запит: {question}");

        public void LogResponse(ConsultationResult result) => Add($"← Відповідь ({result.Source}): {result.Answer}");

        /// <summary>Додає рядок і прокручує журнал до нього (раніше нові записи ховалися внизу).</summary>
        private void Add(string line)
        {
            _listBox.Items.Add(line);
            _listBox.TopIndex = _listBox.Items.Count - 1;
        }
    }
}
