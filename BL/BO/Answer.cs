using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BO;

public class Answer
{
    public int answerId {  get; set; }
    public int questionId { get; set; }
    public string? content { get; set; }
    public bool correctAnswer { get; set; }

    public override string ToString()=> this.ToStringProperty() ?? "null";

}
