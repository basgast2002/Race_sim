using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Media.Imaging;
using Controller;
using Model;
using Point = System.Drawing.Point;

namespace WPF_Edition
{
    public class WPFVisualize
    {
        public static string output = "null";

        private static int UniX, UniY, minX, minY = 4;

        // private static int Direction = 1;
        private static int xL, yL, xR, yR;

        private static Bitmap SetBitmapSize(int x, int y)
        {
            Bitmap result = new Bitmap(x, y);
            return result;
        }

        public static void CalculateBitmapXY(Track track)
        {
            // Every section = 160 X 160 pixels

            int _direction = 1;
            int x, y, maxX, maxY;
            x = y = 4;
            minX = minY = maxX = maxY = 0;
            LinkedList<Section> Sections = track.Sections;
            foreach (Section section in Sections)
            {
                switch (_direction)
                {
                    case 0:
                        y--;
                        break;

                    case 1:
                        x++;
                        break;

                    case 2:
                        y++;
                        break;

                    case 3:
                        x--;
                        break;
                }
                if (maxX < x)
                {
                    maxX = x;
                }
                else if (minX > x)
                {
                    minX = x;
                }

                if (maxY < y)
                {
                    maxY = y;
                }
                else if (minY > y)
                {
                    minY = y;
                }
                UniX = maxX - minX + 1;
                UniY = maxY - minY + 1;

                if (section.SectionType.Equals(SectionTypes.RightCorner))
                {
                    _direction++;
                    if (_direction > 4)
                    {
                        _direction = 1;
                    }
                }

                if (section.SectionType.Equals(SectionTypes.LeftCorner))
                {
                    _direction--;
                    if (_direction < 1)
                    {
                        _direction = 4;
                    }
                }
            }
        }

        public static BitmapSource DrawRace(Track track)
        {
            if (track != null)
            {
                CalculateBitmapXY(track);
                Bitmap voidmap = AssetHandler.NewVoidMap(UniX * 160, UniY * 160);
                Bitmap TrackMap = WPFDrawTrack(voidmap, track);
                Bitmap filledTrack = PopulateTrack(TrackMap, track);
                return AssetHandler.CreateBitmapSourceFromGdiBitmap(filledTrack);
            }

            Bitmap fin = AssetHandler.NewVoidMap(UniX * 160, UniY * 160);
            return AssetHandler.CreateBitmapSourceFromGdiBitmap(fin);
        }

        private static Bitmap WPFDrawTrack(Bitmap bitmap, Track track)
        {
            int currentX, currentY;
            currentX = 2;
            currentY = 3;
            int _direction = 1;
            Graphics g = Graphics.FromImage(bitmap);
            foreach (Section section in track.Sections)
            {
                //g.DrawImage(AssetHandler.GetBitmapFromPNG(Grass), new Point(currentX * 160, currentY * 160));
                switch (section.SectionType)
                {
                    case SectionTypes.StartGrid:
                        Bitmap startGrid = new Bitmap(AssetHandler.GetBitmapFromPNG(Start_Grid));
                        g.DrawImage(startGrid, new Point(currentX * 160, currentY * 160));
                        break;

                    case SectionTypes.Finish:
                        Bitmap finish = new Bitmap(AssetHandler.GetBitmapFromPNG(Finish));
                        g.DrawImage(finish, new Point(currentX * 160, currentY * 160));
                        break;

                    case SectionTypes.LeftCorner:
                        Bitmap leftCorner;
                        if (_direction == 1)
                        {
                            leftCorner = new Bitmap(AssetHandler.GetBitmapFromPNG(Corner2));
                        }
                        else if (_direction == 2)
                        {
                            leftCorner = new Bitmap(AssetHandler.GetBitmapFromPNG(Corner3));
                        }
                        else if (_direction == 3)
                        {
                            leftCorner = new Bitmap(AssetHandler.GetBitmapFromPNG(Corner4));
                        }
                        else
                        {
                            leftCorner = new Bitmap(AssetHandler.GetBitmapFromPNG(Corner1));
                        }
                        g.DrawImage(leftCorner, new Point(currentX * 160, currentY * 160));
                        _direction = (_direction < 1) ? 3 : _direction -= 1;
                        break;

                    case SectionTypes.RightCorner:
                        Bitmap rightCorner;
                        if (_direction == 1)
                        {
                            rightCorner = new Bitmap(AssetHandler.GetBitmapFromPNG(Corner1));
                        }
                        else if (_direction == 2)
                        {
                            rightCorner = new Bitmap(AssetHandler.GetBitmapFromPNG(Corner2));
                        }
                        else if (_direction == 3)
                        {
                            rightCorner = new Bitmap(AssetHandler.GetBitmapFromPNG(Corner3));
                        }
                        else
                        {
                            rightCorner = new Bitmap(AssetHandler.GetBitmapFromPNG(Corner4));
                        }
                        g.DrawImage(rightCorner, new Point(currentX * 160, currentY * 160));
                        _direction = (_direction > 2) ? 0 : _direction += 1;
                        break;

                    case SectionTypes.Straight:
                        if (_direction == 2 || _direction == 0)
                        {
                            Bitmap straight = new Bitmap(AssetHandler.GetBitmapFromPNG(VStraight));
                            g.DrawImage(straight, new Point(currentX * 160, currentY * 160));
                        }
                        else
                        {
                            Bitmap straight = new Bitmap(AssetHandler.GetBitmapFromPNG(Straight));
                            g.DrawImage(straight, new Point(currentX * 160, currentY * 160));
                        }

                        break;
                }
                switch (_direction)
                {
                    case 0:
                        currentY--;
                        break;

                    case 1:
                        currentX++;
                        break;

                    case 2:
                        currentY++;
                        break;

                    case 3:
                        currentX--;
                        break;
                }
            }

            return bitmap;
        }

