using MathStrikeCricket.Models;

namespace MathStrikeCricket.Forms;

/// <summary>
/// Presents a single preset match situation. This form is intentionally presentation-only:
/// match data lives in MatchScenario, so the same scenario can be tested without opening WinForms.
/// </summary>
public sealed class MatchConditionsForm : Form
{
    private readonly MatchScenario _scenario;

    public MatchConditionsForm(MatchScenario scenario)
    {
        _scenario = scenario ?? throw new ArgumentNullException(nameof(scenario));
        _scenario.Validate();

        Text = $"Match Conditions - Level {_scenario.LevelNumber}";
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(1050, 760);
        Size = new Size(1180, 850);
        BackColor = Color.FromArgb(239, 246, 250);
        ForeColor = Color.FromArgb(38, 53, 68);
        Font = new Font("Segoe UI", 9.5F);

        BuildInterface();
    }

    /// <summary>Builds the clean, image-free match situation layout.</summary>
    private void BuildInterface()
    {
        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 82,
            BackColor = Color.FromArgb(220, 239, 249),
            Padding = new Padding(24, 12, 24, 10)
        };
        header.Controls.Add(new Label
        {
            Text = $"LEVEL {_scenario.LevelNumber:00}   |   {_scenario.MatchTitle.ToUpperInvariant()}",
            Dock = DockStyle.Top,
            Height = 34,
            Font = new Font("Segoe UI", 18F, FontStyle.Bold),
            ForeColor = Color.FromArgb(31, 99, 139),
            TextAlign = ContentAlignment.MiddleLeft
        });
        header.Controls.Add(new Label
        {
            Text = $"{_scenario.Tournament}  •  {_scenario.MatchYear}  •  {_scenario.BattingTeamName} batting against {_scenario.BowlingTeamName}" +
                   (string.IsNullOrWhiteSpace(_scenario.HistoricalResult) ? string.Empty : $"  •  {_scenario.HistoricalResult}"),
            Dock = DockStyle.Bottom,
            Height = 25,
            ForeColor = Color.FromArgb(75, 91, 105)
        });

