using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CleanShop.Domain.Entities
{
    public class Poll
    {
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Question { get; private set; } = string.Empty;
    public Guid CategoryPollId { get; private set; }

    protected Poll() { }

    public Poll(string question, Guid categoryPollId)
    {
        Question = question;
        CategoryPollId = categoryPollId;
    }

    public void UpdateQuestion(string newQuestion) => Question = newQuestion;
    }
}