using System.Globalization;

namespace TP_PIF1006;

 /// <summary>
    /// AVANT D'ENTAMER VOTRE TRAVAIL, SVP, VEUILLEZ BIEN LIRE ATTENTIVEMENT LES INSTRUCTIONS ET DIRECTIONS EN COMMENTAIRES DANS LES DIFFÉRENTS
    /// FICHIERS.
    /// 
    /// LES CLASSES ET LEURS MEMBRES PRÉDÉFINIS DOIVENT RESTER TELS QUELS.  VOUS POUVEZ AJOUTER DES MÉTHODES PRIVÉES AU BESOIN, MAIS AU MINIMUM
    /// AJOUTER LE CODE MANQUANT (ET CRÉER LES FICHIERS EN ENTRÉE PERTINENTS) PERMETTANT DE RÉALISER LES FONCTIONNALITÉS DEMANDÉES.
    /// 
    /// VOUS DEVEZ TRAVAILLER EN C# .NET.  LE PROJET EST EN .NET 5.0 AFIN DE S'ASSURER D'UNE COMPATIBILITÉ POUR TOUS ET TOUTES, MAIS VOUS ÊTES
    /// INVITÉ/E/S À UTILISER LA DERNIÈRE VERSION DU FRAMEWORK .NET (8.0).
    /// </summary>
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nom de l'application : AUTOMATE VALIDATOR \n");
            Console.WriteLine("Developpee par : \n" +
                              "NURUDEEN ABIOLA FASHOLA : NURA25349801\n" +
                              "FOMKOUNG TAGNE MICHAEL CEDRIC : FOMM87270100\n" +
                              "TASSEMBEDO WENDPUIRE CLOVER OCEANE : TASW92300500\n" +
                              "AOUDOU MIDOU HALIROU : AOUH63260000\n" +
                              "ISSA OUMAROU EL HADJI : OUMI25129901\n");
            Console.WriteLine("------------------------------------------------------------\n");
            Console.WriteLine("Veillez entrer le path du fichier a lire\n");

            try
            {
                string? filepath = Console.ReadLine();
                if (filepath != null)
                    Console.WriteLine("fichier charge");
                Automate automate = new Automate(filepath);
                // Si l'automate est invalide, on quitte après un appui sur ENTER
                if (!automate.IsValid)
                {
                    Console.WriteLine("L'automate est invalide ou le fichier n'est pas corectement ecrit");
                    return;
                }

                Console.WriteLine("Representation de l'automate");
                Console.WriteLine(automate);

                Console.WriteLine("Veillez entrer un langage a lire par l'automate");
                string? langage = Console.ReadLine();
                langage = langage.Trim();


                bool valid = false;
                foreach (var c in langage)
                {
                    if (c == '0' || c == '1')
                    {
                        valid = true;
                        break;
                    }
                }

                if (!valid)
                {
                    Console.WriteLine("le langage contient des caracteres invalide");
                }
                else
                {
                    bool isAccepted = automate.Validate(langage);
                    if (isAccepted)
                    {
                        Console.WriteLine($"La chaine {langage} est acceptee par l'automate");
                    }
                    else
                    {
                        Console.WriteLine($"La chaine {langage} est rejettee par l'automate");
                    }
                }

                Console.WriteLine("Tapez sur ENTRER pour fermer l'application");
                Console.ReadLine();
            }
            catch (NullReferenceException e)
            {
                Console.WriteLine($"chemin invalide {e.Message}");
            }
        }
        
    }

