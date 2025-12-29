namespace EwaLearning.Modules
{

/// <summary>
/// This is the struct defining the wire so it always has an Index and Color
/// </summary>
    
    internal readonly struct Wire
    {
        public int Index { get; }
        public string Color { get; }

        public Wire(int index, string color)
        {
            Index = index;
            Color = color;
        }
    }
}
































