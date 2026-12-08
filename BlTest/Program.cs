using BlApi;
public class Program
{

    static readonly BlApi.IBl s_bl = BlApi.Factory.Get();
    public static void Main(string[] args)
    {
        DalTest.Initialization.Initialize();

    }

    public void Menu()
    {
        Console.WriteLine("Hello, enter your Tz");
        int id = int.Parse(Console.ReadLine());

    }

    public int ChoseTest(int id)
    {
        int choose;
        var testList = s_bl.Student.GetTestsForStudent(id);
         Console.WriteLine("Your test List:");
            foreach (var e in testList)
            {
                Console.WriteLine($"{e.testId}: {e.testType} - {e.dateOfTest}");
            }
        do
        {
            Console.WriteLine("Enter the number of the test that you want to do");
            choose=int.Parse(Console.ReadLine());

        } while (testList.Where(e=>e.testId==choose)!=null);
        return choose;
    }

    public void fullTest(int testId)
    {

    }
}
