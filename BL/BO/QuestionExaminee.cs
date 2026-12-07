using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BO;

public class QuestionExaminee
{
    public int questionId {  get; set; }
    public int examineeAnswerId { get; set; }

    public override string ToString() => this.ToStringProperty() ?? "null";

}
