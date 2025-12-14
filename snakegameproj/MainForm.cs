using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SnakeGame
{
    public partial class MainForm : Form
    {
        // ===== ENUMS =====
        enum Direction { Up, Down, Left, Right }
        enum GameState { Start, Running, Paused, GameOver }

        // ===== GRID =====
        const int gridSize = 20;
        const int cellSize = 20;

        // ===== GAME DATA =====
        List<Point> snake = new List<Point>();
        Point food;

        Direction direction = Direction.Right;
        Direction nextDirection = Direction.Right;
        GameState gameState = GameState.Start;

        int score = 0;
        int highScore = 0;

        Random rand = new Random();

        // ===== CONSTRUCTOR =====
        public MainForm()
        {
            InitializeComponent();

            this.Size = new Size(520, 600);
            this.Text = "Snake Game";
            this.DoubleBuffered = true;
            this.KeyPreview = true;

            // Game timer (designer-generated)
            gameTimer.Interval = 150;
            gameTimer.Tick += gameTimer_Tick;

            // Prevent buttons from stealing focus
            btnStart.TabStop = false;
            btnPause.TabStop = false;

            // Hook up events
            this.Load += MainForm_Load;
            this.Shown += MainForm_Shown;
            this.KeyDown += MainForm_KeyDown;
            this.PreviewKeyDown += MainForm_PreviewKeyDown; // Fix arrow keys
            btnStart.PreviewKeyDown += MainForm_PreviewKeyDown;
            btnPause.PreviewKeyDown += MainForm_PreviewKeyDown;

            btnStart.Click += btnStart_Click;
            btnPause.Click += btnPause_Click;

            lblMessage.Text = "Press START to Play";
        }

        // ===== FORM LOAD =====
        private void MainForm_Load(object sender, EventArgs e)
        {
            // Nothing needed here
        }

        // ===== FORM SHOWN =====
        private void MainForm_Shown(object sender, EventArgs e)
        {
            this.Focus();
        }

        // ===== START BUTTON =====
        private void btnStart_Click(object sender, EventArgs e)
        {
            StartGame();
            this.Focus();
        }

        // ===== PAUSE BUTTON =====
        private void btnPause_Click(object sender, EventArgs e)
        {
            if (gameState == GameState.Running)
            {
                gameState = GameState.Paused;
                gameTimer.Stop();
                lblMessage.Text = "Paused";
            }
            else if (gameState == GameState.Paused)
            {
                gameState = GameState.Running;
                gameTimer.Start();
                lblMessage.Text = "";
            }
            this.Focus();
        }

        // ===== GAME LOOP =====
        private void gameTimer_Tick(object sender, EventArgs e)
        {
            if (gameState != GameState.Running) return;

            direction = nextDirection;

            Point head = snake[0];
            Point newHead = head;

            switch (direction)
            {
                case Direction.Up: newHead.Y--; break;
                case Direction.Down: newHead.Y++; break;
                case Direction.Left: newHead.X--; break;
                case Direction.Right: newHead.X++; break;
            }

            // Collision detection
            if (newHead.X < 0 || newHead.Y < 0 ||
                newHead.X >= gridSize || newHead.Y >= gridSize ||
                snake.Contains(newHead))
            {
                GameOver();
                return;
            }

            snake.Insert(0, newHead);

            if (newHead == food)
            {
                score += 10;
                lblScore.Text = "Score: " + score;
                SpawnFood();
            }
            else
            {
                snake.RemoveAt(snake.Count - 1);
            }

            Invalidate();
        }

        // ===== START GAME =====
        void StartGame()
        {
            snake.Clear();
            snake.Add(new Point(10, 10));
            snake.Add(new Point(9, 10));
            snake.Add(new Point(8, 10));

            score = 0;
            lblScore.Text = "Score: 0";

            direction = Direction.Right;
            nextDirection = Direction.Right;

            SpawnFood();
            gameState = GameState.Running;
            lblMessage.Text = "";

            gameTimer.Start();
            this.Focus();
        }

        // ===== SPAWN FOOD =====
        void SpawnFood()
        {
            do
            {
                food = new Point(rand.Next(gridSize), rand.Next(gridSize));
            } while (snake.Contains(food));
        }

        // ===== GAME OVER =====
        void GameOver()
        {
            gameTimer.Stop();
            gameState = GameState.GameOver;

            if (score > highScore)
            {
                highScore = score;
                lblHighScore.Text = "High Score: " + highScore;
            }

            lblMessage.Text = "Game Over! Press START to Restart";
            this.Focus();
        }

        // ===== DRAW GAME =====
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            // Grid
            for (int i = 0; i <= gridSize; i++)
            {
                g.DrawLine(Pens.Gray, 50, 50 + i * cellSize,
                                     50 + gridSize * cellSize, 50 + i * cellSize);

                g.DrawLine(Pens.Gray, 50 + i * cellSize, 50,
                                     50 + i * cellSize, 50 + gridSize * cellSize);
            }

            // Snake
            foreach (Point p in snake)
            {
                Brush brush = (p.Equals(snake[0])) ? Brushes.DarkGreen : Brushes.Green;
                g.FillRectangle(brush, 50 + p.X * cellSize, 50 + p.Y * cellSize, cellSize, cellSize);
            }

            // Food
            g.FillEllipse(Brushes.Red, 50 + food.X * cellSize, 50 + food.Y * cellSize, cellSize, cellSize);
        }

        // ===== KEY DOWN LOGIC =====
        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (gameState != GameState.Running) return;

            if (e.KeyCode == Keys.Up && direction != Direction.Down)
                nextDirection = Direction.Up;
            else if (e.KeyCode == Keys.Down && direction != Direction.Up)
                nextDirection = Direction.Down;
            else if (e.KeyCode == Keys.Left && direction != Direction.Right)
                nextDirection = Direction.Left;
            else if (e.KeyCode == Keys.Right && direction != Direction.Left)
                nextDirection = Direction.Right;

            e.Handled = true;
            e.SuppressKeyPress = true;
        }

        // ===== PREVIEW KEY DOWN FIX =====
        private void MainForm_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down ||
                e.KeyCode == Keys.Left || e.KeyCode == Keys.Right)
            {
                e.IsInputKey = true;
            }
        }

        // ===== EMPTY HIGH SCORE CLICK =====
        private void lblHighScore_Click(object sender, EventArgs e)
        {
            // Do nothing
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}