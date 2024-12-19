namespace TP_PIF1006
{
    public class Automate
    {
        public State InitialState { get; private set; }
        public State CurrentState { get; private set; }
        public List<State> States { get; private set; }
        public bool IsValid { get; private set; }

        public Automate(string? filePath)
        {
            States = new List<State>();
            LoadFromFile(filePath);
        }

        private void LoadFromFile(string? filePath)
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
                IsValid = InitialState != null && States.Any();
                if (!IsValid)
                {
                    Console.WriteLine("Automate invalide : Pas d'etat initial ou pas d'etat definit");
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
            Reset(); //reinitialisation de l'automate
            
            var currentState = CurrentState; //mis a jour de l'etat courent de l'automate
            foreach (var c in input) //transformation de l'input (string) en un tableau de chaine de caractere
            {
                Console.WriteLine($"etat courant : {currentState.Name}, input : {c}"); //affichage de l;etat courant
                //recherche de la premiere transition qui correspond a l'etat courent et input
                var transition = currentState.Transitions.FirstOrDefault(t => t.Input == c);
                
                //aucune transition n'est trouvée pour l'input dans l'état courant, retour à l'échec
                if (transition == null)
                {
                    Console.WriteLine($"Aucune transition trouvee pour l'input '{c}' a l'etat '{currentState.Name}'");
                    isValid = false;
                    return isValid;
                }
                
                // Effectue la transition vers le nouvel état.
                currentState = transition.TransiteTo;
                // Affiche l'état vers lequel l'automate est passé.
                Console.WriteLine($"Transition a l'etat: {currentState.Name}");
            }
            // Après avoir traité tous les caractères de l'entrée, on affiche l'état final.
                Console.WriteLine($"Validation complete. etat final: {currentState.Name}, IsFinal: {currentState.IsFinal}");
                
            // Retourne vrai si l'état final est un état final, sinon faux.
            if (!currentState.IsFinal)
                return false;

            return isValid;
        }

        public void Reset()
        {
            CurrentState = InitialState;
            Console.WriteLine($"l'automate reinitialiser  a l'etat initiale : {CurrentState.Name}");
        }

        public override string ToString()
        {
            var statesDescription = string.Join("\n", States.Select(s => s.ToString()));
            return $"Automate:\nEtat Initial: {InitialState.Name}\nEtat:\n{statesDescription}";
        }

    }
}
