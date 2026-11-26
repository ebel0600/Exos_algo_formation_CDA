using System.Net.NetworkInformation;

namespace emprunt
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //declarations
            double tauxInteretAnnnuel, tauxInteretMois, capitalEmprunt, interetMois, amortissementMois, resultat;
            int nbAnneeRemb, nbMois;

            //saisie
            Console.WriteLine("Saisissez votre capital d'emprunt, votre taux d'interet annuel puis le nombre d'annees sur lesquelles rembourser.");
            capitalEmprunt = double.Parse(Console.ReadLine());
            tauxInteretAnnnuel = double.Parse(Console.ReadLine())/100;
            nbAnneeRemb = int.Parse(Console.ReadLine());

            resultat = Mensualite(capitalEmprunt,tauxInteretAnnnuel,nbAnneeRemb);

            //affichage resultat
            Console.WriteLine("Voici la mensualité : " + resultat + "\net annuité : "+Math.Round(resultat*12,2)+"\n\nTableau d'amortissement :\n"+tableauAmort(capitalEmprunt,tauxInteretAnnnuel,nbAnneeRemb));



        }
        static double Mensualite(double capital, double tauxAnnee, int nbAnnee)
        {
            int n = nbAnnee * 12;
            double txMois = tauxAnnee / 12;
            double Q = 1 - Math.Pow(1 + txMois, -n);
            double res = capital * txMois / Q;
            return Math.Round(res,2);
        }

        static string tableauAmort(double capital, double tauxAnnee, int nbAnnee)
        {
            String resultat = "Numero Mois\tPart interet\tPart capital\tCapital restant du\tmensualité cumulee\n";
            int i, nbMois;
            nbMois = nbAnnee * 12;
            double txMois = tauxAnnee / 12;
            double mensu = Mensualite(capital, tauxAnnee, nbAnnee);
            double partInteret = capital * txMois;
            double partCapital = mensu - partInteret;
            resultat+="0\t\t"+Math.Round(partInteret,1)+"\t\t"+Math.Round(partCapital,1)+"\t\t"+Math.Round(capital)+"\t\t\t"+Math.Round(mensu)+"\n";
            for (i = 0; i<nbMois; i++)
            {
                capital -= partCapital;
                partInteret = capital * txMois;
                partCapital = mensu - partInteret;
                resultat += (i+1) + "\t\t" + Math.Abs(Math.Round(partInteret,1)) + "\t\t" + Math.Round(partCapital,1) + "\t\t" + Math.Abs(Math.Round(capital)) + "\t\t\t" + Math.Round(mensu*(1+i)) + "\n";
            }
            return resultat;
        }
    }
}