        var content = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(18),
            ColumnCount = 2,
            RowCount = 3,
            BackColor = BackColor
        };
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        content.RowStyles.Add(new RowStyle(SizeType.Absolute, 132));
        content.RowStyles.Add(new RowStyle(SizeType.Percent, 62));
        content.RowStyles.Add(new RowStyle(SizeType.Percent, 38));

        content.Controls.Add(BuildSituationPanel(), 0, 0);
        content.SetColumnSpan(content.GetControlFromPosition(0, 0)!, 2);
        content.Controls.Add(BuildInningsTabs(), 0, 1);
        content.SetColumnSpan(content.GetControlFromPosition(0, 1)!, 2);
        content.Controls.Add(BuildShotRequirementsPanel(), 0, 2);
        content.Controls.Add(BuildQuestionPanel(), 1, 2);

        Controls.Add(content);
        Controls.Add(header);
    }

    /// <summary>Shows both historical innings in separate tabs, each with batting and bowling figures.</summary>
    private Control BuildInningsTabs()
    {
        var tabs = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F) };
        tabs.TabPages.Add(BuildInningsTab(
            $"FIRST INNINGS  •  {_scenario.FirstInningsRuns}/{_scenario.FirstInningsWickets}  •  {_scenario.FirstInningsOvers} overs  •  Extras {_scenario.FirstInningsExtras}",
            _scenario.FirstInningsBattingScorecard, _scenario.FirstInningsBowlingScorecard));
        tabs.TabPages.Add(BuildInningsTab(
            $"CHASE INNINGS  •  {_scenario.CurrentRuns}/{_scenario.CurrentWickets}  •  {_scenario.CompletedOvers}.{_scenario.BallsInCurrentOver} overs  •  Extras {_scenario.SecondInningsExtras}",
            _scenario.BattingScorecard, _scenario.BowlingScorecard));
        return tabs;
    }

    private TabPage BuildInningsTab(
        string title,
        IReadOnlyList<ScenarioPlayerLine> batting,
        IReadOnlyList<ScenarioPlayerLine> bowling)
    {
        var page = new TabPage(title) { BackColor = Color.FromArgb(239, 246, 250), Padding = new Padding(5) };
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = page.BackColor };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        layout.Controls.Add(BuildScorecardPanel("BATTING SCORECARD", batting, true), 0, 0);
        layout.Controls.Add(BuildScorecardPanel("BOWLING SCORECARD", bowling, false), 1, 0);
        page.Controls.Add(layout);
        return page;
    }

    private Control BuildSituationPanel()
    {
        var panel = MakePanel(Color.White);
        var title = MakeTitle("MATCH SITUATION");
        title.SetBounds(16, 10, 250, 24);
        panel.Controls.Add(title);

        var score = new Label
        {
            Text = $"{_scenario.CurrentRuns}/{_scenario.CurrentWickets}",
            Bounds = new Rectangle(18, 39, 220, 55),
            Font = new Font("Segoe UI", 29F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 116, 165),
            TextAlign = ContentAlignment.MiddleLeft
        };
        panel.Controls.Add(score);

        string[] facts =
        [
            $"Target: {_scenario.TargetRuns}",
            $"Runs required: {_scenario.RunsRequired}",
            $"Overs left: {_scenario.BallsRemaining / 6}.{_scenario.BallsRemaining % 6}",
            $"Wickets left: {_scenario.WicketsRemaining}",
            $"Required RR: {_scenario.RequiredRunRate:0.00}"
        ];

        var factsPanel = new FlowLayoutPanel
        {
            Bounds = new Rectangle(260, 43, 820, 58),
            WrapContents = true,
            AutoScroll = false,
            BackColor = Color.Transparent
        };
        foreach (string fact in facts)
        {
            var chip = new Label
            {
                Text = fact,
                AutoSize = true,
                Padding = new Padding(10, 8, 10, 8),
                Margin = new Padding(4),
                BackColor = Color.FromArgb(255, 246, 207),
                ForeColor = Color.FromArgb(92, 75, 25),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            factsPanel.Controls.Add(chip);
        }
        panel.Controls.Add(factsPanel);
        return panel;
    }

    private Control BuildScorecardPanel(string title, IReadOnlyList<ScenarioPlayerLine> players, bool batting)
    {
        var panel = MakePanel(Color.White);
        var heading = MakeTitle(title);
        heading.Dock = DockStyle.Top;
        heading.Height = 34;
        panel.Controls.Add(heading);

        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            RowHeadersVisible = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            GridColor = Color.FromArgb(226, 233, 238),
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            EnableHeadersVisualStyles = false
        };
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(229, 241, 247);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(42, 69, 88);
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(218, 239, 226);
        grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(35, 53, 44);

        if (batting)
        {
            grid.Columns.Add("player", "Batter");
            grid.Columns.Add("runs", "R");
            grid.Columns.Add("balls", "B");
            grid.Columns.Add("fours", "4s");
            grid.Columns.Add("sixes", "6s");
            grid.Columns.Add("sr", "SR");
            grid.Columns.Add("status", "Dismissal");
        }
        else
        {
            grid.Columns.Add("player", "Bowler");
            grid.Columns.Add("overs", "Overs");
            grid.Columns.Add("maidens", "M");
            grid.Columns.Add("runs", "Runs");
            grid.Columns.Add("wickets", "W");
            grid.Columns.Add("wides", "Wd");
            grid.Columns.Add("noballs", "Nb");
        }

        foreach (ScenarioPlayerLine player in players)
        {
            if (batting)
                grid.Rows.Add(player.PlayerName, player.Runs, player.Balls, player.Fours, player.Sixes,
                    player.StrikeRate, player.IsOut ? player.Dismissal : "not out");
            else
                grid.Rows.Add(player.PlayerName, player.OversText, player.Maidens, player.RunsConceded, player.Wickets, player.Wides, player.NoBalls);
        }

        if (players.Count == 0)
        {
            if (batting)
                grid.Rows.Add("Scorecard data not set", "—", "—", "—", "—", "—", "—");
            else
                grid.Rows.Add("Scorecard data not set", "—", "—", "—", "—", "—", "—");
        }

        panel.Controls.Add(grid);
        return panel;
    }

    private Control BuildShotRequirementsPanel()
    {
        var panel = MakePanel(Color.White);
        var heading = MakeTitle("SHOT REQUIREMENTS");
        heading.Dock = DockStyle.Top;
        heading.Height = 34;
        panel.Controls.Add(heading);

        var list = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 0,
            Padding = new Padding(10, 2, 10, 8),
            BackColor = Color.White
        };
        list.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        list.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 29));
        list.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 29));

        AddRequirementRow(list, "Shot", "Needed", "Questions", true);
        foreach (ShotRequirement requirement in _scenario.ShotRequirements)
            AddRequirementRow(list, requirement.ShotType.ToString(), requirement.RequiredCount.ToString(),
                requirement.AvailableQuestions.ToString(), false);

        panel.Controls.Add(list);
        var footer = new Label
        {
            Text = $"Dot balls available through Skip  •  No-ball chances: {_scenario.NoBallChances}",
            Dock = DockStyle.Bottom,
            Height = 27,
            ForeColor = Color.FromArgb(174, 83, 65),
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        };
        panel.Controls.Add(footer);
        return panel;
    }

    private static void AddRequirementRow(TableLayoutPanel table, string shot, string required, string questions, bool header)
    {
        int row = table.RowCount++;
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, header ? 27 : 29));
        Color fore = header ? Color.FromArgb(70, 89, 103) : Color.FromArgb(40, 57, 70);
        Font font = new("Segoe UI", 8.5F, header ? FontStyle.Bold : FontStyle.Regular);
        string[] values = [shot, required, questions];
        for (int column = 0; column < values.Length; column++)
            table.Controls.Add(new Label
            {
                Text = values[column],
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = fore,
                Font = font,
                BackColor = header ? Color.FromArgb(239, 246, 250) : Color.White,
                Padding = new Padding(5, 0, 0, 0)
            }, column, row);
    }

    private Control BuildQuestionPanel()
    {
        var panel = MakePanel(Color.White);
        var heading = MakeTitle("MATHS CHALLENGE");
        heading.Dock = DockStyle.Top;
        heading.Height = 34;
        panel.Controls.Add(heading);

        var summary = new Label
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(14),
            Font = new Font("Segoe UI", 10F),
            ForeColor = Color.FromArgb(47, 64, 78),
            Text = $"Questions: {_scenario.Questions.TotalQuestions}  (Basic: {_scenario.Questions.BasicQuestionCount}, Advanced: {_scenario.Questions.AdvancedQuestionCount})\r\n" +
                   $"Time per question: {_scenario.Questions.SecondsPerQuestion} seconds\r\n" +
                   $"Total time: {TimeSpan.FromSeconds(_scenario.Questions.TotalTimeSeconds):hh\\:mm\\:ss}\r\n" +
                   $"Subjects: {string.Join(", ", _scenario.Questions.Subjects)}\r\n\r\n" +
                   "Correct answer: play the labelled shot.\r\nSkip: dot ball. Wrong answer: wicket (except on a free hit)."
        };
        panel.Controls.Add(summary);
        return panel;
    }

    private static Panel MakePanel(Color color) => new()
    {
        Dock = DockStyle.Fill,
        BackColor = color,
        Padding = new Padding(12),
        Margin = new Padding(6)
    };

    private static Label MakeTitle(string text) => new()
    {
        Text = text,
        Font = new Font("Segoe UI", 10F, FontStyle.Bold),
        ForeColor = Color.FromArgb(43, 100, 130),
        TextAlign = ContentAlignment.MiddleLeft
    };
}
