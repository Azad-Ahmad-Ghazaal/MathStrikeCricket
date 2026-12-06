using MathStrikeCricket.Controls;
using MathStrikeCricket.Models;
using MathStrikeCricket.Services;

namespace MathStrikeCricket.Forms;

/// <summary>
/// Main game window for team setup, toss, two innings, target chase, and match result.
/// The current milestone keeps match state in this form while scoring rules live in MatchEngine.
/// </summary>
public sealed class MainForm : Form
{
    private readonly IReadOnlyList<Team> _teams = TeamCatalog.GetTeams();
    private readonly QuestionGenerator _questions = new();
    private MatchEngine? _match;
    private InningsScorecard? _scorecard;
    // DeliveryRules owns limited no-ball chances and the free-hit state for each innings.
    private DeliveryRules _deliveryRules = new(2);
    private string _firstInningsScorecardText = string.Empty;
    private MatchConfiguration _configuration = new();

    // Match-level state is retained between the first and second innings.
    private Team? _firstInningsTeam;
    private Team? _chasingTeam;
    private Team? _currentBattingTeam;
    private Team? _currentBowlingTeam;
    private int _firstInningsRuns;
    private int _firstInningsWickets;
    private string _firstInningsOvers = "0.0";
    private bool _isSecondInnings;
    private bool _isChallengeMode;
    private ChallengeSituation? _challengeSituation;
    private bool _isBowlingChallenge;

    private int _correctAnswer;
    private int _secondsLeft;
    private bool _inningsFinished;
    private string _currentPhaseDescription = "STANDARD OVERS";
    private readonly System.Windows.Forms.Timer _timer = new();

    private readonly ComboBox _teamA = new();
    private readonly ComboBox _teamB = new();
    private readonly ComboBox _difficulty = new();
    private readonly NumericUpDown _overs = new();
    private readonly NumericUpDown _battingPowerplayOvers = new();
    private readonly NumericUpDown _bowlingPowerplayOvers = new();
    private readonly Label _status = new();
    private readonly Label _question = new();
    private readonly Label _timerLabel = new();
    private readonly Label _score = new();
    private readonly Label _teamRoles = new();
    private readonly Label _battersAtCrease = new();
    private readonly Label _targetInfo = new();
    private readonly TextBox _answer = new();
    private readonly Button _submit = new();
    private readonly ComboBox _shot = new();
    private readonly Button _playShot = new();
    private readonly Button _noBall = new();
    private readonly Button _wide = new();
    private readonly Panel _content = new();

    public MainForm()
    {
        Text = "MathStrike Cricket";
        MinimumSize = new Size(1020, 850);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(241, 246, 250);
        ForeColor = Color.FromArgb(35, 49, 66);
        Font = new Font("Segoe UI", 10F);

        // A single timer is reused for every question and both innings.
        _timer.Interval = 1000;
        _timer.Tick += TimerTick;

        BuildLayout();
        ShowLevelSelection();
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
            ForeColor = Color.FromArgb(30, 116, 165)
        };

