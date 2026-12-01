using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Win32;
using DungeonAdventure.Core;

namespace DungeonAdventure.Wpf;

public partial class MainWindow : Window
{
    private readonly IGameStorage _storage = new JsonGameStorage();
    private DungeonGame _game;
    private string _currentSavePath;
    private int _lastSavedTurnCount;
    private string _message = "Игра началась. Найдите пять сокровищ и доберитесь до выхода.";
    private bool _isAnimating;
    private bool _allowClose;

    public MainWindow()
    {
        InitializeComponent();
        FitWindowToWorkArea();
    }

    // Подбирает размер окна по доступной области рабочего стола,
    // чтобы заголовок и системные кнопки окна всегда оставались видимыми.
    private void FitWindowToWorkArea()
    {
        Rect workArea = SystemParameters.WorkArea;
        double targetWidth = Math.Min(1280, workArea.Width * 0.94);
        double targetHeight = Math.Min(860, workArea.Height * 0.95);

        MinWidth = Math.Min(960, targetWidth);
        MinHeight = Math.Min(600, targetHeight);
        MaxWidth = workArea.Width;
        MaxHeight = workArea.Height;
        Width = targetWidth;
        Height = targetHeight;
        Left = workArea.Left + (workArea.Width - Width) / 2;
        Top = workArea.Top + (workArea.Height - Height) / 2;
    }

    private void NewGame_Click(object sender, RoutedEventArgs e)
    {
        StartNewGame();
    }

    private void StartNewGame()
    {
        _game = new DungeonGame();
        _currentSavePath = null;
        _lastSavedTurnCount = 0;
        _message = "Игра началась. Соберите пять сокровищ и найдите один из двух выходов.";
        ShowGamePanel();
        RenderGame();
    }

