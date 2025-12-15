using Controller;
using Model;

namespace Race_sim
{
    public static class Visualize
    {
        //private static Race _currentRace = Data.currentrace;

        private static int CursorX = 32;

        private static int CursorY = 32;

        private static int tempX;

        private static int tempY;

        private static int richting = 1;

        public static void Initialize()
        {
            richting = 1;

            Console.CursorVisible = false;
            Data.currentrace.DriversChanged += OnDriversChanged;
            Data.currentrace.RaceFinished += OnRaceFinished;
            ResetConsole();
            DrawTrack(Data.currentrace.Track);
            Data.currentrace.InitializeRoundCount();
            Data.currentrace.startTimer();
        }

        public static void OnDriversChanged(object? sender, DriversChangedEventArgs? e)
        {
            if (e != null)
            {
                DrawTrack(e.track);
            }
        }

        private static void ResetConsole()
        {
            tempX = 64;
            tempY = 64;
            Console.Clear();
            Console.Write($"nieuwe track= {Data.currentrace.Track.Name}");
        }

        public static void DrawTrack(Track track)
        {
            //Console.WriteLine("draw track begonnen");
            tempX = CursorX;
            tempY = CursorY;

            Console.SetCursorPosition(tempY, tempX);

            Console.ForegroundColor = ConsoleColor.Green;

            foreach (Section section in track.Sections)
            {
                DrawSection(section);
            }

            //Console.WriteLine("draw track beeindigd");
        }

        private static void DrawSection(Section section)
        {
            string[] WriteStrings = ReplacepPlaceholders(TypeToStringArray(section.SectionType, richting), Data.currentrace.GetSectionData(section).left, Data.currentrace.GetSectionData(section).right);
            int i = 0;
            foreach (string s in WriteStrings)
            {
                Console.SetCursorPosition(tempX, tempY - i);
                Console.Write(s);
                i++;
            }

            switch (section.SectionType)
            {
                case SectionTypes.LeftCorner:
                    richting = ChangeRichtingLeft(richting);
                    break;

                case SectionTypes.RightCorner:
                    richting = ChangeRichtingRight(richting);
                    break;
            }

            CursorToNextPos();
        }

        public static int ChangeRichtingLeft(int richting)
        {
            int newRichting = richting;
            if (newRichting == 1)
            {
                newRichting = 4;
            }
            else
            {
                newRichting--;
            }
            return newRichting;
        }

        public static int ChangeRichtingRight(int richting)
        {
            int newRichting = richting;
            if (newRichting == 4)
            {
                newRichting = 1;
            }
            else
            {
                newRichting++;
            }
            return newRichting;
        }

        private static void CursorToNextPos()
        {
            switch (richting)
            {
                case 4:
                    tempY -= 8;
                    break;

                case 1:
                    tempX += 8;
                    break;

                case 2:
                    tempY += 8;
                    break;

                case 3:
                    tempX -= 8;
                    break;
            }
        }

        public static string[] ReplacepPlaceholders(string[] inputStrings, IParticipant? leftDriver, IParticipant? rightDriver)
        {
            string[] returnStrings = new string[inputStrings.Length];

            string lP;
            string rP;

            if (leftDriver == null)
            {
                //Console.BackgroundColor = ConsoleColor.Black;
                lP = "   ";
            }
            else if (leftDriver.equipment.IsBroken)
            {
                //Console.BackgroundColor = ConsoleColor.White;
                lP = "X" + leftDriver.Name.First() + "X";

                //Console.BackgroundColor = ConsoleColor.Black;
            }
            else
            {
                //Console.BackgroundColor = GetConsoleColor(leftDriver.teamColors);
                lP = "-" + leftDriver.Name.First().ToString() + "-";

                //Console.BackgroundColor = ConsoleColor.Black;
            }

            if (rightDriver == null)
            {
                //Console.BackgroundColor = ConsoleColor.Black;
                rP = "   ";
            }
            else if (rightDriver.equipment.IsBroken)
            {
                //Console.BackgroundColor = ConsoleColor.White;
                rP = "X" + rightDriver.Name.First().ToString() + "X";

                //Console.BackgroundColor = ConsoleColor.Black;
            }
            else
            {
                //Console.BackgroundColor = GetConsoleColor(rightDriver.teamColors);
                rP = "-" + rightDriver.Name.First().ToString() + "-";

                //Console.BackgroundColor = ConsoleColor.Black;
            }
            for (int i = 0; i < returnStrings.Length; i++)
            {
                returnStrings[i] = inputStrings[i].Replace(" L ", lP).Replace(" R ", rP);
            }

            return returnStrings;
        }

        #region graphics

        private static string[] Hstraight = { "--------", "        ", "   L    ", "        ", "        ", "   R    ", "        ", "--------" };

        private static string[] Vstraight = { "|      |", "|      |", "|      |", "| L  R |", "|      |", "|      |", "|      |", "|      |" };

        private static string[] HFinish = { "-----XX-", "     XZ ", "  L  ZX ", "     XZ ", "     XZ ", "  R  ZX ", "     XZ ", "-----XX-" };

        //private static string[] VFinish = { "|      |", "|      |", "|      |", "|      |", "|      |", "XXZXZXZX", "XZXZXZXX", "|      |" };

        private static string[] HStartingGrid = { "--------", "    --  ", "   L |  ", "    --  ", "    --   ", "   R |  ", "    --  ", "--------" };

        //private static string[] VStartingGrid = { "|      |", "|      |", "|      |", "| L  R |", "||_||_||", "|      |", "|      |", "|      |" };

        private static string[] draai1 = { "1  \\----", "  \\    ", " \\ L   ", "\\       ", "|       ", "|       ", "|    R  ", "|      \\" };

        private static string[] draai2 = { "----/  2", "     / ", "      / ", "     L /", "       |", "       |", " R     |", "/      |" };

        private static string[] draai3 = { "\\      |", " L     |", "       |", "     R |", "       \\", "      \\ ", "     \\  ", "----\\  3" };

        private static string[] draai4 = { "|      /", "|     R ", "|       ", "| L     ", "/       ", " /      ", "  /     ", "4  /----" };

        #endregion graphics

        private static string[] TypeToStringArray(SectionTypes sectionType, int richting)
        {
            return sectionType switch
            {
                SectionTypes.Straight => (richting % 2) switch
                {
                    0 => Vstraight,
                    1 => Hstraight,
                    _ => throw new ArgumentOutOfRangeException(nameof(richting), richting, null)
                },
                SectionTypes.LeftCorner => richting switch
                {
                    1 => draai2,
                    2 => draai1,
                    3 => draai4,
                    4 => draai3,
                    _ => throw new ArgumentOutOfRangeException(nameof(richting), richting, null)
                },
                SectionTypes.RightCorner => richting switch
                {
                    1 => draai3,
                    2 => draai2,
                    3 => draai1,
                    4 => draai4,
                    _ => throw new ArgumentOutOfRangeException(nameof(richting), richting, null)
                },
                SectionTypes.StartGrid => HStartingGrid,
                SectionTypes.Finish => HFinish,
                _ => throw new ArgumentOutOfRangeException(nameof(sectionType), sectionType, null)
            };
        }

        public static void OnRaceFinished(object? sender, EventArgs? e)
        {
            Data.currentrace.TimerStop();
            ResetConsole();
            Data.currentrace.EventCleanUp();
            Data.NextRace();

            if (Data.currentrace != null)
            {
                Initialize();
            }
        }
    }
}