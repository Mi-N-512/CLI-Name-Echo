// namespaces are mostly virtual directaries untill a physical folder is made
//A made dirrectary will need to be createdd by the user themself


using System;

namespace SampleAuthor.source.repos.Namespacefolder
{
    internal class Program
    {
        //dfe/sef
        static void Main(string[] args)
        {
            String save = "";
            Console.WriteLine("Please enter yor name");
            save = Console.ReadLine();
            Console.WriteLine("Your name is " + save);

        }
    }
}
