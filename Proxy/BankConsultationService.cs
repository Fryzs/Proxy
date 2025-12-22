using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proxy
{
    public class BankConsultationService : IBankConsultation
    {
        private readonly Dictionary<FAQQuestion, string> _faq;

        public BankConsultationService()
        {
            _faq = BuildFaq();
        }

        public ConsultationResult GetAnswer(FAQQuestion question)
        {
            if (!_faq.TryGetValue(question, out var answer))
                answer = "Відповідь на це питання тимчасово недоступна.";

            return new ConsultationResult
            {
                Question = question,
                Answer = answer,
                CreatedAt = DateTime.Now,
                Source = "Service"
            };
        }

        public List<FAQQuestion> GetAvailableQuestions()
            => _faq.Keys.ToList();

        private Dictionary<FAQQuestion, string> BuildFaq()
        {
            return new Dictionary<FAQQuestion, string>
            {
                { FAQQuestion.WorkingHours, "Графік роботи: Пн–Пт 09:00–18:00, Сб 10:00–14:00, Нд — вихідний." },
                { FAQQuestion.CardTariffs, "Тарифи по картках залежать від типу: стандарт/преміум. Комісії можна уточнити у відділенні або в застосунку." },
                { FAQQuestion.LoanConditions, "Кредитні умови: сума і ставка залежать від доходу та кредитної історії. Попередній розрахунок робиться за кілька хвилин." },
                { FAQQuestion.AccountOpening, "Відкриття рахунку: паспорт + ІПН. Можливо онлайн або у відділенні." },
                { FAQQuestion.CurrencyExchangeRatesInfo, "Курси валют: актуальні значення доступні у відділенні та в мобільному банкінгу." },
                { FAQQuestion.DepositTerms, "Депозити: строк/ставка залежать від програми. Є опції з поповненням та достроковим зняттям (з умовами)." },
                { FAQQuestion.OnlineBankingHelp, "Онлайн-банкінг: допомога з входом/паролем/підтвердженням доступна у службі підтримки." },
                { FAQQuestion.ContactsAndBranches, "Контакти: гаряча лінія та адреси відділень є на офіційному сайті та в застосунку." }
            };
        }
    }
}
