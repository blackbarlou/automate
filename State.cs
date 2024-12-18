using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tp
{
    /// <summary>
    /// Un état a un nom (p.ex. "s0", "s1", ou peu importe), peut être un état final, et peut transiter vers d'autres états
    /// selon un input lu (on a donc une liste de transitions, où chaque transition est un tuple (input, nouvel état) 
    /// </summary>
    public class State
    {
        public bool IsFinal {get; private set;}
        public string Name { get; private set; }
        public List<Transition> Transitions { get; private set; }

        public State (string name, bool isFinal)
        {
            Name = name;
            IsFinal = isFinal;
            Transitions = new List<Transition>();
        }

        /**
         * ici nous avons transformer la liste de transitionn en une chaine descriptive en utilisant la methode string.join
         * Cette méthode combine tous les éléments d'une collection en une seule chaîne, séparés par une chaîne spécifiée
         * Ici, les transitions sont combinées avec ", " comme séparateur.
         */
        public override string ToString()
        {
            var description = string.Join(", ", Transitions.Select(t => $"{t.Input}->{t.TransiteTo.Name}"));
            return $"{Name} (Final: {IsFinal}) Transitions: [{description}]";
        }
    }
}
