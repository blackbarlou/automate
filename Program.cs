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

                bool valid = true;
                foreach (var c in langage)
                {
                    if (c != '0' || c != '1')
                    {
                        valid = false;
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


            //---------------------------------------------------------------------------------------------------------------------------
            // Vous devez faire une application dont les étapes d'interactions utilisateurs vont exactement comme suit:
            //
            //      (1) Afficher une entête en console comportant:
            //          -> Nom de votre application
            //          -> Liste de vos noms complets et codes permanents
            //
            //      (2) Charger un fichier en spécifiant le chemin (relatif) du fichier.  Vous pouvez charger un fichier par défaut au démarrage;
            //          ->  Pour le format et la façon de charger le fichier, référez-vous aux détails en commentaire dans la méthode LoadFromFile()
            //              de la classe Automate.
            //          ->  Si après chargement du fichier l'automate est invalide (sa propriété IsValid est à faux), l'application se ferme suite à
            //              l'appuie sur ENTER par l'utilisateur.
            //      (3) La représentation de l'automate doit être affichée à la console sous la forme d'une liste des états et la liste des
            //          transitions de chacune d'entre elles, à la manière d'une pseudo table d'action. Si l'état est un état final cela
            //          doit être apparent;
            //              Par exemple:
            //                  [(s0)]
            //                      --0--> s1
            //                      --1--> s0
            //                  s1
            //                      --0--> s1
            //                      --1--> s2
            //                  s2
            //                      --0--> s1
            //                      --1--> s3
            //                  (s3)
            //
            //              Où s0 et s3 sont des états finaux (parenthèses), s0 est l'état initial (square brackets) et
            //              s3 n'a pas de transition vers d'autres états
            //          ->  Vous DEVEZ surdéfinir les méthodes ToString() des différentes classes fournies de sorte à faciliter l'affichage
            //
            //      (4) Soumettre un input en tant que chaîne de 0 ou de 1
            //          ->  Assurez-vous que la chaine passée ne contient QUE ces caractères
            //              avant d'envoyer n'est pas obligatoire, mais cela ne doit pas faire planter de l'autre coté;
            //          ->  Un message doit indiquer si c'est accepté ou rejeté.
            //          ->  Suite à cela, on doit demander à l'utilisateur s'il veut enter un nouvel input plutôt que de quitter
            //              afin de faire des validations en rafales.
            //
            //      (5) Au moment où l'utilisateur choisit de quitter, un message s'affiche lui disant que l'application va se fermer après
            //          avoir appuyé sur ENTER.
        }
    }

