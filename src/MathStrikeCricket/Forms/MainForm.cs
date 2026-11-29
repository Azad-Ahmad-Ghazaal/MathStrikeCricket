using MathStrikeCricket.Models;
using MathStrikeCricket.Services;

namespace MathStrikeCricket.Forms;

/// <summary>
/// Main game window. The first milestone includes team setup, toss, timed questions,
/// shot selection, and a live innings scoreboard.
/// </summary>
public sealed class MainForm : Form
{
    private readonly IReadOnlyList<Team> _teams = TeamCatalog.GetTeams();
    private readonly QuestionGenerator _questions = new();
    private MatchEngine? _match;
    private MatchConfiguration _configuration = new();
    private int _correctAnswer;
    private int _secondsLeft;
    private readonly System.Windows.Forms.Timer _timer = new();

    private readonly ComboBox _teamA = new();
    private readonly ComboBox _teamB = new();
    private readonly ComboBox _difficulty = new();
    private readonly NumericUpDown _overs = new();
    private readonly Label _status = new();
    private readonly Label _question = new();
    private readonly Label _timerLabel = new();
    private readonly Label _score = new();
    private readonly TextBox _answer = new();
    private readonly Button _submit = new();
    private readonly ComboBox _shot = new();
    private readonly Button _playShot = new();
    private readonly Panel _content = new();

    public MainForm()
    {
        Text = "MathStrike Cricket";
        MinimumSize = new Size(980, 700);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(14, 22, 38);
        ForeColor = Color.White;
        Font = new Font("Segoe UI", 10F);

        _timer.Interval = 1000;
        _timer.Tick += TimerTick;

        BuildLayout();
        ShowSetup();
    }

    private void BuildLayout()
    {
        var header = new Label
        {
            Text = "MATHSTRIKE CRICKET",
            Dock = DockStyle.Top,
            Height = 76,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 23F, FontStyle.Bold),
            ForeColor = Color.FromArgb(105, 190, 255)
        };