        _content.Dock = DockStyle.Fill;
        _content.Padding = new Padding(34);
        _content.AutoScroll = true;
        Controls.Add(_content);
        Controls.Add(header);
    }

    private MatchLevelDefinition? _selectedLevel;

    /// <summary>Shows the campaign map; matches can only be started by selecting a level.</summary>
    private void ShowLevelSelection()
    {
        _timer.Stop();
        _inningsFinished = false;
        _content.Controls.Clear();
        IReadOnlyList<MatchLevelDefinition> levels = MatchLevelCatalog.GetLevels().OrderBy(level => level.LevelNumber).ToList();
        IReadOnlySet<int> completed = LevelProgressStore.GetCompletedLevels();
        int unlockedCount = LevelProgressStore.GetUnlockedCount(
            levels.Select(level => level.LevelNumber).ToArray(), completed);
        var panel = CreateCard();
        panel.Controls.Add(Heading("SELECT A LEVEL", 18, 25));
        panel.Controls.Add(Heading($"Completed: {completed.Count}/{levels.Count}    •    Unlocked: {unlockedCount}/{levels.Count}", 66, 13));
        panel.Controls.Add(Heading(BuildCampaignProgressText(levels, completed, unlockedCount), 88, 12));
        for (int index = 0; index < levels.Count; index++)
        {
            MatchLevelDefinition level = levels[index];
            bool unlocked = index < unlockedCount;
            bool isCompleted = completed.Contains(level.LevelNumber);
            int column = index % 2;
            int row = index / 2;
            var button = new Button
            {
                Text = unlocked
                    ? $"LEVEL {level.LevelNumber:00}  {(isCompleted ? "✓ COMPLETED" : string.Empty)}\r\n{level.Year} • {level.TeamA} vs {level.TeamB}"
                    : $"LEVEL {level.LevelNumber:00}  •  LOCKED\r\nComplete the previous five levels",
                Bounds = new Rectangle(55 + column * 365, 125 + row * 125, 340, 92),
                Enabled = unlocked,
                BackColor = isCompleted ? Color.FromArgb(218, 241, 230) : unlocked ? Color.FromArgb(45, 132, 112) : Color.FromArgb(224, 230, 236),
                ForeColor = isCompleted ? Color.FromArgb(30, 95, 70) : unlocked ? Color.White : Color.FromArgb(105, 115, 125),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            button.FlatAppearance.BorderSize = 0;
            if (unlocked) button.Click += (_, _) => { _selectedLevel = level; ShowSetup(); };
            panel.Controls.Add(button);
        }
        _content.Controls.Add(panel);
    }


    /// <summary>Explains how many completed matches remain before the next campaign batch opens.</summary>
    private static string BuildCampaignProgressText(
        IReadOnlyList<MatchLevelDefinition> levels,
        IReadOnlySet<int> completed,
        int unlockedCount)
    {
        if (levels.Count == 0) return "No campaign levels are available.";
        if (levels.All(level => completed.Contains(level.LevelNumber)))
            return "CAMPAIGN COMPLETE • Every level has been completed!";

        int batchStart = Math.Max(0, ((Math.Max(1, unlockedCount) - 1) / 5) * 5);
        int batchSize = Math.Min(5, levels.Count - batchStart);
        int completedInBatch = levels.Skip(batchStart).Take(batchSize)
            .Count(level => completed.Contains(level.LevelNumber));
        int remaining = batchSize - completedInBatch;
        int batchNumber = (batchStart / 5) + 1;

        return $"BATCH {batchNumber}: {completedInBatch}/{batchSize} completed • " +
               (remaining == 0
                   ? "Next batch is ready to unlock."
                   : $"{remaining} match(es) remaining to unlock the next five.");
    }

    /// <summary>Loads the fixed fixture and format belonging to the selected campaign level.</summary>
    private void ShowSetup()
    {
        if (_selectedLevel is null) { ShowLevelSelection(); return; }
        _timer.Stop();
        _isSecondInnings = false;
        _isChallengeMode = true;
        _inningsFinished = false;
        _challengeSituation = ChallengeSituationCatalog.GetForLevel(_selectedLevel.LevelNumber);
        _content.Controls.Clear();
        Team? first = _teams.FirstOrDefault(team => team.Name.Equals(_selectedLevel.TeamA, StringComparison.OrdinalIgnoreCase));
        Team? second = _teams.FirstOrDefault(team => team.Name.Equals(_selectedLevel.TeamB, StringComparison.OrdinalIgnoreCase));
        if (first is null || second is null)
        {
            MessageBox.Show("The teams for this level are not available in the local team catalogue.", "Level unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            ShowLevelSelection();
            return;
        }
        var panel = CreateCard();
        panel.Controls.Add(Heading($"LEVEL {_selectedLevel.LevelNumber:00}", 20, 24));
        panel.Controls.Add(Heading($"{_selectedLevel.Year} • {_selectedLevel.MatchTitle}\r\n{_selectedLevel.TeamA} vs {_selectedLevel.TeamB}", 72, 15));
        _isBowlingChallenge = _challengeSituation.Perspective == ChallengePerspective.Bowling;
        panel.Controls.Add(Heading(
            $"{(_isBowlingChallenge ? "BOWLING CHALLENGE" : "BATTING CHALLENGE")}  •  " +
            $"START: {_challengeSituation.CurrentRuns}/{_challengeSituation.WicketsLost}  •  " +
            $"TARGET: {_challengeSituation.Target}  •  NEED: {_challengeSituation.RunsRequired} FROM " +
            $"{_challengeSituation.BallsRemaining} BALLS  •  WICKETS LEFT: {_challengeSituation.WicketsRemaining}",
            120, 12));
        AddField(panel, "Batting team", _teamA, 175);
        AddField(panel, "Bowling team", _teamB, 245);
        AddField(panel, "Difficulty", _difficulty, 315);
        AddField(panel, "Innings overs", _overs, 385);
        AddField(panel, "Batting advantage overs", _battingPowerplayOvers, 455);
        AddField(panel, "Bowling advantage overs", _bowlingPowerplayOvers, 525);
        _teamA.Items.Clear(); _teamB.Items.Clear();
        _teamA.Items.Add(first); _teamB.Items.Add(second);
        _teamA.SelectedIndex = 0; _teamB.SelectedIndex = 0;
        // Historical level fixtures are fixed; only difficulty and match settings are adjustable.
        _teamA.Enabled = false; _teamB.Enabled = false;
        _difficulty.Items.Clear();
        _difficulty.Items.AddRange([nameof(DifficultyLevel.Easy), nameof(DifficultyLevel.Hard), nameof(DifficultyLevel.Expert)]);
        _difficulty.SelectedItem = nameof(DifficultyLevel.Hard);
        _overs.Minimum = 1; _overs.Maximum = 90;
        _overs.Value = _challengeSituation.InningsOvers;
        _overs.Enabled = false;
        _battingPowerplayOvers.Minimum = 0; _battingPowerplayOvers.Maximum = 6; _battingPowerplayOvers.Value = 6;
        _bowlingPowerplayOvers.Minimum = 0; _bowlingPowerplayOvers.Maximum = 6; _bowlingPowerplayOvers.Value = 4;
        var start = MakeButton("START THIS CHALLENGE • SELECT PLAYING XI", 605, 54);
        start.Click += (_, _) => BeginToss();
        panel.Controls.Add(start);
        var back = MakeButton("BACK TO LEVELS", 675, 46);
        back.Click += (_, _) => ShowLevelSelection();
        panel.Controls.Add(back);
        _content.Controls.Add(panel);
    }
    private void BeginToss()
    {
        if (_teamA.SelectedItem is not Team first ||
            _teamB.SelectedItem is not Team second ||
            first == second)
        {
            MessageBox.Show("Please select two different teams.", "Team selection",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if ((int)_battingPowerplayOvers.Value + (int)_bowlingPowerplayOvers.Value > (int)_overs.Value)
        {
            MessageBox.Show("Batting and bowling powerplay overs together cannot exceed the innings length.",
                "Powerplay settings", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        _configuration = new MatchConfiguration
        {
            TeamA = first,
            TeamB = second,
            Difficulty = Enum.Parse<DifficultyLevel>(
                _difficulty.SelectedItem?.ToString() ?? nameof(DifficultyLevel.Hard)),
            OversPerInnings = (int)_overs.Value,
            QuestionTimeSeconds = 30,
            BattingPowerplayOvers = (int)_battingPowerplayOvers.Value,
            BowlingPowerplayOvers = (int)_bowlingPowerplayOvers.Value
        };

        // Each team confirms its own Playing XI before the toss.
        using var teamASelection = new PlayerSelectionForm(first);
        if (teamASelection.ShowDialog(this) != DialogResult.OK) return;

        using var teamBSelection = new PlayerSelectionForm(second);
        if (teamBSelection.ShowDialog(this) != DialogResult.OK) return;

        _configuration.PlayingXIA = teamASelection.SelectedPlayers.ToList();
        _configuration.PlayingXIB = teamBSelection.SelectedPlayers.ToList();
        _configuration.CaptainA = teamASelection.Captain;
        _configuration.WicketkeeperA = teamASelection.Wicketkeeper;
        _configuration.CaptainB = teamBSelection.Captain;
        _configuration.WicketkeeperB = teamBSelection.Wicketkeeper;

        // The selected level already defines the batting side and the exact match situation.
        StartChallenge(first, second);
    }

    /// <summary>Starts directly from the selected level's defined chase situation.</summary>
    private void StartChallenge(Team batting, Team bowling)
    {
        if (_challengeSituation is null) return;

        _firstInningsTeam = bowling;
        _chasingTeam = batting;
        _firstInningsRuns = _challengeSituation.Target - 1;
        _firstInningsWickets = 0;
        _firstInningsOvers = "Challenge target";
        _firstInningsScorecardText =
            $"TARGET SET: {_challengeSituation.Target}{Environment.NewLine}" +
            $"Starting situation: {_challengeSituation.CurrentRuns}/{_challengeSituation.WicketsLost} " +
            $"after {_challengeSituation.CompletedOvers}.{_challengeSituation.BallsInCurrentOver} overs.";
        _isSecondInnings = true;
        _isChallengeMode = true;
        StartInnings(batting, bowling);
    }

    private void StartFirstInnings(Team batting, Team bowling)
    {
        // Reset match-level totals only when a brand-new match starts.
        _firstInningsTeam = batting;
        _chasingTeam = bowling;
        _firstInningsRuns = 0;
        _firstInningsWickets = 0;
        _firstInningsOvers = "0.0";
        _firstInningsScorecardText = string.Empty;
        _isSecondInnings = false;
        StartInnings(batting, bowling);
    }

    private void StartSecondInnings()
    {
        if (_firstInningsTeam is null || _chasingTeam is null) return;

        // The second side chases one more run than the first side scored.
        _isSecondInnings = true;
        StartInnings(_chasingTeam, _firstInningsTeam);
    }

    private void StartInnings(Team batting, Team bowling)
    {
        _timer.Stop();
        _inningsFinished = false;
        _currentBattingTeam = batting;
        _currentBowlingTeam = bowling;
        int startingRuns = _isChallengeMode && _challengeSituation is not null
            ? _challengeSituation.CurrentRuns : 0;
        int startingWickets = _isChallengeMode && _challengeSituation is not null
            ? _challengeSituation.WicketsLost : 0;
        int startingBalls = _isChallengeMode && _challengeSituation is not null
            ? _challengeSituation.BallsBowled : 0;
        _match = new MatchEngine(_configuration.OversPerInnings, startingRuns, startingWickets, startingBalls);
        IReadOnlyList<Player> battingOrder = batting == _configuration.TeamA
            ? _configuration.PlayingXIA : _configuration.PlayingXIB;
        IReadOnlyList<Player> bowlingOrder = bowling == _configuration.TeamA
            ? _configuration.PlayingXIA : _configuration.PlayingXIB;
        // Prefer specialist bowlers, but include other XI members if needed to respect the
        // maximum overs per bowler (one fifth of the innings, rounded up).
        List<Player> bowlingOptions = bowlingOrder
            .Where(player => player.Role.Contains("Bowler", StringComparison.OrdinalIgnoreCase) ||
                             player.Role.Contains("All-rounder", StringComparison.OrdinalIgnoreCase))
            .ToList();

        int maxOversPerBowler = Math.Max(1, (_configuration.OversPerInnings + 4) / 5);
        int minimumBowlersRequired =
            (_configuration.OversPerInnings + maxOversPerBowler - 1) / maxOversPerBowler;

        foreach (Player player in bowlingOrder)
        {
            if (bowlingOptions.Count >= minimumBowlersRequired)
                break;

            if (!bowlingOptions.Contains(player))
                bowlingOptions.Add(player);
        }

        _scorecard = new InningsScorecard(
            battingOrder, bowlingOptions, _configuration.OversPerInnings,
            startingRuns, startingWickets, startingBalls);
        _deliveryRules = new DeliveryRules(2); // Each innings starts with two available no-ball events.

        // A positive target activates early completion when the chase is successful.
        if (_isSecondInnings)
            _match.Target = _firstInningsRuns + 1;

        _content.Controls.Clear();
        var panel = CreateCard();
        panel.Controls.Add(Heading(
            $"{(_isChallengeMode ? (_isBowlingChallenge ? "BOWLING CHALLENGE" : "BATTING CHALLENGE") : _isSecondInnings ? "SECOND INNINGS" : "FIRST INNINGS")}  •  {(_isBowlingChallenge ? bowling.Name + " bowling" : batting.Name + " batting")}",
            12, 19));

        // Let the user abandon the current level and return to the campaign map.
        // Confirm first so an accidental click does not discard the current match.
        var backToSetup = new Button
        {
            Text = "BACK TO LEVELS",
            Bounds = new Rectangle(635, 16, 155, 36),
            Font = new Font("Segoe UI", 9F, FontStyle.Bold)
        };
        StyleButton(backToSetup);
        backToSetup.Click += (_, _) =>
        {
            DialogResult choice = MessageBox.Show(
                "Leave this level? Current match progress will be lost. Return to the level list?",
                "Return to level selection",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (choice == DialogResult.Yes)
                ShowLevelSelection();
        };
        panel.Controls.Add(backToSetup);

        Player? captain = batting == _configuration.TeamA ? _configuration.CaptainA : _configuration.CaptainB;
        Player? wicketkeeper = batting == _configuration.TeamA ? _configuration.WicketkeeperA : _configuration.WicketkeeperB;
        _teamRoles.SetBounds(30, 60, 760, 24);
        _teamRoles.TextAlign = ContentAlignment.MiddleCenter;
        _teamRoles.ForeColor = Color.FromArgb(75, 91, 108);
        _teamRoles.Text = $"Captain: {captain?.Name ?? "—"}  |  Wicketkeeper: {wicketkeeper?.Name ?? "—"}";
        panel.Controls.Add(_teamRoles);

        _score.Text = "0/0  |  Overs 0.0  |  RR 0.00";
        _score.SetBounds(30, 86, 760, 42);
        _score.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        _score.ForeColor = Color.FromArgb(30, 116, 165);
        panel.Controls.Add(_score);

        _targetInfo.SetBounds(30, 130, 760, 30);
        _targetInfo.TextAlign = ContentAlignment.MiddleCenter;
        _targetInfo.ForeColor = Color.FromArgb(35, 112, 145);
        _targetInfo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _targetInfo.Text = _isSecondInnings
            ? $"TARGET: {_match.Target}  |  NEED: {_match.RunsRequired} FROM {_match.BallsRemaining} BALLS"
            : $"First innings • {_configuration.OversPerInnings} overs";
        panel.Controls.Add(_targetInfo);

        _battersAtCrease.SetBounds(30, 238, 760, 28);
        _battersAtCrease.TextAlign = ContentAlignment.MiddleCenter;
        _battersAtCrease.ForeColor = Color.FromArgb(45, 132, 112);
        _battersAtCrease.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        panel.Controls.Add(_battersAtCrease);

        // Equipment-only pitch illustration; no player characters are rendered.
        var pitchVisual = new CricketPitchPanel();
        pitchVisual.SetBounds(30, 270, 760, 78);
        panel.Controls.Add(pitchVisual);

        _question.SetBounds(30, 355, 760, 52);
        _question.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
        _question.TextAlign = ContentAlignment.MiddleCenter;
        panel.Controls.Add(_question);

        _timerLabel.SetBounds(30, 410, 760, 28);
        _timerLabel.TextAlign = ContentAlignment.MiddleCenter;
        panel.Controls.Add(_timerLabel);

        _answer.SetBounds(180, 447, 430, 42);
        _answer.Font = new Font("Segoe UI", 16F);
        _answer.PlaceholderText = "Type your answer";
        panel.Controls.Add(_answer);

        _submit.SetBounds(300, 499, 190, 46);
        _submit.Text = "SUBMIT ANSWER";
        StyleButton(_submit);
        // Detach before attaching so a second innings never submits twice.
        _submit.Click -= SubmitButtonClick;
        _submit.Click += SubmitButtonClick;
        panel.Controls.Add(_submit);

        _shot.SetBounds(180, 565, 250, 40);
        _shot.DropDownStyle = ComboBoxStyle.DropDownList;
        _shot.Items.Clear();
        _shot.Items.AddRange(Enum.GetNames<ShotType>());
        _shot.SelectedIndex = 1;
        panel.Controls.Add(_shot);

        _playShot.SetBounds(450, 565, 160, 40);
        _playShot.Text = "PLAY SHOT";
        StyleButton(_playShot);
        _playShot.Enabled = false;
        _playShot.Click -= PlayShotButtonClick;
        _playShot.Click += PlayShotButtonClick;
        panel.Controls.Add(_playShot);

        _status.SetBounds(30, 615, 760, 28);
        _status.TextAlign = ContentAlignment.MiddleCenter;
        _status.ForeColor = Color.FromArgb(35, 112, 145);
        panel.Controls.Add(_status);

        // These controls let the bowling side trigger extras; they never use a legal ball.
        _noBall.SetBounds(180, 660, 210, 42);
        _noBall.Text = "BOWLER NO-BALL";
        StyleButton(_noBall);
        _noBall.Click -= NoBallButtonClick;
        _noBall.Click += NoBallButtonClick;
        panel.Controls.Add(_noBall);

        _wide.SetBounds(410, 660, 200, 42);
        _wide.Text = "BOWLER WIDE";
        StyleButton(_wide);
        _wide.Click -= WideButtonClick;
        _wide.Click += WideButtonClick;
        panel.Controls.Add(_wide);

        _content.Controls.Add(panel);
        UpdateScore();
        NextQuestion();
    }

    private void NextQuestion()
    {
        if (_match is null || _match.IsComplete)
        {
            FinishInnings();
            return;
        }

        int currentOver = _match.LegalBalls / 6 + 1;
        int totalOvers = _configuration.OversPerInnings;
        bool battingAdvantage = currentOver <= _configuration.BattingPowerplayOvers;
        bool bowlingAdvantage = _configuration.BowlingPowerplayOvers > 0 &&
            currentOver > totalOvers - _configuration.BowlingPowerplayOvers;
        DifficultyLevel phaseDifficulty = _isBowlingChallenge
            ? battingAdvantage
                ? StepDifficulty(_configuration.Difficulty, 1)
                : bowlingAdvantage
                    ? StepDifficulty(_configuration.Difficulty, -1)
                    : _configuration.Difficulty
            : battingAdvantage
                ? StepDifficulty(_configuration.Difficulty, -1)
                : bowlingAdvantage
                    ? StepDifficulty(_configuration.Difficulty, 1)
                    : _configuration.Difficulty;

        var generatedQuestion = _questions.Create(phaseDifficulty);
        string phaseLabel = battingAdvantage
            ? (_isBowlingChallenge ? "OPPOSITION BATTING POWERPLAY" : "BATTING POWERPLAY")
            : bowlingAdvantage ? "BOWLING POWERPLAY" : "STANDARD OVERS";
        // Use the batting side's selected Playing XI, including when Team B is chasing.
        IReadOnlyList<Player> currentBattingOrder = _currentBattingTeam == _configuration.TeamA
            ? _configuration.PlayingXIA
            : _configuration.PlayingXIB;
        int nextBatterIndex = Math.Min(_match.Wickets + 2, currentBattingOrder.Count - 1);
        string nextBatter = currentBattingOrder.Count == 11
            ? currentBattingOrder[nextBatterIndex].Name
            : "Not selected";
        _currentPhaseDescription = $"{phaseLabel} • {phaseDifficulty} questions • Next in: {nextBatter}";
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
        _status.Text = $"{_currentPhaseDescription} • Solve before the timer ends.";
        _shot.Visible = !_isBowlingChallenge;
        _playShot.Visible = !_isBowlingChallenge;
        _noBall.Enabled = _deliveryRules.NoBallsRemaining > 0;
        _wide.Enabled = true;
        _answer.Focus();
    }

    private static DifficultyLevel StepDifficulty(DifficultyLevel difficulty, int step)
    {
        int next = Math.Clamp((int)difficulty + step, (int)DifficultyLevel.Easy, (int)DifficultyLevel.Expert);
        return (DifficultyLevel)next;
    }

    private void SubmitButtonClick(object? sender, EventArgs e) => CheckAnswer();

    private void PlayShotButtonClick(object? sender, EventArgs e) => PlayShot();

    private void CheckAnswer()
    {
        if (_match is null || _inningsFinished) return;

        if (!int.TryParse(_answer.Text.Trim(), out int entered))
        {
            _status.Text = "Enter a valid whole number.";
            return;
        }

        _timer.Stop();
        _answer.Enabled = false;
        _submit.Enabled = false;

        _noBall.Enabled = false;
        _wide.Enabled = false;
        if (_isBowlingChallenge)
        {
            // Correct bowling calculations take a wicket unless the delivery is a free hit.
            bool wasFreeHit = _deliveryRules.ConsumeFreeHit();
            if (entered == _correctAnswer && wasFreeHit)
            {
                _match.AddDotBall();
                _scorecard?.RecordDotBall();
                _status.Text = "Correct answer, but it is a FREE HIT: no wicket.";
            }
            else if (entered == _correctAnswer)
            {
                _match.AddWicket();
                _scorecard?.RecordWicket("bowled by challenge");
                _status.Text = "Correct bowling plan! WICKET!";
            }
            else
            {
                _match.AddRuns(2);
                _scorecard?.RecordRuns(2);
                _status.Text = $"Incorrect. Answer: {_correctAnswer}. Batter scores 2 runs.";
            }
            UpdateScore();
            NextQuestion();
            return;
        }

        if (entered == _correctAnswer)
        {
            _status.Text = "Correct! Choose your shot.";
            _shot.Enabled = true;
            _playShot.Enabled = true;
        }
        else
        {
            bool wasFreeHit = _deliveryRules.ConsumeFreeHit();
            if (wasFreeHit)
            {
                // A wrong answer on a free hit is a dot ball, never a wicket.
                _match.AddDotBall();
                _scorecard?.RecordDotBall();
                _status.Text = $"Incorrect. The answer was {_correctAnswer}. FREE HIT: no wicket.";
            }
            else
            {
                _status.Text = $"Incorrect. The answer was {_correctAnswer}. WICKET!";
                _match.AddWicket();
                _scorecard?.RecordWicket("maths mistake");
            }
            UpdateScore();
            NextQuestion();
        }
    }

    private void PlayShot()
    {
        if (_match is null || _inningsFinished || !_playShot.Enabled) return;

        ShotType shot = Enum.Parse<ShotType>(
            _shot.SelectedItem?.ToString() ?? nameof(ShotType.Normal));

        // Batter and bowler skill ratings influence shot success and wicket risk.
        ShotOutcome outcome = ShotResolver.Resolve(shot, _scorecard?.Striker, _scorecard?.CurrentBowler);
        bool wasFreeHit = _deliveryRules.ConsumeFreeHit();
        if (outcome.IsWicket && !wasFreeHit)
        {
            _match.AddWicket();
            _scorecard?.RecordWicket("failed shot");
        }
        else if (outcome.IsWicket)
        {
            // A failed shot on a free hit cannot dismiss the batter; it becomes a dot ball.
            _match.AddDotBall();
            _scorecard?.RecordDotBall();
        }
        else
        {
            _match.AddRuns(outcome.Runs);
            _scorecard?.RecordRuns(outcome.Runs);
        }

        _status.Text = outcome.Description;
        UpdateScore();
        NextQuestion();
    }

    private void TimerTick(object? sender, EventArgs e)
    {
        if (_match is null || _inningsFinished) return;

        _secondsLeft--;
        UpdateTimerLabel();
        if (_secondsLeft > 0) return;

        _timer.Stop();
        _deliveryRules.ConsumeFreeHit();
        if (_isBowlingChallenge)
        {
            _match.AddRuns(1);
            _scorecard?.RecordRuns(1);
            _status.Text = "Time is up! Batter gets 1 run.";
        }
        else
        {
            _match.AddDotBall();
            _scorecard?.RecordDotBall();
            _status.Text = "Time is up! Dot ball.";
        }
        UpdateScore();
        NextQuestion();
    }

    /// <summary>Registers a no-ball extra and makes the next delivery a free hit.</summary>
    private void NoBallButtonClick(object? sender, EventArgs e)
    {
        if (_match is null || _inningsFinished || !_noBall.Enabled) return;
        _timer.Stop();
        if (!_deliveryRules.TryRegisterNoBall())
        {
            _status.Text = "No no-ball chances remain in this innings.";
            _noBall.Enabled = false;
            return;
        }

        _match.AddNoBall();
        _scorecard?.RecordNoBall();
        _status.Text = "NO-BALL! +1 extra run. The next delivery is a FREE HIT.";
        UpdateScore();
        NextQuestion();
    }

    /// <summary>Registers a wide extra and repeats the same question because no legal ball was bowled.</summary>
    private void WideButtonClick(object? sender, EventArgs e)
    {
        if (_match is null || _inningsFinished || !_wide.Enabled) return;
        _match.AddWide();
        _scorecard?.RecordWide();
        _status.Text = "WIDE! +1 extra run. The delivery does not count; try this question again.";
        UpdateScore();
        _secondsLeft = _configuration.QuestionTimeSeconds;
        UpdateTimerLabel();
        _timer.Start();
    }

    private void UpdateTimerLabel() =>
        _timerLabel.Text = $"Time remaining: {_secondsLeft}s";

    private void UpdateScore()
    {
        if (_match is null) return;

        // Keep the live match engine and detailed player scorecard in sync.
        if (_scorecard is not null && !_scorecard.Matches(_match))
            _status.Text = "SCORING SYNC WARNING: innings total and player scorecard do not match.";

        _score.Text =
            $"{_match.Runs}/{_match.Wickets}  |  Overs {_match.OversText}  |  RR {_match.RunRate}  |  Extras {_match.Extras}";
        _battersAtCrease.Text = _scorecard is null
            ? string.Empty
            : $"STRIKER: {_scorecard.Striker?.Player.Name ?? "All out"}  |  NON-STRIKER: {_scorecard.NonStriker?.Player.Name ?? "—"}  |  BOWLER: {_scorecard.CurrentBowler?.Player.Name ?? "—"}";

        if (_isSecondInnings)
        {
            _targetInfo.Text =
                $"TARGET: {_match.Target}  |  NEED: {_match.RunsRequired} FROM {_match.BallsRemaining} BALLS  |  RRR: {_match.RequiredRunRate}";
        }
    }

    private void FinishInnings()
    {
        if (_inningsFinished || _match is null) return;

        _inningsFinished = true;
        _timer.Stop();

        if (!_isSecondInnings)
        {
            // Save the first innings before creating a fresh engine for the chase.
            _firstInningsRuns = _match.Runs;
            _firstInningsWickets = _match.Wickets;
            _firstInningsOvers = _match.OversText;
            _firstInningsScorecardText = _scorecard?.BuildSummary() ?? string.Empty;
            ShowInningsBreak();
            return;
        }

        ShowMatchResult();
    }

    private void ShowInningsBreak()
    {
        if (_firstInningsTeam is null || _chasingTeam is null) return;

        int target = _firstInningsRuns + 1;
        _content.Controls.Clear();
        var panel = CreateCard();
        panel.Controls.Add(Heading("INNINGS BREAK", 28, 24));
        panel.Controls.Add(Heading($"{_firstInningsTeam.Name}: {_firstInningsRuns}/{_firstInningsWickets}", 112, 22));
        panel.Controls.Add(Heading($"Overs: {_firstInningsOvers}", 165, 16));
        panel.Controls.Add(Heading($"{_chasingTeam.Name} need {target} runs to win", 225, 20));
        panel.Controls.Add(Heading($"Target: {target}  •  Overs: {_configuration.OversPerInnings}", 275, 16));
        var scorecard = MakeScorecardBox(_firstInningsScorecardText, 325, 760, 280);
        panel.Controls.Add(scorecard);

        var chase = MakeButton("START SECOND INNINGS", 640, 56);
        chase.Click += (_, _) => StartSecondInnings();
        panel.Controls.Add(chase);

        var cancel = MakeButton("ABANDON LEVEL / BACK TO LEVELS", 710, 48);
        cancel.Click += (_, _) => ShowLevelSelection();
        panel.Controls.Add(cancel);

        _content.Controls.Add(panel);
    }

    private void ShowMatchResult()
    {
        if (_firstInningsTeam is null || _chasingTeam is null || _match is null) return;

        MatchResult matchResult = MatchResultCalculator.Calculate(
            _firstInningsTeam.Name,
            _chasingTeam.Name,
            _firstInningsRuns,
            _match.Runs,
            _match.Wickets,
            _match.Target);
        string result = matchResult.Summary;
        string winnerLine = matchResult.WinnerLine;

        // Completing both innings marks this campaign level as completed, regardless of result.
        IReadOnlyList<MatchLevelDefinition> campaignLevels = MatchLevelCatalog.GetLevels()
            .OrderBy(level => level.LevelNumber).ToList();
        IReadOnlySet<int> completedBefore = LevelProgressStore.GetCompletedLevels();
        int unlockedBefore = LevelProgressStore.GetUnlockedCount(
            campaignLevels.Select(level => level.LevelNumber).ToArray(), completedBefore);
        if (_selectedLevel is not null) LevelProgressStore.MarkCompleted(_selectedLevel.LevelNumber);
        IReadOnlySet<int> completedAfter = LevelProgressStore.GetCompletedLevels();
        int unlockedAfter = LevelProgressStore.GetUnlockedCount(
            campaignLevels.Select(level => level.LevelNumber).ToArray(), completedAfter);
        string campaignMessage = unlockedAfter > unlockedBefore
            ? "NEXT FIVE LEVELS UNLOCKED!"
            : BuildCampaignProgressText(campaignLevels, completedAfter, unlockedAfter);

        _content.Controls.Clear();
        var panel = CreateCard();
        panel.Controls.Add(Heading($"LEVEL {_selectedLevel?.LevelNumber:00} COMPLETE", 24, 25));
        panel.Controls.Add(Heading(result, 105, 22));
        panel.Controls.Add(Heading($"Winner: {winnerLine}", 165, 18));
        if (_isChallengeMode && _challengeSituation is not null)
        {
            panel.Controls.Add(Heading(
                $"CHALLENGE TARGET: {_challengeSituation.Target}  •  START: {_challengeSituation.CurrentRuns}/{_challengeSituation.WicketsLost}",
                230, 15));
            panel.Controls.Add(Heading(
                $"{_chasingTeam.Name}: {_match.Runs}/{_match.Wickets} ({_match.OversText})",
                275, 15));
        }
        else
        {
            panel.Controls.Add(Heading(
                $"{_firstInningsTeam.Name}: {_firstInningsRuns}/{_firstInningsWickets} ({_firstInningsOvers})",
                230, 15));
            panel.Controls.Add(Heading(
                $"{_chasingTeam.Name}: {_match.Runs}/{_match.Wickets} ({_match.OversText})",
                275, 15));
        }
        panel.Controls.Add(Heading(campaignMessage, 305, 13));
        string completeScorecards = _isChallengeMode
            ? $"CHALLENGE SITUATION — {_chasingTeam.Name}{Environment.NewLine}{_scorecard?.BuildSummary()}"
            : $"FIRST INNINGS — {_firstInningsTeam.Name}{Environment.NewLine}{_firstInningsScorecardText}{Environment.NewLine}{Environment.NewLine}SECOND INNINGS — {_chasingTeam.Name}{Environment.NewLine}{_scorecard?.BuildSummary()}";
        panel.Controls.Add(MakeScorecardBox(completeScorecards, 340, 760, 265));

        var again = MakeButton("BACK TO LEVELS", 650, 56);
        again.Click += (_, _) => ShowLevelSelection();
        panel.Controls.Add(again);
        _content.Controls.Add(panel);
    }

    /// <summary>Creates a read-only, scrollable scorecard for innings and match summaries.</summary>
    private static TextBox MakeScorecardBox(string text, int top, int width, int height)
    {
        return new TextBox
        {
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Both,
            WordWrap = false,
            Font = new Font("Consolas", 9F),
            BackColor = Color.FromArgb(248, 250, 252),
            ForeColor = Color.FromArgb(35, 49, 66),
            Bounds = new Rectangle(30, top, width, height),
            Text = text
        };
    }

    private Panel CreateCard()
    {
        return new Panel
        {
            Size = new Size(820, 900),
            BackColor = Color.FromArgb(255, 255, 255),
            Anchor = AnchorStyles.None,
            Left = Math.Max(0, (_content.ClientSize.Width - 820) / 2),
            Top = Math.Max(0, (_content.ClientSize.Height - 900) / 2)
        };
    }

    private static Label Heading(string text, int top, float size) => new()
    {
        Text = text,
        Left = 30,
        Top = top,
        Width = 760,
        Height = 48,
        Font = new Font("Segoe UI", size, FontStyle.Bold),
        ForeColor = Color.FromArgb(35, 49, 66),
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
            ForeColor = Color.FromArgb(35, 49, 66),
            TextAlign = ContentAlignment.MiddleLeft
        });

        input.SetBounds(320, top, 390, 38);
        input.Font = new Font("Segoe UI", 12F);
        if (input is ComboBox combo)
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
        panel.Controls.Add(input);
    }

    private static Button MakeButton(string text, int top, int height)
    {
        var button = new Button
        {
            Text = text,
            Left = 220,
            Top = top,
            Width = 380,
            Height = height
        };
        StyleButton(button);
        return button;
    }

    private static void StyleButton(Button button)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.BackColor = Color.FromArgb(45, 132, 112);
        button.ForeColor = Color.White;
        button.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        button.Cursor = Cursors.Hand;
    }

    /// <summary>Stop the countdown cleanly when the user closes the game window.</summary>
    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _timer.Stop();
        _timer.Dispose();
        base.OnFormClosed(e);
    }
}
