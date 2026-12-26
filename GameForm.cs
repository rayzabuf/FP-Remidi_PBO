
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using FlappyBird.Models;

namespace FlappyBird;

public class GameForm : Form
{
    private Bird bird;
    private List<PipePair> pipePairs = new List<PipePair>();

    private readonly System.Windows.Forms.Timer gameTimer;
    private readonly Stopwatch stopwatch = new Stopwatch();

    private bool gameStarted = false;
    private bool gameOver = false;

    private int score = 0;
    private int highScore = 0;
    private int level = 1;

    private float pipeSpeed = 180f;
    private float pipeGap = 170f;

    private const float BirdStartX = 100f;
    private const float BirdStartY = 250f;
    private const float PipeWidth = 65f;

    private float deltaTime;

    private readonly Random random = new Random();

    private readonly string highScorePath =
        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "highscore.txt");

    public GameForm()
    {
        Text = "Flappy Bird";
        ClientSize = new Size(500, 600);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.SkyBlue;
        DoubleBuffered = true;
        KeyPreview = true;

        bird = new Bird(BirdStartX, BirdStartY);

        highScore = LoadHighScore();

        gameTimer = new System.Windows.Forms.Timer();
        gameTimer.Interval = 16;
        gameTimer.Tick += GameLoop;
        gameTimer.Start();

        stopwatch.Start();

        KeyDown += OnKeyDown;
        Paint += OnPaint;
    }

    private void ResetGame()
    {
        bird = new Bird(BirdStartX, BirdStartY);
        pipePairs.Clear();

        score = 0;
        level = 1;

        pipeSpeed = 180f;
        pipeGap = 170f;

        gameStarted = true;
        gameOver = false;

        AddPipePair();
        AddPipePair();

        bird.Jump();
    }

    private void AddPipePair()
    {
        float minGapY = 80f;
        float maxGapY = ClientSize.Height - pipeGap - 100f;

        float gapY = random.Next(
            (int)minGapY,
            (int)maxGapY
        );

        PipePair pair = new PipePair(
            ClientSize.Width,
            gapY,
            pipeGap,
            PipeWidth,
            pipeSpeed,
            ClientSize.Height
        );

        pipePairs.Add(pair);
    }

    private void GameLoop(object? sender, EventArgs e)
    {
        long elapsed = stopwatch.ElapsedMilliseconds;
        stopwatch.Restart();

        deltaTime = elapsed / 1000f;

        if (deltaTime > 0.05f)
            deltaTime = 0.05f;

        if (gameStarted && !gameOver)
        {
            bird.Update(deltaTime);

            foreach (PipePair pair in pipePairs)
            {
                pair.Update(deltaTime);
            }

            CheckScore();
            UpdateLevel();
            CheckCollision();

            pipePairs.RemoveAll(pair => pair.IsOffScreen());

            if (pipePairs.Count == 0 ||
                pipePairs[^1].TopPipe.Bounds.X < ClientSize.Width - 220)
            {
                AddPipePair();
            }

            if (bird.Bounds.Y < 0 ||
                bird.Bounds.Bottom > ClientSize.Height)
            {
                EndGame();
            }
        }

        Invalidate();
    }

    private void CheckScore()
    {
        foreach (PipePair pair in pipePairs)
        {
            if (pair.CheckPassed(bird.Bounds.Left))
            {
                score++;

                if (score > highScore)
                {
                    highScore = score;
                    SaveHighScore();
                }
            }
        }
    }

    private void UpdateLevel()
    {
        int newLevel = (score / 5) + 1;

        if (newLevel != level)
        {
            level = newLevel;

            pipeSpeed += 25f;
            pipeGap = Math.Max(110f, pipeGap - 10f);

            foreach (PipePair pair in pipePairs)
            {
                pair.SetSpeed(pipeSpeed);
            }
        }
    }

    private void CheckCollision()
    {
        foreach (PipePair pair in pipePairs)
        {
            if (pair.CheckCollision(bird.Bounds))
            {
                EndGame();
                return;
            }
        }
    }

    private void EndGame()
    {
        gameOver = true;
        gameStarted = false;

        if (score > highScore)
        {
            highScore = score;
            SaveHighScore();
        }
    }

    private void SaveHighScore()
    {
        try
        {
            File.WriteAllText(highScorePath, highScore.ToString());
        }
        catch (IOException)
        {
        }
    }

    private int LoadHighScore()
    {
        try
        {
            if (File.Exists(highScorePath))
            {
                string data = File.ReadAllText(highScorePath);

                if (int.TryParse(data, out int result))
                    return result;
            }
        }
        catch (IOException)
        {
        }

        return 0;
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Space)
        {
            if (gameOver)
            {
                ResetGame();
                return;
            }

            if (!gameStarted)
            {
                gameStarted = true;
                AddPipePair();
            }

            bird.Jump();
        }

        if (e.KeyCode == Keys.R && gameOver)
        {
            ResetGame();
        }
    }

    private void OnPaint(object? sender, PaintEventArgs e)
    {
        Graphics graphics = e.Graphics;

        graphics.Clear(Color.SkyBlue);

        using (SolidBrush groundBrush = new SolidBrush(Color.ForestGreen))
        {
            graphics.FillRectangle(
                groundBrush,
                0,
                ClientSize.Height - 25,
                ClientSize.Width,
                25
            );
        }

        foreach (PipePair pair in pipePairs)
        {
            pair.Draw(graphics);
        }

        bird.Draw(graphics);

        using Font font = new Font("Arial", 16, FontStyle.Bold);
        using SolidBrush textBrush = new SolidBrush(Color.Black);

        graphics.DrawString($"Score: {score}", font, textBrush, 15, 15);
        graphics.DrawString($"High Score: {highScore}", font, textBrush, 15, 45);
        graphics.DrawString($"Level: {level}", font, textBrush, 15, 75);

        if (!gameStarted && !gameOver)
        {
            DrawCenterText(graphics, "PRESS SPACE TO START");
        }

        if (gameOver)
        {
            DrawCenterText(
                graphics,
                "GAME OVER\nPRESS SPACE OR R TO RESTART"
            );
        }
    }

    private void DrawCenterText(Graphics graphics, string message)
    {
        using Font font = new Font("Arial", 18, FontStyle.Bold);
        using SolidBrush brush = new SolidBrush(Color.Black);

        SizeF size = graphics.MeasureString(message, font);

        float x = (ClientSize.Width - size.Width) / 2;
        float y = (ClientSize.Height - size.Height) / 2;

        graphics.DrawString(message, font, brush, x, y);
    }
}
