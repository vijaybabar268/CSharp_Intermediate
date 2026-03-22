/* Composition (has-a) relationship example
 
 * Benifits
 * 1. Reuse code
 * 2. More flexible
 * 3. Loosely coupled 
 
 * Disadvantages
 1. Hard to understand
 */

namespace CompositionDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Composition relationship example!\n");

            var dbMigrator = new DbMigrator(new Logger());
            dbMigrator.Migrate();

            Console.WriteLine("");

            var installer = new Installer(new Logger());
            installer.Install();

            Console.ReadLine();
        }
    }
}