    private void LoadGame_Click(object sender, RoutedEventArgs e)
    {
        OpenFileDialog dialog = new OpenFileDialog
        {
            Title = "Загрузить сохранённую игру",
            Filter = "Файлы сохранения (*.json)|*.json|Все файлы (*.*)|*.*",
            DefaultExt = ".json",
            CheckFileExists = true,
            Multiselect = false
        };

        if (dialog.ShowDialog(this) != true)
            return;

        try
        {
            // Сначала восстанавливаем игру во временный объект и только после проверки
            // заменяем им текущую сессию.
            GameSnapshot snapshot = _storage.Load(dialog.FileName);
            DungeonGame restoredGame = DungeonGame.Restore(snapshot);

            _game = restoredGame;
            _currentSavePath = dialog.FileName;
            _lastSavedTurnCount = _game.TurnCount;
            _message = "Сохранение загружено. Игра продолжается.";
            ShowGamePanel();
            RenderGame();
        }
        catch (Exception ex) when (IsStorageException(ex))
        {
            MessageBox.Show(this,
                "Не удалось загрузить сохранение. Текущая игра не была изменена.\n\n" + ex.Message,
                "Ошибка загрузки", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void Exit_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void ShowGamePanel()
    {
        MenuPanel.Visibility = Visibility.Collapsed;
        GamePanel.Visibility = Visibility.Visible;
        PauseLayer.Visibility = Visibility.Collapsed;
        EndLayer.Visibility = Visibility.Collapsed;
        Focus();
    }

    // Сбрасывает состояние текущей сессии и возвращает пользователя на главный экран.
    private void ShowMainMenu()
    {
        _game = null;
        _currentSavePath = null;
        _lastSavedTurnCount = 0;
        _isAnimating = false;
        PauseLayer.Visibility = Visibility.Collapsed;
        EndLayer.Visibility = Visibility.Collapsed;
        GamePanel.Visibility = Visibility.Collapsed;
        MenuPanel.Visibility = Visibility.Visible;
        Focus();
    }

    // Переносит актуальные данные модели в визуальные элементы окна.
    // Координаты пули передаются только на время анимации выстрела.
    private void RenderGame(int bulletX = -1, int bulletY = -1)
    {
        if (_game == null)
            return;

        GameBoardRenderer.Draw(BoardCanvas, _game, bulletX, bulletY);
        HealthValue.Text = $"{_game.Player.Health} / {_game.Player.MaxHealth}";
        HealthBar.Value = _game.Player.Health;
        AmmoValue.Text = _game.Ammunition.ToString("00");
        TreasureValue.Text = $"{_game.CollectedCount} / {_game.Treasures.Count}";
        TurnValue.Text = _game.TurnCount.ToString();
        DirectionValue.Text = DirectionLabel(_game.DirectionX, _game.DirectionY);
        CoordinatesText.Text = $"X: {_game.Player.X:00}   Y: {_game.Player.Y:00}";
        ExitValue.Text = _game.CollectedCount == _game.Treasures.Count
            ? "ОТКРЫТЫ · МОЖНО ИДТИ К ВЫХОДУ"
            : $"ЗАКРЫТЫ · ОСТАЛОСЬ СОКРОВИЩ: {_game.Treasures.Count - _game.CollectedCount}";
        ExitValue.Foreground = _game.CollectedCount == _game.Treasures.Count
            ? System.Windows.Media.Brushes.LightGreen
            : (System.Windows.Media.Brush)new System.Windows.Media.BrushConverter().ConvertFrom("#45D2AE");
        MessageValue.Text = _message;
        if (_game.IsWon || _game.IsLost)
            ShowEndPanel();
    }

    private static string DirectionLabel(int dx, int dy)
    {
        if (dx == 0 && dy == -1) return "↑ ВВЕРХ";
        if (dx == 0 && dy == 1) return "↓ ВНИЗ";
        if (dx == -1 && dy == 0) return "← ВЛЕВО";
        return "→ ВПРАВО";
    }

    private void ShowEndPanel()
    {
        PauseLayer.Visibility = Visibility.Collapsed;
        EndKicker.Text = "ИТОГ ИГРЫ";
        EndTitle.Text = _game.IsWon ? "ПОБЕДА!" : "ПОРАЖЕНИЕ";
        EndTitle.Foreground = _game.IsWon
            ? (System.Windows.Media.Brush)new System.Windows.Media.BrushConverter().ConvertFrom("#45D2AE")
            : (System.Windows.Media.Brush)new System.Windows.Media.BrushConverter().ConvertFrom("#ED7C86");
        EndBody.Text = _game.IsWon
            ? $"Вы собрали все сокровища и достигли выхода.\nКоличество ходов: {_game.TurnCount}."
            : $"Здоровье игрока опустилось до нуля. Игра окончена.\nКоличество ходов: {_game.TurnCount}. Собрано сокровищ: {_game.CollectedCount} из {_game.Treasures.Count}.";
        EndLayer.Visibility = Visibility.Visible;
    }

    private void Move(int dx, int dy)
    {
        if (_game == null || _isAnimating || _game.IsWon || _game.IsLost)
            return;

        int previousTurnCount = _game.TurnCount;
        _message = _game.MovePlayer(dx, dy);
        // Недопустимое перемещение не расходует ход, но сообщение показывается.
        if (_game.TurnCount == previousTurnCount)
        {
            RenderGame();
            return;
        }

        RenderGame();
    }

    // Анимация выполняется до вызова Shoot(), поэтому состояние модели меняется после показа полёта пули.
    private async Task ShootAsync()
    {
        if (_game == null || _isAnimating || _game.IsWon || _game.IsLost)
            return;

        if (_game.Ammunition <= 0)
        {
            _message = _game.Shoot();
            RenderGame();
            return;
        }

        int distance = _game.GetShotDistance();
        int directionX = _game.DirectionX;
        int directionY = _game.DirectionY;
        _isAnimating = true;
        GamePanel.IsEnabled = false;

        try
        {
            // Сначала показывается полёт пули; игровая модель меняется после анимации.
            for (int step = 1; step <= distance; step++)
            {
                int bulletX = _game.PlayerX + directionX * step;
                int bulletY = _game.PlayerY + directionY * step;
                RenderGame(bulletX, bulletY);
                await Task.Delay(55);
            }
        }
        finally
        {
            _isAnimating = false;
            GamePanel.IsEnabled = true;
        }

        if (_game == null)
            return;

        _message = _game.Shoot();
        RenderGame();
        Focus();
    }

    private void MoveButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.Tag is not string coordinates)
            return;

        string[] parts = coordinates.Split(',');
        if (parts.Length == 2 && int.TryParse(parts[0], out int dx) && int.TryParse(parts[1], out int dy))
            Move(dx, dy);
    }

    private async void ShootButton_Click(object sender, RoutedEventArgs e)
    {
        await ShootAsync();
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        SaveCurrentGame();
    }

    private void SaveAndMenu_Click(object sender, RoutedEventArgs e)
    {
        if (SaveCurrentGame())
            ShowMainMenu();
    }

    // Проверяет, можно ли сохранять игру, при необходимости запрашивает путь и записывает состояние.
    private bool SaveCurrentGame()
    {
        if (_game == null)
            return false;

        if (_game.TurnCount < 1)
        {
            _message = "Сохранение станет доступно после первого допустимого хода.";
            RenderGame();
            return false;
        }

        // При первом сохранении пользователь выбирает файл; последующие сохранения идут по тому же пути.
        string path = _currentSavePath;
        if (string.IsNullOrWhiteSpace(path))
        {
            SaveFileDialog dialog = new SaveFileDialog
            {
                Title = "Сохранить состояние игры",
                Filter = "Файлы сохранения (*.json)|*.json|Все файлы (*.*)|*.*",
                DefaultExt = ".json",
                AddExtension = true,
                FileName = "dungeon_save.json",
                OverwritePrompt = true
            };

            if (dialog.ShowDialog(this) != true)
                return false;

            path = dialog.FileName;
        }

        try
        {
            _storage.Save(path, _game.CaptureState());
            _currentSavePath = path;
            _lastSavedTurnCount = _game.TurnCount;
            _message = "Игра сохранена: " + Path.GetFileName(path);
            RenderGame();
            return true;
        }
        catch (Exception ex) when (IsStorageException(ex))
        {
            MessageBox.Show(this, "Не удалось сохранить игру. Текущий файл не был заменён.\n\n" + ex.Message,
                "Ошибка сохранения", MessageBoxButton.OK, MessageBoxImage.Warning);
            _message = "Ошибка сохранения. Проверьте доступ к выбранной папке.";
            RenderGame();
            return false;
        }
    }

    private void MenuWithoutSave_Click(object sender, RoutedEventArgs e)
    {
        if (_game == null)
            return;

        if (HasUnsavedChanges())
        {
            MessageBoxResult answer = MessageBox.Show(this,
                "После последнего сохранения были сделаны ходы. Вернуться в меню и потерять этот прогресс?",
                "Несохранённый прогресс", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (answer != MessageBoxResult.Yes)
                return;
        }

        ShowMainMenu();
    }

    // Прогресс считается несохранённым, если после последней записи был выполнен хотя бы один ход.
    private bool HasUnsavedChanges()
    {
        return _game != null && _game.TurnCount > _lastSavedTurnCount;
    }

    private void Resume_Click(object sender, RoutedEventArgs e)
    {
        PauseLayer.Visibility = Visibility.Collapsed;
        Focus();
    }

    private void EndToMenu_Click(object sender, RoutedEventArgs e)
    {
        ShowMainMenu();
    }

    // Клавиатура и экранные кнопки используют одни и те же методы перемещения и выстрела.
    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (_game == null)
            return;

        if (e.Key == Key.Escape)
        {
            if (EndLayer.Visibility == Visibility.Visible)
            {
                ShowMainMenu();
            }
            else if (PauseLayer.Visibility == Visibility.Visible)
            {
                PauseLayer.Visibility = Visibility.Collapsed;
            }
            else if (!_isAnimating && !_game.IsWon && !_game.IsLost)
            {
                PauseLayer.Visibility = Visibility.Visible;
            }
            e.Handled = true;
            return;
        }

        if (_isAnimating || PauseLayer.Visibility == Visibility.Visible || EndLayer.Visibility == Visibility.Visible)
            return;

        if (e.Key == Key.S && Keyboard.Modifiers.HasFlag(ModifierKeys.Control))
        {
            SaveCurrentGame();
            e.Handled = true;
            return;
        }

        switch (e.Key)
        {
            case Key.W:
            case Key.Up:
                Move(0, -1);
                e.Handled = true;
                break;
            case Key.S:
            case Key.Down:
                Move(0, 1);
                e.Handled = true;
                break;
            case Key.A:
            case Key.Left:
                Move(-1, 0);
                e.Handled = true;
                break;
            case Key.D:
            case Key.Right:
                Move(1, 0);
                e.Handled = true;
                break;
            case Key.F:
                _ = ShootFromKeyboardAsync();
                e.Handled = true;
                break;
        }

    }

    private async Task ShootFromKeyboardAsync()
    {
        await ShootAsync();
    }

    // Перед закрытием проверяем несохранённый прогресс и даём пользователю выбрать действие.
    private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
    {
        if (_allowClose)
            return;

        if (_isAnimating)
        {
            e.Cancel = true;
            _message = "Дождитесь завершения выстрела.";
            return;
        }

        if (!HasUnsavedChanges())
            return;

        e.Cancel = true;
        MessageBoxResult answer = MessageBox.Show(this,
            "В игре есть несохранённый прогресс.\n\nДа — сохранить и выйти.\nНет — выйти без сохранения.\nОтмена — продолжить игру.",
            "Выход из DungeonGame", MessageBoxButton.YesNoCancel, MessageBoxImage.Warning);

        if (answer == MessageBoxResult.Yes)
        {
            if (SaveCurrentGame())
            {
                _allowClose = true;
                Close();
            }
        }
        else if (answer == MessageBoxResult.No)
        {
            _allowClose = true;
            Close();
        }
    }

    private static bool IsStorageException(Exception ex)
    {
        return ex is IOException || ex is UnauthorizedAccessException || ex is JsonException ||
               ex is ArgumentException || ex is InvalidOperationException;
    }
}