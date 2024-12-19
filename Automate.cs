using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace tp
{
    public class Automate
    {
        public State InitialState { get; private set; }
        public State CurrentState { get; private set; }
        public List<State> States { get; private set; }
        public bool IsValid { get; private set; }

        public Automate(string filePath)
        {
            States = new List<State>();
            LoadFromFile(filePath);
        }

        private void LoadFromFile(string filePath)
        {
            try
            {
                var lignes = File.ReadAllLines(filePath); //recuperation du contenu du fichier dans un tableau de string
                foreach (var ligne in lignes)
                {
                    var part = ligne.Split(' ');
                    if (part.Length == 0) 
                        continue; //ne pas s'arreter a une ligne vide
                    switch (part[0])
                    {
                        case "state":
                            if (part.Length < 4)
                            {
                                Console.WriteLine("definition d'etat invalide");
                                continue;
                            }

                            var stateName = part[1];
                            var isFinal = part[2] == "1";
                            var isInitial = part[3] == "1";

                            var state = new State(stateName, isFinal);
                            States.Add(state);

                            if (isInitial)
                                InitialState = state;
                            break;

                        case "transition":
                            if (part.Length < 4)
                            {
                                Console.WriteLine($"transition invalide: {ligne}");
                                continue;
                            }

                            var fromState = States.FirstOrDefault(s => s.Name == part[1]);
                            var input = part[2][0];
                            var toState = States.FirstOrDefault(s => s.Name == part[3]);

                            if (fromState == null || toState == null)
                            {
                                Console.WriteLine($"mauvaise definition d'etat de transition: {ligne}");
                                continue;
                            }

                            fromState.Transitions.Add(new Transition(input, toState));
                            break;

                        default:
                            Console.WriteLine($"commande invalide: {ligne}");
                            break;
                    }

                }
                    
            }
            catch (Exception e)
            {
                Console.WriteLine($"erreur lors du chargement de l'automate {e.Message}");
            }
        }

        public bool Validate(string input)
        {
            bool isValid = true;
            Reset();

            // Vous devez transformer l'input en une liste / un tableau de caractères (char) et les lire un par un;
            // L'automate doit maintenant à jour son "CurrentState" en suivant les transitions et en respectant l'input.
            // Considérez que l'automate est déterministe et que même si dans les faits on aurait pu mettre plusieurs
            // transitions possibles pour un état et un input donné, le 1er trouvé dans la liste est le chemin emprunté.
            // Si aucune transition n'est trouvé pour un état courant et l'input donné, cela doit retourner faux;
            // Si tous les caractères ont été pris en compte, on vérifie si l'état courant est final ou non et on retourne
            // vrai ou faux selon.

            // VOUS DEVEZ OBLIGATOIREMENT AFFICHER la suite des états actuel, input lu, et état transité pour qu'on puisse
            // suivre le déroulement de l'analyse.

            return isValid;
        }

        public void Reset()
        {
            // Vous devez faire du code pour indiquer ce que signifie réinitialiser l'automate avant chaque validation.
        }

        public override string ToString()
        {
            // Vous devez modifier cette partie de sorte à retourner un équivalent string qui décrit tous les états et
            // la table de transitions de l'automate.
            return base.ToString(); // On ne retournera donc pas le ToString() par défaut
        }
    }
}
