namespace Model
{
    public interface IParticipant
    {
        string Name { get; set; }

        int points { get; set; }

        IEquipment equipment { get; set; }

        TeamColors teamColors { get; set; }
    }

    public enum TeamColors
    {
        Red,

        Green,

        Yellow,

        Grey,

        Blue,

        Brown // added for shenanigans
    }
}