using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BO;

public class Test
{
    public int testId { get; set; }
    public testType testType{ get; set; }
    public DateTime dateOfTest { get; set; }
    public int count { get; set; }
    public override string ToString() => this.ToStringProperty() ?? "null";
}
