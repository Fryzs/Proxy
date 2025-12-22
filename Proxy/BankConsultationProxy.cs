using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proxy
{
    public class BankConsultationProxy : IBankConsultation
    {
        private IBankConsultation? _service;
        private readonly Dictionary<FAQQuestion, ConsultationResult> _cache = new();
        private readonly IConsultationLogger? _logger;

        public BankConsultationProxy(IConsultationLogger? logger = null)
        {
            _logger = logger;
        }

        public ConsultationResult GetAnswer(FAQQuestion question)
        {
            _logger?.LogRequest(question);

            EnsureService();

            if (_cache.TryGetValue(question, out var cached))
            {
                var fromCache = new ConsultationResult
                {
                    Question = cached.Question,
                    Answer = cached.Answer,
                    CreatedAt = DateTime.Now,
                    Source = "Cache"
                };
                _logger?.LogResponse(fromCache);
                return fromCache;
            }

            if (!ValidateQuestion(question))
            {
                var bad = new ConsultationResult
                {
                    Question = question,
                    Answer = "Такого питання немає у списку консультації.",
                    CreatedAt = DateTime.Now,
                    Source = "Proxy"
                };
                _logger?.LogResponse(bad);
                return bad;
            }
            var result = _service!.GetAnswer(question);
            _cache[question] = result; 
            _logger?.LogResponse(result);
            return result;
        }

        public List<FAQQuestion> GetAvailableQuestions()
        {
            EnsureService();
            return _service!.GetAvailableQuestions();
        }

        private void EnsureService()
        {
            _service ??= new BankConsultationService();
        }

        private bool ValidateQuestion(FAQQuestion question)
        {
            var available = _service!.GetAvailableQuestions();
            return available.Contains(question);
        }
    }
}
