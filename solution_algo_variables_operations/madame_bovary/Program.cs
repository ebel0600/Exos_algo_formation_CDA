namespace madame_bovary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //declaration
            bool ilFaitBeau, bicycletteEnEtat, estRapidementReparable, bovaryChezMoi, bovaryBiblioMun;

            //histoire
            Console.WriteLine("Fait-il beau ?");
            ilFaitBeau = bool.Parse(Console.ReadLine());
            if (ilFaitBeau)
            {
                Console.WriteLine("Je sors ma bicyclette, est elle en bon etat ?");
                bicycletteEnEtat = bool.Parse(Console.ReadLine());
                if (bicycletteEnEtat)
                {
                    Console.WriteLine("Je pars en balade !");
                }
                else
                {
                    Console.WriteLine("Je vais chez le garagiste, est ce rapidement réparable ?");
                    estRapidementReparable = bool.Parse(Console.ReadLine());
                    if (estRapidementReparable)
                    {
                        Console.WriteLine("Je fais réparer mon vélo puis je pars en balade !");
                    }
                    else
                    {
                        Console.WriteLine("Je vais cueillir des joncs !");
                    }

                }
            }
            else
            {
                Console.WriteLine("Je vais passer l'apres midi a lire, ai-je Mme Bovary dans ma bibliotheque ?");
                bovaryChezMoi = bool.Parse(Console.ReadLine());
                if (bovaryChezMoi)
                {
                    Console.WriteLine("J'ai trouve Mme Bovary ! je lis chez moi.");
                }
                else
                {
                    Console.WriteLine("Je ne retrouve pas cet ouvrage chez moi, je vais donc a la bibliotheque municipale. S'y trouve-t-il ?");
                    bovaryBiblioMun = bool.Parse(Console.ReadLine());
                    if (bovaryBiblioMun)
                    {
                        Console.WriteLine("J'ai trouvé le livre là, je vais pouvoir le lire");
                    }
                    else
                    {
                        Console.WriteLine("Je ne l'ai pas trouvé, je vais sélectionner un roman policier et lire chez moi");
                    }
                }
            }
            Console.WriteLine("Ma journée se termine, à demain !");
        }
    }
}