        public static Bitmap PopulateTrack(Bitmap bitmap, Track track)
        {
            int currentX, currentY;
            currentX = 2;
            currentY = 3;
            int _Direction = 1;

            xL = yL = xR = yR = 0;

            Graphics g = Graphics.FromImage(bitmap);
            foreach (Section section in track.Sections)
            {
                DirectMargin(ref xL, ref yL, ref xR, ref yR, _Direction);
                switch (section.SectionType)
                {
                    case SectionTypes.StartGrid:
                    case SectionTypes.Finish:
                    case SectionTypes.Straight:
                        GetFroggeh(bitmap, section, currentX, currentY, _Direction);
                        SetXYtoDirection(_Direction, ref currentX, ref currentY);
                        break;

                    case SectionTypes.LeftCorner:
                        _Direction--;
                        if (_Direction < 0)
                        {
                            _Direction = 3;
                        }

                        GetFroggeh(bitmap, section, currentX, currentY, _Direction);
                        SetXYtoDirection(_Direction, ref currentX, ref currentY);
                        break;

                    case SectionTypes.RightCorner:

                        _Direction++;
                        if (_Direction > 3)
                        {
                            _Direction = 0;
                        }

                        GetFroggeh(bitmap, section, currentX, currentY, _Direction);
                        SetXYtoDirection(_Direction, ref currentX, ref currentY);
                        break;
                }
            }

            return bitmap;
        }

        private static void SetXYtoDirection(int Dir, ref int x, ref int y)
        {
            switch (Dir)
            {
                case 0:
                    y--;
                    break;

                case 1:
                    x++;
                    break;

                case 2:
                    y++;
                    break;

                case 3:
                    x--;
                    break;
            }
        }

        private static Bitmap GetFroggeh(Bitmap bitmap, Section section, int x, int y, int Direct)
        {
            Graphics g = Graphics.FromImage(bitmap);
            SectionData sectionData = Data.currentrace.GetSectionData(section);

            if (!(Data.currentrace is null))
            {
                if (sectionData.left != null)
                {
                    String FroggehCollor = GetFroggehColor(sectionData.left.teamColors, sectionData.left.equipment.IsBroken);
                    Bitmap Froggeh = GetFlipped(FroggehCollor, Direct);
                    g.DrawImage(Froggeh, new Point(x * 160 + xL, y * 160));
                }

                if (sectionData.right != null)
                {
                    String FroggehCollor = GetFroggehColor(sectionData.right.teamColors, sectionData.right.equipment.IsBroken);
                    Bitmap Froggeh = GetFlipped(FroggehCollor, Direct);
                    g.DrawImage(Froggeh, new Point(x * 160 + xR, y * 160 + yR));
                }
                if (sectionData.left is null)
                {
                    g.DrawImage(AssetHandler.GetBitmapFromPNG(LillyNULL), new Point(x * 160 + xL, y * 160 + yL));
                }
                if (sectionData.right is null)
                {
                    g.DrawImage(AssetHandler.GetBitmapFromPNG(LillyNULL), new Point(x * 160 + xR, y * 160 + yR));
                }

                return bitmap;
            }
            else
            {
                return new Bitmap(200, 200);
            }
        }

        public static Bitmap GetFlipped(String s, int _Direction)
        {
            int r = new Random().Next(0, 1);
            Bitmap result = new Bitmap(1, 1);
            if (s != null)
            {
                switch (_Direction)
                {
                    case 0:

                        if (r == 0)
                        {
                            result = AssetHandler.GetBitmapFromPNG(s);
                        }
                        else if (r == 1)
                        {
                            result = AssetHandler.GetBitmapFromPNG(s + "_Flipped");
                        }
                        break;

                    case 1:
                        result = AssetHandler.GetBitmapFromPNG(s + "_Flipped");
                        break;

                    case 2:

                        if (r == 0)
                        {
                            result = AssetHandler.GetBitmapFromPNG(s);
                            break;
                        }
                        else
                        {
                            result = AssetHandler.GetBitmapFromPNG(s + "_Flipped.png");
                            break;
                        }

                    case 3:
                        result = AssetHandler.GetBitmapFromPNG(s);
                        break;

                    default:
                        result = AssetHandler.GetBitmapFromPNG(s);
                        break;
                }
            }
            else
            {
                result = AssetHandler.GetBitmapFromPNG(LillyNULL);
            }
            return result;
        }

