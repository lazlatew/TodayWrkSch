namespace DefiningOfClassPersonExampl
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person FirstPerson = new Person();
            FirstPerson.Name = "Dimitar";
            FirstPerson.Age = 16;

            FirstPerson.IntroduceYourself();
        }
    }
}
