namespace Calendar
{
    enum CelebrationKind
    {
        Feast,
        Sunday,
        Feria,
        Vigil,
        Octave
    }

    /// <summary>What the Mass of the day suppresses among the other celebrations occurring with it.</summary>
    enum Exclusion
    {
        None,
        /// <summary>
        /// Feasts are not even commemorated (Easter and Pentecost Monday and Tuesday, Palm Sunday,
        /// the Ascension, the Vigil of Pentecost).
        /// </summary>
        LesserFeasts,
        /// <summary>Nothing else is mentioned (Easter, Pentecost, the Triduum, All Souls).</summary>
        All
    }

    /// <summary>One liturgical observance (feast, Sunday, feria, vigil or octave day) on a given date.</summary>
    class Celebration
    {
        public string Title { get; }
        public CelebrationKind Kind { get; }
        /// <summary>See <see cref="PrecedenceLevel"/>.</summary>
        public int Precedence { get; }
        public Rank Rank { get; }
        public Dignity Dignity { get; }
        public bool IsHolyDayOfObligation { get; }
        public Exclusion Excludes { get; }
        /// <summary>Bold note shown above the titles on weekdays, e.g. "Ember Wednesday".</summary>
        public string Label { get; }
        /// <summary>
        /// The octave this belongs to: set on its days and octave day, and on a celebration kept
        /// within it that already names it (e.g. "Sunday within the Octave of Christmas"), which then
        /// does not commemorate it. Empty otherwise.
        /// </summary>
        public string OctaveOf { get; }
        /// <summary>A day within a common octave (not its octave day): a Double of the I or II class omits it.</summary>
        public bool IsWithinCommonOctave { get; }

        private Celebration(string title, CelebrationKind kind, int precedence, Rank rank = Rank.Commemoration,
            Dignity dignity = Dignity.Other, bool isHolyDayOfObligation = false, Exclusion excludes = Exclusion.None,
            string label = "", string octaveOf = "", bool isWithinCommonOctave = false)
        {
            Title = title;
            Kind = kind;
            Precedence = precedence;
            Rank = rank;
            Dignity = dignity;
            IsHolyDayOfObligation = isHolyDayOfObligation;
            Excludes = excludes;
            Label = label;
            OctaveOf = octaveOf;
            IsWithinCommonOctave = isWithinCommonOctave;
        }

        public bool HasTitle => Title.Length > 0;

        /// <summary>An impeded Double of the I or II class is transferred; anything lower is only commemorated.</summary>
        public bool IsTransferable => Kind == CelebrationKind.Feast && Rank >= Rank.DoubleSecondClass;

        public static Celebration Feast(string title, Rank rank, Dignity dignity = Dignity.Other,
            bool holyDayOfObligation = false, int? precedence = null, Exclusion excludes = Exclusion.None, string octaveOf = "")
            => new Celebration(title, CelebrationKind.Feast, precedence ?? PrecedenceLevel.OfFeast(rank, dignity),
                rank, dignity, holyDayOfObligation, excludes, octaveOf: octaveOf);

        public static Celebration Sunday(string title, int precedence, Exclusion excludes = Exclusion.None, string octaveOf = "")
            => new Celebration(title, CelebrationKind.Sunday, precedence, excludes: excludes, octaveOf: octaveOf);

        public static Celebration Feria(string title, int precedence, Exclusion excludes = Exclusion.None, string label = "")
            => new Celebration(title, CelebrationKind.Feria, precedence, excludes: excludes, label: label);

        public static Celebration Vigil(string title, int precedence, Exclusion excludes = Exclusion.None)
            => new Celebration(title, CelebrationKind.Vigil, precedence, excludes: excludes);

        public static Celebration Octave(string title, int precedence, string octaveOf, Dignity dignity = Dignity.Other,
            Exclusion excludes = Exclusion.None, bool isWithinCommonOctave = false)
            => new Celebration(title, CelebrationKind.Octave, precedence, dignity: dignity, excludes: excludes,
                octaveOf: octaveOf, isWithinCommonOctave: isWithinCommonOctave);
    }
}
