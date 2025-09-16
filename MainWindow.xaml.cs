using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MyFirstDev;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private readonly Dictionary<gridvalue, ImageSource> gridValToImage = new()
    {
        { gridvalue.empty, Images.Empty },
        { gridvalue.snake, Images.Body },
        { gridvalue.food, Images.Food }
    };
    private readonly Dictionary<directions, int> dirTORotation = new()
    {
        {directions.up,0 },
        {directions.right,90 },
        {directions.down,180 },
        {directions.left,270 }
    };
    private readonly int rows = 15, cols = 15;
    private readonly Image[,] gridImages;
    private GameState gameState;
    private bool gameRunning;
    public MainWindow()
    {
        InitializeComponent();
        gridImages = SetupGrid();
        gameState = new GameState(rows, cols);
    }
    private async Task RunGame()
    {
        Draw();
        await ShowCountDown();
        Overlay.Visibility = Visibility.Hidden;
        await GameLoop();
        await ShowGameOver();
        gameState = new GameState(rows, cols);
    }
    private async void Window_PreviewKeyDown(object sender, KeyboardEventArgs e)
    {
        if (Overlay.Visibility == Visibility.Visible)
        {
            e.Handled = true;
        }
        if (!gameRunning)
        {
            gameRunning = true;
            await RunGame();
            gameRunning = false;
        }
    }
    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
        if (gameState.GameOver)
        {
            return;
        }
        switch (e.Key)
        {
            case Key.Left:
                gameState.ChangeDirection(directions.left);
                break;
            case Key.Right:
                gameState.ChangeDirection(directions.right);
                break;
            case Key.Up:
                gameState.ChangeDirection(directions.up);
                break;
            case Key.Down:
                gameState.ChangeDirection(directions.down);
                break;
        }
    }
    private async Task GameLoop()
    {
        while (!gameState.GameOver)
        {
            await Task.Delay(100);
            gameState.Move();
            Draw();
        }
    }
    private Image[,] SetupGrid()
    {
        Image[,] images = new Image[rows, cols];
        GameGrid.Rows = rows;
        GameGrid.Columns = cols;
        //GameGrid.Width = GameGrid.Height * (cols / (double)rows);
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0;c< cols; c++)
            {
                Image image = new Image
                {
                    Source = Images.Empty,
                    RenderTransformOrigin = new Point(0.5, 0.5)
                };
                images[r, c] = image;
                GameGrid.Children.Add(image);
            }
        }
        return images;
    }
    private void Draw()
    {
        DrawGrid();
        DrawSnakeHead();
        ScoreText.Text = $"SCORE {gameState.Score}";
    }
    private void DrawGrid()
    {
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                gridvalue gridVal = gameState.Grid[r, c];
                gridImages[r, c].Source = gridValToImage[gridVal];
                gridImages[r, c].RenderTransform = Transform.Identity;
            }
        }
       
    }
    private void DrawSnakeHead()
    {
        Position headPos = gameState.HeadPosition();
        Image image = gridImages[headPos.Row, headPos.Col];
        image.Source = Images.Head;
        int rotation = dirTORotation[gameState.Dir];
        image.RenderTransform = new RotateTransform(rotation);
    }
    private async Task DrawDeadSnake()
    {
        List<Position> positions = new List<Position>(gameState.SnakePosition());
        for (int i = 0; i < positions.Count; i++)
        {
            Position pos = positions[i];
            ImageSource source = (i == 0) ? Images.DeadHead : Images.Deadbody;
            gridImages[pos.Row, pos.Col].Source = source;
            await Task.Delay(50);
        }
    }
    private async Task ShowCountDown()
    {
        for (int i = 3; i >=1; i--)
        {
            OverLayText.Text = i.ToString();
            await Task.Delay(500);
        }
    }
    private async Task ShowGameOver()
    {
        await DrawDeadSnake();
        await Task.Delay(1000);
        Overlay.Visibility = Visibility.Visible;
        OverLayText.Text = "PRESS ANY KEY TO START";
    }
}