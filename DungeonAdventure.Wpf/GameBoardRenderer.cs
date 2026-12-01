using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using DungeonAdventure.Core;

namespace DungeonAdventure.Wpf;

/// <summary>Отображает игровую модель на двумерной клеточной карте.</summary>
internal static class GameBoardRenderer
{
    // Все координаты модели переводятся в пиксели умножением на размер одной клетки.
    public const double CellSize = 30;

    // Цветовая палитра отделена от методов рисования, чтобы оформление можно было менять централизованно.
    private static readonly Brush FloorA = MakeBrush("#263A33");
    private static readonly Brush FloorB = MakeBrush("#2B433A");
    private static readonly Brush FloorLine = MakeBrush("#3E5F50");
    private static readonly Brush WallBrush = MakeBrush("#687E72");
    private static readonly Brush WallLight = MakeBrush("#B0C2B8");
    private static readonly Brush Gold = MakeBrush("#C88755");
    private static readonly Brush GoldLight = MakeBrush("#F1C49B");
    private static readonly Brush PlayerCloak = MakeBrush("#0FAE96");
    private static readonly Brush PlayerLight = MakeBrush("#B9FFF0");
    private static readonly Brush StationaryBody = MakeBrush("#BE5363");
    private static readonly Brush StationaryLight = MakeBrush("#F39AA1");
    private static readonly Brush MovingBody = MakeBrush("#CF8050");
    private static readonly Brush MovingLight = MakeBrush("#F4B17F");
    private static readonly Brush DarkInk = MakeBrush("#14201C");
    private static readonly Brush ExitClosed = MakeBrush("#6D8175");
    private static readonly Brush ExitOpen = MakeBrush("#35C49B");

    public static void Draw(Canvas canvas, DungeonGame game, int bulletX = -1, int bulletY = -1)
    {
        if (canvas == null) throw new ArgumentNullException(nameof(canvas));
        if (game == null) throw new ArgumentNullException(nameof(game));

        // Каждый кадр строится заново в порядке слоёв: карта, выходы, сокровища,
        // противники, игрок и, при необходимости, пуля поверх остальных объектов.
        canvas.Children.Clear();
        canvas.Width = game.Map.Width * CellSize;
        canvas.Height = game.Map.Height * CellSize;

        DrawMap(canvas, game);
        DrawExit(canvas, DungeonGame.Exit1X, DungeonGame.Exit1Y, game.CollectedCount == game.Treasures.Count);
        DrawExit(canvas, DungeonGame.Exit2X, DungeonGame.Exit2Y, game.CollectedCount == game.Treasures.Count);

        foreach (Treasure treasure in game.Treasures)
        {
            if (!treasure.IsCollected)
                DrawTreasure(canvas, treasure.X, treasure.Y);
        }

        foreach (Enemy enemy in game.Enemies)
        {
            if (!enemy.IsAlive)
                continue;

            if (enemy is StationaryEnemy)
                DrawStationaryEnemy(canvas, enemy.X, enemy.Y);
            else if (enemy is MovingEnemy)
                DrawMovingEnemy(canvas, enemy.X, enemy.Y);
        }

        DrawPlayer(canvas, game.Player.X, game.Player.Y);

        if (bulletX >= 0 && bulletY >= 0)
            DrawBullet(canvas, bulletX, bulletY);
    }

    private static void DrawMap(Canvas canvas, DungeonGame game)
    {
        for (int y = 0; y < game.Map.Height; y++)
        {
            for (int x = 0; x < game.Map.Width; x++)
            {
                // Координаты клетки (x, y) задают её верхний левый угол на Canvas.
                double left = x * CellSize;
                double top = y * CellSize;

                if (game.Map.IsWalkable(x, y))
                {
                    AddRectangle(canvas, left + 1, top + 1, CellSize - 2, CellSize - 2,
                        (x + y) % 2 == 0 ? FloorA : FloorB, FloorLine, 0.6);

                    // Небольшие повторяющиеся отметки делают пол менее похожим на пустую сетку.
                    if ((x * 11 + y * 7) % 31 == 0)
                        AddEllipse(canvas, left + 6, top + 7, 2.5, 2.5, MakeBrush("#57766A"));
                }
                else
                {
                    AddRectangle(canvas, left + 1, top + 1, CellSize - 2, CellSize - 2,
                        WallBrush, MakeBrush("#A9BDB2"), 0.8, 3);
                    AddRectangle(canvas, left + 4, top + 4, CellSize - 8, 2,
                        WallLight, null, 0, 1);
                    AddRectangle(canvas, left + 4, top + 8, 2, CellSize - 12,
                        MakeBrush("#4A6558"), null, 0, 1);
                }
            }
        }
    }

