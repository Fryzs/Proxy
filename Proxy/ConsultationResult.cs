using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proxy
{
    public  class ConsultationResult
    {
        public FAQQuestion Question { get; init; }
        public string Answer { get; init; } = "";
        public DateTime CreatedAt { get; init; } = DateTime.Now;
        public string Source { get; init; } = "";

        public override string ToString()
            => $"[{CreatedAt:HH:mm:ss}] {Question}: {Answer} (Source: {Source})";
    }

}