        public static void DirectMargin(ref int xL, ref int yL, ref int xR, ref int yR, int direct)
        {
            switch (direct)
            {
                case 0:
                    xL = 15;
                    yL = 40;
                    xR = 75;
                    yR = 40;
                    break;

                case 1:
                    xL = 50;
                    yL = 20;
                    xR = 50;
                    yR = 80;
                    break;

                case 2:
                    xL = 15;
                    yL = 40;
                    xR = 75;
                    yR = 40;
                    break;

                case 3:
                    xL = 40;
                    yL = 15;
                    xR = 40;
                    yR = 75;
                    break;
            }
        }

        private static string GetFroggehColor(TeamColors teamColor, bool brokenStatus)
        {
            return teamColor switch
            {
                TeamColors.Red => brokenStatus ? red_Broken : red,
                TeamColors.Green => brokenStatus ? green_Broken : green,
                TeamColors.Yellow => brokenStatus ? yellow_Broken : yellow,
                TeamColors.Grey => brokenStatus ? grey_Broken : grey,
                TeamColors.Blue => brokenStatus ? blue_Broken : blue,
                TeamColors.Brown => brokenStatus ? brown_Broken : brown,
                _ => throw new NotImplementedException(),
            };
        }

        #region graphicspathways

        // Find a sensible assets root by walking up from the running folder.
        private static readonly string AssetsRoot = FindAssetsRoot();

        private static string GetAssetPath(params string[] parts)
            => Path.Combine(new[] { AssetsRoot }.Concat(parts).ToArray());

        private static string FindAssetsRoot()
        {
            try
            {
                DirectoryInfo dir = new DirectoryInfo(AppContext.BaseDirectory);
                while (dir != null)
                {
                    // check for folders we expect in the repository layout
                    bool hasTrack = Directory.Exists(Path.Combine(dir.FullName, "Track"));
                    bool hasFrogs = Directory.Exists(Path.Combine(dir.FullName, "Frogs"));
                    if (hasTrack || hasFrogs)
                        return dir.FullName;

                    dir = dir.Parent;
                }
            }
            catch
            {
                // swallow and fallback
            }

            // fallback to base directory so we at least have a consistent base
            return AppContext.BaseDirectory;
        }

        private static readonly string Start_Grid = GetAssetPath("Track", "Start_Grid");

        private static readonly string Finish = GetAssetPath("Track", "Finish");

        private static readonly string Corner1 = GetAssetPath("Track", "Turn_1");

        private static readonly string Corner2 = GetAssetPath("Track", "turn_2");

        private static readonly string Corner3 = GetAssetPath("Track", "Turn_3");

        private static readonly string Corner4 = GetAssetPath("Track", "Turn_4");

        private static readonly string Straight = GetAssetPath("Track", "Track_straight");

        private static readonly string VStraight = GetAssetPath("Track", "Straight_down");

        private static readonly string yellow = GetAssetPath("Frogs", "froggeh", "Yelloh_Froggeh");

        private static readonly string red = GetAssetPath("Frogs", "froggeh", "Red_Froggeh");

        private static readonly string blue = GetAssetPath("Frogs", "froggeh", "Bluu_froggeh");

        private static readonly string green = GetAssetPath("Frogs", "froggeh", "Grun_Froggeh");

        private static readonly string grey = GetAssetPath("Frogs", "froggeh", "Gray_Froggeh");

        private static readonly string brown = GetAssetPath("Frogs", "froggeh", "Bruwn_Froggeh");

        private static readonly string yellow_Broken = GetAssetPath("Frogs", "BrokenFroggeh", "Yelloh_Froggeh");

        private static readonly string red_Broken = GetAssetPath("Frogs", "BrokenFroggeh", "Red_Froggeh");

        private static readonly string blue_Broken = GetAssetPath("Frogs", "BrokenFroggeh", "Bluu_froggeh");

        private static readonly string green_Broken = GetAssetPath("Frogs", "BrokenFroggeh", "Grun_Froggeh");

        private static readonly string grey_Broken = GetAssetPath("Frogs", "BrokenFroggeh", "Gray_Froggeh");

        private static readonly string brown_Broken = GetAssetPath("Frogs", "BrokenFroggeh", "Bruwn_Froggeh");

        private static readonly string LillyNULL = GetAssetPath("Frogs", "froggeh", "Lily_NULL");

        #endregion graphicspathways
    }
}