    private static void DrawPlayer(Canvas canvas, int x, int y)
    {
        double left = x * CellSize;
        double top = y * CellSize;

        // Бирюзовый контур и маркер над персонажем помогают отличить игрока от противников.
        AddEllipse(canvas, left + 1.5, top + 1.5, 27, 27,
            MakeBrush("#183E37"), MakeBrush("#B9FFF0"), 2.0);
        AddPath(canvas, left + 8, top + 0,
            "M 12,0 L 18,8 L 12,6 L 6,8 Z",
            MakeBrush("#E3FFF8"), MakeBrush("#25D6B1"), 0.8);
        AddEllipse(canvas, left + 5, top + 24, 20, 4, MakeBrush("#0D1512"));
        AddPath(canvas, left + 3, top + 7,
            "M 13,27 C 4,25 3,17 6,11 C 8,7 18,6 22,11 C 27,18 23,25 13,27 Z",
            PlayerCloak, MakeBrush("#D8FFF5"), 1.5);
        AddEllipse(canvas, left + 9, top + 5, 12, 12, PlayerLight, MakeBrush("#F2FFFC"), 1.0);
        AddRectangle(canvas, left + 10, top + 3, 10, 4, MakeBrush("#E6FFF7"), MakeBrush("#168E7B"), 0.7, 2);
        AddEllipse(canvas, left + 12, top + 10, 1.6, 1.6, DarkInk);
        AddEllipse(canvas, left + 17, top + 10, 1.6, 1.6, DarkInk);
        AddRectangle(canvas, left + 23, top + 16, 3, 8, MakeBrush("#B8FFF0"), null, 0, 1);
    }

    private static void DrawStationaryEnemy(Canvas canvas, int x, int y)
    {
        double left = x * CellSize;
        double top = y * CellSize;

        AddEllipse(canvas, left + 4, top + 23, 22, 5, MakeBrush("#0D1512"));
        AddRectangle(canvas, left + 5, top + 10, 20, 15, StationaryBody, MakeBrush("#F39AA1"), 1.1, 4);
        AddEllipse(canvas, left + 8, top + 3, 14, 14, StationaryLight, MakeBrush("#FFD0B6"), 0.8);
        AddRectangle(canvas, left + 7, top + 7, 16, 4, StationaryBody, null, 0, 1);
        AddEllipse(canvas, left + 10, top + 9, 2, 2, DarkInk);
        AddEllipse(canvas, left + 18, top + 9, 2, 2, DarkInk);
        AddRectangle(canvas, left + 10, top + 19, 3, 3, MakeBrush("#FFE0C3"), null, 0, 1);
        AddRectangle(canvas, left + 18, top + 19, 3, 3, MakeBrush("#FFE0C3"), null, 0, 1);
    }

    private static void DrawMovingEnemy(Canvas canvas, int x, int y)
    {
        double left = x * CellSize;
        double top = y * CellSize;

        AddEllipse(canvas, left + 4, top + 24, 21, 4, MakeBrush("#0D1512"));
        AddPath(canvas, left + 3, top + 7,
            "M 4,17 C 2,10 6,4 13,4 C 21,4 24,10 22,17 C 19,24 8,24 4,17 Z",
            MovingBody, MakeBrush("#E2A06A"), 0.9);
        AddEllipse(canvas, left + 10, top + 5, 11, 11, MovingLight, MakeBrush("#FFE0AE"), 0.7);
        AddEllipse(canvas, left + 13, top + 9, 2, 2, DarkInk);
        AddEllipse(canvas, left + 18, top + 9, 2, 2, DarkInk);
        AddPath(canvas, left + 20, top + 14,
            "M 0,0 C 5,2 7,7 4,11 L 0,8 Z", MovingBody, null, 0);
        AddRectangle(canvas, left + 9, top + 23, 3, 4, MovingLight, null, 0, 1);
        AddRectangle(canvas, left + 18, top + 23, 3, 4, MovingLight, null, 0, 1);
    }

