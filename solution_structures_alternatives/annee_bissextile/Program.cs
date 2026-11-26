namespace annee_bissextile
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //declaration
            int annee;

            //saisie
            Console.WriteLine("Entrez une année");
            annee = int.Parse(Console.ReadLine());

            //traitement
            if (bissextile(annee))
            {
                Console.WriteLine("Cette annee est bissextile");
            }
            else {
                Console.WriteLine("Cette année n'est pas bissextile");

        }
        static bool bissextile  (int annee)
        {
            return annee % 4 == 0 & !(annee % 100 == 0 & annee % 400 != 0);         
        }

    }
}
