namespace inversion_valeurs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //declaration
            int  a, b;

            //saisie variables
            Console.WriteLine("Entrez la valeur de a");
            a = int.Parse(Console.ReadLine());
            Console.WriteLine("Entrez la valeur de b");
            b = int.Parse(Console.ReadLine());

            //traitement
            Inverser(ref a, ref b);

            //affichage resultat
            Console.WriteLine("Apres inversion des valeurs, a = " + a + " et b = " + b+".");
        }

        static void Inverser(ref int a, ref int b)
        {
            int temp;
            temp = a;
            a = b;
            b = temp;
        }
    }
}