    private static void DrawTreasure(Canvas canvas, int x, int y)
    {
        double left = x * CellSize;
        double top = y * CellSize;

        AddEllipse(canvas, left + 5, top + 23, 20, 4, MakeBrush("#0D1512"));
        AddRectangle(canvas, left + 5, top + 13, 20, 12, MakeBrush("#845533"), MakeBrush("#E4B47B"), 1, 3);
        AddRectangle(canvas, left + 5, top + 9, 20, 8, MakeBrush("#B87845"), MakeBrush("#FFE09B"), 1, 4);
        AddRectangle(canvas, left + 13, top + 10, 4, 14, Gold, MakeBrush("#774D32"), 0.7, 1);
        AddRectangle(canvas, left + 13, top + 17, 4, 5, GoldLight, MakeBrush("#99613B"), 0.6, 1);
    }

    private static void DrawExit(Canvas canvas, int x, int y, bool isOpen)
    {
        double left = x * CellSize;
        double top = y * CellSize;
        Brush color = isOpen ? ExitOpen : ExitClosed;
        Brush edge = isOpen ? MakeBrush("#B8FFE6") : MakeBrush("#C7DCD1");

        AddRectangle(canvas, left + 5, top + 4, 20, 24, MakeBrush("#192720"), color, 1.2, 5);
        AddPath(canvas, left + 8, top + 7,
            "M 0,20 L 0,9 C 0,2 5,0 9,0 C 14,0 18,3 18,9 L 18,20 Z",
            isOpen ? MakeBrush("#245A47") : MakeBrush("#3A574A"), edge, 1.1);
        AddRectangle(canvas, left + 11, top + 16, 8, 9,
            isOpen ? MakeBrush("#35C49B") : MakeBrush("#527365"), null, 0, 1);
        AddEllipse(canvas, left + 17, top + 19, 1.8, 1.8, GoldLight);
    }

    private static void DrawBullet(Canvas canvas, int x, int y)
    {
        double left = x * CellSize;
        double top = y * CellSize;
        AddEllipse(canvas, left + 4, top + 4, 22, 22, MakeBrush("#8BFFE04B"));
        AddEllipse(canvas, left + 10, top + 10, 10, 10, GoldLight, Gold, 1.2);
    }

    // Вспомогательные методы создают декоративные фигуры и размещают их на Canvas.
    // Они не перехватывают мышь: пользовательский ввод обрабатывают кнопки окна.
    private static Rectangle AddRectangle(Canvas canvas, double left, double top, double width, double height,
        Brush fill, Brush stroke = null, double strokeThickness = 0, double radius = 0)
    {
        Shape shape;
        if (radius > 0)
        {
            Border border = new Border
            {
                Width = width,
                Height = height,
                Background = fill,
                BorderBrush = stroke,
                BorderThickness = new Thickness(strokeThickness),
                CornerRadius = new CornerRadius(radius),
                IsHitTestVisible = false
            };
            Place(canvas, border, left, top);
            return null;
        }

        Rectangle rectangle = new Rectangle
        {
            Width = width,
            Height = height,
            Fill = fill,
            Stroke = stroke,
            StrokeThickness = strokeThickness,
            IsHitTestVisible = false
        };
        shape = rectangle;
        Place(canvas, shape, left, top);
        return rectangle;
    }

    private static void AddEllipse(Canvas canvas, double left, double top, double width, double height,
        Brush fill, Brush stroke = null, double strokeThickness = 0)
    {
        Ellipse ellipse = new Ellipse
        {
            Width = width,
            Height = height,
            Fill = fill,
            Stroke = stroke,
            StrokeThickness = strokeThickness,
            IsHitTestVisible = false
        };
        Place(canvas, ellipse, left, top);
    }

    private static void AddPath(Canvas canvas, double left, double top, string geometry,
        Brush fill, Brush stroke = null, double strokeThickness = 0)
    {
        Path path = new Path
        {
            Data = Geometry.Parse(geometry),
            Fill = fill,
            Stroke = stroke,
            StrokeThickness = strokeThickness,
            Stretch = Stretch.Fill,
            Width = 24,
            Height = 24,
            IsHitTestVisible = false
        };
        Place(canvas, path, left, top);
    }

    private static void Place(Canvas canvas, UIElement element, double left, double top)
    {
        Canvas.SetLeft(element, left);
        Canvas.SetTop(element, top);
        canvas.Children.Add(element);
    }

    private static Brush MakeBrush(string color)
    {
        SolidColorBrush brush = (SolidColorBrush)new BrushConverter().ConvertFromString(color);
        brush.Freeze();
        return brush;
    }
}