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
    private readonly AcademicQuestionBank _questions = new();
    private MatchEngine? _match;
    private MatchConfiguration _configuration = new();

    // Match-level state is retained between the first and second innings.
    private Team? _firstInningsTeam;
    private Team? _chasingTeam;
    private int _firstInningsRuns;
    private int _firstInningsWickets;
    private string _firstInningsOvers = "0.0";
    private bool _isSecondInnings;
    private bool _isChallengeMode;
    private ChallengeSituation? _challengeSituation;
    private bool _isBowlingChallenge;

    private MathQuestion? _currentQuestion;
    private int _secondsLeft;
    // Saved seconds from quick answers form a shared time bank for later questions.
    private int _timeBankSeconds;
    private int _bowlingQuestionCount;
    private bool _inningsFinished;
    private readonly System.Windows.Forms.Timer _timer = new();

    private readonly ComboBox _teamA = new();
    private readonly ComboBox _teamB = new();
    private readonly ComboBox _difficulty = new();
    private readonly NumericUpDown _overs = new();
    private readonly Label _status = new();
    private readonly Label _question = new();
    private readonly Label _timerLabel = new();
    private readonly Label _score = new();
    private readonly Label _targetInfo = new();
    private readonly Button[] _optionButtons = Enumerable.Range(0, 4).Select(_ => new Button()).ToArray();
    private readonly Button _skipQuestion = new();
    private readonly Label _questionMeta = new();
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
        // Keep the three information rows separate from the level grid.
        // The previous fixed positions overlapped the batch text with the first row of buttons.
        panel.Controls.Add(Heading("SELECT A LEVEL", 12, 25));
        panel.Controls.Add(Heading($"Completed: {completed.Count}/{levels.Count}    •    Unlocked: {unlockedCount}/{levels.Count}", 58, 13));
        panel.Controls.Add(Heading(BuildCampaignProgressText(levels, completed, unlockedCount), 98, 11));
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
                Bounds = new Rectangle(55 + column * 365, 150 + row * 110, 340, 82),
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
        var start = MakeButton("START CHALLENGE", 490, 54);
        start.Click += (_, _) => BeginToss();
        panel.Controls.Add(start);
        var back = MakeButton("BACK TO LEVELS", 560, 46);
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

        _configuration = new MatchConfiguration
        {
            TeamA = first,
            TeamB = second,
            Difficulty = Enum.Parse<DifficultyLevel>(
                _difficulty.SelectedItem?.ToString() ?? nameof(DifficultyLevel.Hard)),
            OversPerInnings = (int)_overs.Value,
            QuestionTimeSeconds = 60,
            BattingPowerplayOvers = 0,
            BowlingPowerplayOvers = 0
        };

        // Level 11 uses its complete five-phase match plan; other levels keep their preset challenge.
        if (_selectedLevel?.LevelNumber == 11)
        {
            _isBowlingChallenge = true;
            _isSecondInnings = false;
            _isChallengeMode = true;
            _timeBankSeconds = 0;
            StartFirstInnings(first, second);
            return;
        }

        // Player selection is intentionally removed: this is a question-first game.
        // The selected level already defines the batting side and the exact match situation.
        StartChallenge(first, second);
    }

    /// <summary>Starts directly from the selected level's defined chase situation.</summary>
    private void StartChallenge(Team batting, Team bowling)
    {
        if (_challengeSituation is null) return;

        _timeBankSeconds = 0;
        _firstInningsTeam = bowling;
        _chasingTeam = batting;
        _firstInningsRuns = _challengeSituation.Target - 1;
        _firstInningsWickets = 0;
        _firstInningsOvers = "Challenge target";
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
        _bowlingQuestionCount = 0;
        bool isMultiPhaseLevel = _selectedLevel?.LevelNumber == 11;
        int startingRuns = _isChallengeMode && !isMultiPhaseLevel && _challengeSituation is not null
            ? _challengeSituation.CurrentRuns : 0;
        int startingWickets = _isChallengeMode && !isMultiPhaseLevel && _challengeSituation is not null
            ? _challengeSituation.WicketsLost : 0;
        int startingBalls = _isChallengeMode && !isMultiPhaseLevel && _challengeSituation is not null
            ? _challengeSituation.BallsBowled : 0;

        if (isMultiPhaseLevel)
            _isBowlingChallenge = !_isSecondInnings;
        _match = new MatchEngine(_configuration.OversPerInnings, startingRuns, startingWickets, startingBalls);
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

        _score.Text = "0/0";
        _score.SetBounds(30, 95, 760, 48);
        _score.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
        _score.ForeColor = Color.FromArgb(30, 116, 165);
        _score.TextAlign = ContentAlignment.MiddleCenter;
        panel.Controls.Add(_score);

        _targetInfo.SetBounds(30, 150, 760, 34);
        _targetInfo.TextAlign = ContentAlignment.MiddleCenter;
        _targetInfo.ForeColor = Color.FromArgb(35, 112, 145);
        _targetInfo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _targetInfo.Text = _isSecondInnings
            ? $"TARGET: {_match.Target}  |  NEED: {_match.RunsRequired} RUNS"
            : $"{_configuration.OversPerInnings}-OVER MATCH";
        panel.Controls.Add(_targetInfo);

        _question.SetBounds(50, 245, 720, 90);
        _question.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
        _question.TextAlign = ContentAlignment.MiddleCenter;
        panel.Controls.Add(_question);

        _timerLabel.SetBounds(50, 350, 720, 38);
        _timerLabel.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _timerLabel.TextAlign = ContentAlignment.MiddleCenter;
        panel.Controls.Add(_timerLabel);

        _questionMeta.SetBounds(50, 390, 720, 28);
        _questionMeta.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _questionMeta.ForeColor = Color.FromArgb(90, 105, 120);
        _questionMeta.TextAlign = ContentAlignment.MiddleCenter;
        panel.Controls.Add(_questionMeta);

        // Four large MCQ buttons replace the old numeric-only answer textbox.
        for (int index = 0; index < _optionButtons.Length; index++)
        {
            Button option = _optionButtons[index];
            option.Tag = index;
            option.SetBounds(index % 2 == 0 ? 75 : 425, 435 + (index / 2) * 82, 320, 66);
            option.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            option.TextAlign = ContentAlignment.MiddleCenter;
            StyleButton(option);
            option.Click -= OptionButtonClick;
            option.Click += OptionButtonClick;
            panel.Controls.Add(option);
        }

        _skipQuestion.SetBounds(300, 610, 220, 48);
        _skipQuestion.Text = "SKIP QUESTION";
        StyleButton(_skipQuestion);
        _skipQuestion.Click -= SkipQuestionClick;
        _skipQuestion.Click += SkipQuestionClick;
        panel.Controls.Add(_skipQuestion);

        _status.SetBounds(50, 675, 720, 48);
        _status.Font = new Font("Segoe UI", 12F);
        _status.TextAlign = ContentAlignment.MiddleCenter;
        _status.ForeColor = Color.FromArgb(35, 112, 145);
        panel.Controls.Add(_status);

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

        // Pull one shuffled MCQ. No question repeats until the complete 400-item bank is used.
        _currentQuestion = _questions.GetNextQuestion(
            _configuration.Difficulty,
            _isBowlingChallenge,
            _selectedLevel?.LevelNumber == 11 && _isSecondInnings && _match.RunsRequired <= 24);
        if (_currentQuestion is null) return;

        _question.Text = _currentQuestion.Prompt;
        _question.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
        _questionMeta.Text =
            $"{_currentQuestion.Subject}  •  {_currentQuestion.Difficulty}  •  " +
            $"QUESTION {_questions.UsedQuestions}/{_questions.TotalQuestions}  •  " +
            $"POSSIBLE RUNS: {_currentQuestion.RunsOnCorrectAnswer}";
        for (int index = 0; index < _optionButtons.Length; index++)
        {
            _optionButtons[index].Text = $"{(char)('A' + index)}.  {_currentQuestion.Options[index]}";
            _optionButtons[index].Enabled = true;
        }
        _skipQuestion.Enabled = true;
        _secondsLeft = _configuration.QuestionTimeSeconds;
        UpdateTimerLabel();
        _timer.Start();
        _status.Text = _selectedLevel?.LevelNumber == 11
            ? GetLevelElevenStageDescription()
            : "Choose the correct option. Numerical and conceptual questions are mixed.";
    }

    private void OptionButtonClick(object? sender, EventArgs e)
    {
        if (sender is Button { Tag: int optionIndex })
            SubmitSelectedOption(optionIndex);
    }

    private void SubmitSelectedOption(int selectedOptionIndex)
    {
        if (_currentQuestion is null || _match is null || _inningsFinished) return;
        CheckAnswer(selectedOptionIndex);
    }

    private void CheckAnswer(int selectedOptionIndex)
    {
        if (_match is null || _inningsFinished || _currentQuestion is null) return;
        bool isCorrect = _currentQuestion.IsCorrect(selectedOptionIndex);

        _timer.Stop();
        // Any unused part of the 60-second question allowance is saved for later.
        if (_secondsLeft > 0)
            _timeBankSeconds += _secondsLeft;
        _secondsLeft = 0;
        SetQuestionControlsEnabled(false);

        if (_isBowlingChallenge)
        {
            if (isCorrect)
            {
                _match.AddWicket();
                
                _status.Text = "Correct answer! WICKET!";
            }
            else
            {
                _match.AddRuns(2);
                
                _status.Text = $"Not quite. Correct option: {_currentQuestion.Options[_currentQuestion.CorrectOptionIndex]}. +2 runs to batting side.";
            }
        }
        else if (isCorrect)
        {
            // The bank assigns single, double, four or six scoring value to each MCQ.
            int runs = _currentQuestion.RunsOnCorrectAnswer;
            _match.AddRuns(runs);
            _status.Text = $"Correct answer! +{runs} runs.";
        }
        else
        {
            _match.AddWicket();
            
            _status.Text = $"Incorrect. Correct option: {_currentQuestion.Options[_currentQuestion.CorrectOptionIndex]}. WICKET!";
        }

        // A bowling answer already consumes its delivery; add one simulated dot ball
        // so a single harder question accounts for exactly two legal balls.
        CompleteBowlingQuestionDelivery();
        if (AdvanceLevelElevenPhaseIfNeeded())
            return;

        UpdateScore();
        NextQuestion();
    }

    private void SetQuestionControlsEnabled(bool enabled)
    {
        foreach (Button option in _optionButtons)
            option.Enabled = enabled;
        _skipQuestion.Enabled = enabled;
    }

    private void SkipQuestionClick(object? sender, EventArgs e) => SkipQuestion();

    /// <summary>Skipping consumes the current ball without revealing or scoring the answer.</summary>
    private void SkipQuestion()
    {
        if (_match is null || _inningsFinished || _currentQuestion is null) return;
        _timer.Stop();
        SetQuestionControlsEnabled(false);

        if (_isBowlingChallenge)
        {
            _match.AddRuns(1);
            _status.Text = "Question skipped. Batting side receives 1 run.";
        }
        else
        {
            _match.AddDotBall();
            _status.Text = "Question skipped. Dot ball — no runs and no wicket.";
        }

        CompleteBowlingQuestionDelivery();
        if (AdvanceLevelElevenPhaseIfNeeded()) return;
        UpdateScore();
        NextQuestion();
    }

    /// <summary>
    /// One bowling MCQ represents a two-ball tactical challenge: the player's
    /// answer resolves one delivery and the second delivery is simulated as a dot ball.
    /// This halves bowling-question volume while preserving the innings' legal-ball count.
    /// </summary>
    private void CompleteBowlingQuestionDelivery()
    {
        if (!_isBowlingChallenge || _match is null || _match.IsComplete) return;
        _bowlingQuestionCount++;
        _match.AddDotBall();
    }

    private void TimerTick(object? sender, EventArgs e)
    {
        if (_match is null || _inningsFinished) return;

        // First consume the current question's 60-second allowance, then spend
        // saved time from earlier quick answers as overtime.
        if (_secondsLeft > 0)
            _secondsLeft--;
        else if (_timeBankSeconds > 0)
            _timeBankSeconds--;
        else
        {
            ResolveTimedOutQuestion();
            return;
        }

        UpdateTimerLabel();
        if (_secondsLeft > 0 || _timeBankSeconds > 0) return;

        ResolveTimedOutQuestion();
    }

    /// <summary>Applies the existing timeout scoring when both base and saved time are exhausted.</summary>
    private void ResolveTimedOutQuestion()
    {
        if (_match is null || _inningsFinished) return;
        _timer.Stop();
        SetQuestionControlsEnabled(false);
        if (_isBowlingChallenge)
        {
            _match.AddRuns(1);
            
            _status.Text = $"Time is up. Correct option: {_currentQuestion?.Options[_currentQuestion.CorrectOptionIndex]}. +1 run.";
        }
        else
        {
            _match.AddDotBall();
            
            _status.Text = $"Time is up. Correct option: {_currentQuestion?.Options[_currentQuestion.CorrectOptionIndex]}. No runs.";
        }

        // Bowling timeouts also represent two legal balls, just like answered or skipped questions.
        CompleteBowlingQuestionDelivery();
        if (AdvanceLevelElevenPhaseIfNeeded())
            return;

        UpdateScore();
        NextQuestion();
    }

    /// <summary>
    /// Runs the two planned fast-forward sections in Level 11 while preserving
    /// every run and wicket earned by the player's answers.
    /// </summary>
    private bool AdvanceLevelElevenPhaseIfNeeded()
    {
        if (_selectedLevel?.LevelNumber != 11 || _match is null || _match.IsComplete)
            return false;

        if (!_isSecondInnings && _match.Wickets >= 4)
        {
            // India reached the fourth wicket: simulate the remainder of its 20-over innings.
            _match.FastForwardTo(
                Math.Max(_match.Runs, 151),
                Math.Max(_match.Wickets, 7),
                120);
            UpdateScore();
            FinishInnings();
            return true;
        }

        if (_isSecondInnings && _match.LegalBalls >= 12 && _match.LegalBalls < 102)
        {
            // Skip the middle overs, but leave a live 18-ball chase within 24 runs of the target.
            int pressureScore = Math.Max(_match.Runs, _match.Target - 24);
            _match.FastForwardTo(
                Math.Min(_match.Target - 1, pressureScore),
                Math.Max(_match.Wickets, 2),
                102);
            UpdateScore();
            NextQuestion();
            return true;
        }

        return false;
    }

    /// <summary>Describes the currently active Level 11 phase to the player.</summary>
    private string GetLevelElevenStageDescription()
    {
        if (_match is null) return string.Empty;

        MatchChallengePlan plan = MatchChallengePlanCatalog.GetForLevel(11);
        int inningsNumber = _isSecondInnings ? 2 : 1;
        ChallengeStageDecision decision = MatchChallengePlanCatalog.Resolve(
            plan,
            inningsNumber,
            _match.LegalBalls,
            _match.Wickets,
            _isSecondInnings ? _match.RunsRequired : 0,
            _match.IsComplete);

        return decision.Stage?.Description ?? "Match simulation";
    }

    private void UpdateTimerLabel()
    {
        _timerLabel.Text = _secondsLeft > 0
            ? $"QUESTION TIME: {_secondsLeft}s  •  SAVED TIME: {_timeBankSeconds}s"
            : $"EXTRA TIME: {_timeBankSeconds}s";
    }

    private void UpdateScore()
    {
        if (_match is null) return;

        _score.Text =
            $"{_match.Runs}/{_match.Wickets}  •  OVER {_match.OversText}";

        if (_isSecondInnings)
        {
            _targetInfo.Text =
                $"TARGET: {_match.Target}  |  NEED: {_match.RunsRequired} RUNS  |  BALLS LEFT: {_match.BallsRemaining}";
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
        var chase = MakeButton("START SECOND INNINGS", 370, 56);
        chase.Click += (_, _) => StartSecondInnings();
        panel.Controls.Add(chase);

        var cancel = MakeButton("BACK TO LEVELS", 445, 48);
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

        // A level is passed only when the player's side (the chasing side) wins.
        // Merely finishing both innings must never unlock the next campaign batch.
        bool levelPassed = string.Equals(
            matchResult.WinnerLine, _chasingTeam.Name, StringComparison.OrdinalIgnoreCase);

        IReadOnlyList<MatchLevelDefinition> campaignLevels = MatchLevelCatalog.GetLevels()
            .OrderBy(level => level.LevelNumber).ToList();
        IReadOnlySet<int> completedBefore = LevelProgressStore.GetCompletedLevels();
        int unlockedBefore = LevelProgressStore.GetUnlockedCount(
            campaignLevels.Select(level => level.LevelNumber).ToArray(), completedBefore);
        if (levelPassed && _selectedLevel is not null)
            LevelProgressStore.MarkCompleted(_selectedLevel.LevelNumber);
        IReadOnlySet<int> completedAfter = LevelProgressStore.GetCompletedLevels();
        int unlockedAfter = LevelProgressStore.GetUnlockedCount(
            campaignLevels.Select(level => level.LevelNumber).ToArray(), completedAfter);
        string campaignMessage = levelPassed && unlockedAfter > unlockedBefore
            ? "NEXT FIVE LEVELS UNLOCKED!"
            : BuildCampaignProgressText(campaignLevels, completedAfter, unlockedAfter);

        _content.Controls.Clear();
        var panel = CreateCard();
        panel.Controls.Add(Heading(
            levelPassed
                ? $"LEVEL {_selectedLevel?.LevelNumber:00} PASSED"
                : $"LEVEL {_selectedLevel?.LevelNumber:00} NOT PASSED",
            24, 25));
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
        var again = MakeButton("BACK TO LEVELS", 390, 56);
        again.Click += (_, _) => ShowLevelSelection();
        panel.Controls.Add(again);
        _content.Controls.Add(panel);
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