        _content.Dock = DockStyle.Fill;
        _content.Padding = new Padding(34);
        Controls.Add(_content);
        Controls.Add(header);
    }

    private void ShowSetup()
    {
        _content.Controls.Clear();
        var panel = CreateCard();
        panel.Controls.Add(Heading("Match Setup", 28, 18));

        AddField(panel, "Team A", _teamA, 82);
        AddField(panel, "Team B", _teamB, 162);
        AddField(panel, "Difficulty", _difficulty, 242);
        AddField(panel, "Overs per innings", _overs, 322);

        _teamA.Items.Clear();
        _teamB.Items.Clear();
        foreach (Team team in _teams)
        {
            _teamA.Items.Add(team);
            _teamB.Items.Add(team);
        }
        _teamA.SelectedIndex = 0;
        _teamB.SelectedIndex = 1;

        _difficulty.Items.Clear();
        _difficulty.Items.AddRange(Enum.GetNames<DifficultyLevel>());
        _difficulty.SelectedItem = nameof(DifficultyLevel.Medium);
        _overs.Minimum = 1;
        _overs.Maximum = 90;
        _overs.Value = 20;

        var start = MakeButton("CONTINUE TO TOSS", 410, 54);
        start.Click += (_, _) => BeginToss();
        panel.Controls.Add(start);
        _content.Controls.Add(panel);
    }

    private void BeginToss()
    {
        if (_teamA.SelectedItem is not Team first || _teamB.SelectedItem is not Team second || first == second)
        {
            MessageBox.Show("Please select two different teams.", "Team selection",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        _configuration = new MatchConfiguration
        {
            TeamA = first,
            TeamB = second,
            Difficulty = Enum.Parse<DifficultyLevel>(_difficulty.SelectedItem?.ToString() ?? "Medium"),
            OversPerInnings = (int)_overs.Value,
            QuestionTimeSeconds = 30
        };

        // Each side selects its own eleven players before the toss begins.
        using var teamASelection = new PlayerSelectionForm(first);
        if (teamASelection.ShowDialog(this) != DialogResult.OK) return;

        using var teamBSelection = new PlayerSelectionForm(second);
        if (teamBSelection.ShowDialog(this) != DialogResult.OK) return;

        _configuration.PlayingXIA = teamASelection.SelectedPlayers.ToList();
        _configuration.PlayingXIB = teamBSelection.SelectedPlayers.ToList();

        _content.Controls.Clear();
        var panel = CreateCard();
        panel.Controls.Add(Heading("THE TOSS", 28, 20));
        panel.Controls.Add(Heading($"{first.Name}  vs  {second.Name}", 72, 17));

        var toss = new Random().Next(2) == 0 ? first : second;
        panel.Controls.Add(Heading($"{toss.Name} won the toss!", 132, 20));

        var bat = MakeButton("BAT FIRST", 220, 56);
        bat.Click += (_, _) => StartInnings(toss, toss == first ? second : first);
        var bowl = MakeButton("BOWL FIRST", 300, 56);
        bowl.Click += (_, _) => StartInnings(toss == first ? second : first, toss);
        panel.Controls.Add(bat);
        panel.Controls.Add(bowl);
        _content.Controls.Add(panel);
    }

    private void StartInnings(Team batting, Team bowling)
    {
        _configuration.QuestionTopic = "Mixed";
        _match = new MatchEngine(_configuration.OversPerInnings);
        _content.Controls.Clear();

        var panel = CreateCard();
        panel.Controls.Add(Heading($"{batting.Name} batting", 18, 22));

        _score.Text = "0/0  |  Overs 0.0  |  RR 0.00";
        _score.SetBounds(30, 78, 760, 42);
        _score.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        _score.ForeColor = Color.FromArgb(105, 190, 255);
        panel.Controls.Add(_score);

        _question.SetBounds(30, 145, 760, 58);
        _question.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
        _question.TextAlign = ContentAlignment.MiddleCenter;
        panel.Controls.Add(_question);

        _timerLabel.SetBounds(30, 208, 760, 30);
        _timerLabel.TextAlign = ContentAlignment.MiddleCenter;
        panel.Controls.Add(_timerLabel);

        _answer.SetBounds(180, 260, 430, 44);
        _answer.Font = new Font("Segoe UI", 16F);
        _answer.PlaceholderText = "Type your answer";
        panel.Controls.Add(_answer);

        _submit.SetBounds(300, 320, 190, 48);
        _submit.Text = "SUBMIT ANSWER";
        StyleButton(_submit);
        _submit.Click += (_, _) => CheckAnswer();
        panel.Controls.Add(_submit);

        _shot.SetBounds(180, 400, 250, 42);
        _shot.DropDownStyle = ComboBoxStyle.DropDownList;
        _shot.Items.AddRange(Enum.GetNames<ShotType>());
        _shot.SelectedIndex = 1;
        panel.Controls.Add(_shot);

        _playShot.SetBounds(450, 400, 160, 42);
        _playShot.Text = "PLAY SHOT";
        StyleButton(_playShot);
        _playShot.Enabled = false;
        _playShot.Click += (_, _) => PlayShot();
        panel.Controls.Add(_playShot);

        _status.SetBounds(30, 470, 760, 42);
        _status.TextAlign = ContentAlignment.MiddleCenter;
        _status.ForeColor = Color.LightSkyBlue;
        panel.Controls.Add(_status);

        _content.Controls.Add(panel);
        NextQuestion();
    }

    private void NextQuestion()
    {
        if (_match is null || _match.IsComplete)
        {
            FinishInnings();
            return;
        }

        var generatedQuestion = _questions.Create(_configuration.Difficulty);
        _correctAnswer = generatedQuestion.Answer;
        _question.Text = generatedQuestion.Text;
        _answer.Clear();
        _answer.Enabled = true;
        _submit.Enabled = true;
        _playShot.Enabled = false;
        _shot.Enabled = false;
        _secondsLeft = _configuration.QuestionTimeSeconds;
        UpdateTimerLabel();
        _timer.Start();
        _status.Text = "Solve the question before the timer reaches zero.";
        _answer.Focus();
    }

    private void CheckAnswer()
    {
        if (!int.TryParse(_answer.Text.Trim(), out int entered))
        {
            _status.Text = "Enter a valid whole number.";
            return;
        }

        _timer.Stop();
        _answer.Enabled = false;
        _submit.Enabled = false;

        if (entered == _correctAnswer)
        {
            _status.Text = "Correct! Choose your shot.";
            _shot.Enabled = true;
            _playShot.Enabled = true;
        }
        else
        {
            _status.Text = $"Incorrect. The answer was {_correctAnswer}. WICKET!";
            _match?.AddWicket();
            UpdateScore();
            NextQuestion();
        }
    }

    private void PlayShot()
    {
        if (_match is null) return;

        ShotType shot = Enum.Parse<ShotType>(_shot.SelectedItem?.ToString() ?? "Normal");
        int[] possibleRuns = shot switch
        {
            ShotType.Defensive => [0, 1],
            ShotType.Normal => [1, 2, 3, 4],
            ShotType.Lofted => [2, 4, 6],
            _ => [4, 6, 6]
        };

        int runs = possibleRuns[Random.Shared.Next(possibleRuns.Length)];
        _match.AddRuns(runs);
        _status.Text = runs == 0 ? "Dot ball!" : $"Beautiful shot! {runs} run(s).";
        UpdateScore();
        NextQuestion();
    }

    private void TimerTick(object? sender, EventArgs e)
    {
        _secondsLeft--;
        UpdateTimerLabel();
        if (_secondsLeft > 0) return;

        _timer.Stop();
        _match?.AddDotBall();
        _status.Text = "Time is up! Dot ball.";
        UpdateScore();
        NextQuestion();
    }

    private void UpdateTimerLabel() =>
        _timerLabel.Text = $"Time remaining: {_secondsLeft}s";

    private void UpdateScore()
    {
        if (_match is null) return;
        _score.Text = $"{_match.Runs}/{_match.Wickets}  |  Overs {_match.OversText}  |  RR {_match.RunRate}";
    }

    private void FinishInnings()
    {
        _timer.Stop();
        _content.Controls.Clear();
        var panel = CreateCard();
        panel.Controls.Add(Heading("INNINGS COMPLETE", 40, 24));
        panel.Controls.Add(Heading($"Final score: {_match?.Runs}/{_match?.Wickets}", 130, 22));
        panel.Controls.Add(Heading($"Overs: {_match?.OversText}", 185, 17));
        var again = MakeButton("BACK TO MATCH SETUP", 280, 56);
        again.Click += (_, _) => ShowSetup();
        panel.Controls.Add(again);
        _content.Controls.Add(panel);
    }

    private Panel CreateCard()
    {
        var card = new Panel
        {
            Size = new Size(820, 570),
            BackColor = Color.FromArgb(27, 39, 60),
            Anchor = AnchorStyles.None,
            Left = Math.Max(0, (_content.ClientSize.Width - 820) / 2),
            Top = Math.Max(0, (_content.ClientSize.Height - 570) / 2)
        };
        return card;
    }

    private static Label Heading(string text, int top, float size) => new()
    {
        Text = text,
        Left = 30,
        Top = top,
        Width = 760,
        Height = 48,
        Font = new Font("Segoe UI", size, FontStyle.Bold),
        ForeColor = Color.White,
        TextAlign = ContentAlignment.MiddleCenter
    };

    private static void AddField(Panel panel, string label, Control input, int top)
    {
        panel.Controls.Add(new Label
        {
            Text = label,
            Left = 100,
            Top = top,
            Width = 190,
            Height = 36,
            ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleLeft
        });
        input.SetBounds(320, top, 390, 38);
        input.Font = new Font("Segoe UI", 12F);
        if (input is ComboBox combo) combo.DropDownStyle = ComboBoxStyle.DropDownList;
        panel.Controls.Add(input);
    }

    private static Button MakeButton(string text, int top, int height)
    {
        var button = new Button { Text = text, Left = 220, Top = top, Width = 380, Height = height };
        StyleButton(button);
        return button;
    }

    private static void StyleButton(Button button)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.BackColor = Color.FromArgb(42, 142, 220);
        button.ForeColor = Color.White;
        button.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        button.Cursor = Cursors.Hand;
    }
}
