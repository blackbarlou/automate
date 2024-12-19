namespace TP_PIF1006
{
    /// <summary>
    /// Une transition représente un tuple (input, nouvel état transité)
    /// </summary>
    public class Transition
    {
        public char Input { get; set; }
        public State TransiteTo { get; set; }

        public Transition(char input, State transiteTo)
        {
            Input = input;
            TransiteTo = transiteTo;
        }

        public override string ToString()
        {
            return $"Input: {Input}, TransiteTo: {TransiteTo.Name}";
        }
    }
}
