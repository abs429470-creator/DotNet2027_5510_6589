

using BlApi;

namespace BlImplementation
{
    internal class Bl: BlApi.IBl
    {
        public IStudent Student => new StudentImplementation();
        public ITest Test => new TestImplementation();
        public IQuestion Question => new QuestionImplementation();
    }
    
}
