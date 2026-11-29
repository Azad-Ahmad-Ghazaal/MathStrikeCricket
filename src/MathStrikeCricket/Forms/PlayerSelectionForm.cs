using MathStrikeCricket.Models;
using MathStrikeCricket.Services;

namespace MathStrikeCricket.Forms;

/// <summary>
/// Lets the user manage a team's squad, select the Playing XI, set batting order,
/// and assign captain and wicketkeeper. The list order is the batting order.
/// </summary>
public sealed class PlayerSelectionForm : Form
{
    private readonly Team _team;
    private readonly CheckedListBox _players = new();
    private readonly Label _countLabel = new();
    private readonly ComboBox _captain = new();
    private readonly ComboBox _keeper = new();

    public IReadOnlyList<Player> SelectedPlayers =>
        _players.CheckedItems.Cast<Player>().ToList().AsReadOnly();
    public Player? Captain => _captain.SelectedItem as Player;
    public Player? Wicketkeeper => _keeper.SelectedItem as Player;

    public PlayerSelectionForm(Team team)
    {
        _team = team;
        Text = $"Team Management - {team.Name}";
        Size = new Size(650, 760);
        MinimumSize = new Size(620, 700);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(241, 246, 250);
        ForeColor = Color.FromArgb(35, 49, 66);
        Font = new Font("Segoe UI", 10F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        var title = new Label
        {
            Text = $"{team.Name.ToUpperInvariant()} - SQUAD & PLAYING XI",
            Dock = DockStyle.Top,
            Height = 64,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 17F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 116, 165)
        };

        _players.SetBounds(28, 82, 390, 430);
        _players.BackColor = Color.White;
        _players.ForeColor = Color.FromArgb(35, 49, 66);
        _players.BorderStyle = BorderStyle.FixedSingle;
        _players.CheckOnClick = true;
        _players.Font = new Font("Segoe UI", 10F);
        RefreshPlayers();

        _players.ItemCheck += (_, e) =>
        {
            // Keep the Playing XI limited to eleven players.
            if (e.NewValue == CheckState.Checked && _players.CheckedItems.Count >= 11)
                e.NewValue = CheckState.Unchecked;

            BeginInvoke(new Action(() =>
            {
                UpdateCount();
                RefreshLeadershipChoices();
            }));
        };

        var add = MakeButton("ADD PLAYER", 440, 88, 175, 42);
        add.Click += (_, _) => AddPlayer();
        var up = MakeButton("MOVE UP", 440, 142, 175, 42);
        up.Click += (_, _) => MoveSelected(-1);
        var down = MakeButton("MOVE DOWN", 440, 196, 175, 42);
        down.Click += (_, _) => MoveSelected(1);

        var hint = new Label
        {
            Text = "Tick 11 players. Their order in this list is the batting order.",
            Bounds = new Rectangle(28, 520, 590, 28),
            ForeColor = Color.FromArgb(75, 91, 108),
            TextAlign = ContentAlignment.MiddleLeft
        };
        _countLabel.SetBounds(28, 550, 590, 26);
        _countLabel.TextAlign = ContentAlignment.MiddleCenter;
        _countLabel.ForeColor = Color.FromArgb(30, 116, 165);

        var captainLabel = MakeLabel("Captain", 588, 90, 28);
        _captain.SetBounds(118, 588, 190, 34);
        _captain.DropDownStyle = ComboBoxStyle.DropDownList;
        var keeperLabel = MakeLabel("Wicketkeeper", 632, 110, 330);
        _keeper.SetBounds(440, 632, 175, 34);
        _keeper.DropDownStyle = ComboBoxStyle.DropDownList;

        var confirm = MakeButton("CONFIRM PLAYING XI", 155, 670, 340, 42);
        confirm.Click += (_, _) =>
        {
            if (_players.CheckedItems.Count != 11)
            {
                MessageBox.Show("Select exactly 11 players to continue.", "Playing XI",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (Captain is null || Wicketkeeper is null)
            {
                MessageBox.Show("Choose a captain and a wicketkeeper.", "Team roles",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DialogResult = DialogResult.OK;
            Close();
        };

        Controls.AddRange([title, _players, add, up, down, hint, _countLabel,
            captainLabel, _captain, keeperLabel, _keeper, confirm]);
        RefreshLeadershipChoices();
        UpdateCount();
        AcceptButton = confirm;
    }

    private void RefreshPlayers(bool selectFirstEleven = true)
    {
        var selected = _players.CheckedItems.Cast<Player>().ToHashSet();
        _players.Items.Clear();
        foreach (Player player in _team.Squad)
            _players.Items.Add(player, selected.Contains(player) || (selectFirstEleven && _players.Items.Count < 11));
    }

    private void AddPlayer()
    {
        using var dialog = new AddPlayerDialog();
        if (dialog.ShowDialog(this) != DialogResult.OK || dialog.CreatedPlayer is null) return;

        if (!TeamCatalog.AddPlayer(_team, dialog.CreatedPlayer))
        {
            MessageBox.Show("A player with this name already exists in this squad.", "Duplicate player",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        RefreshPlayers(selectFirstEleven: false);
        UpdateCount();
        RefreshLeadershipChoices();
    }

    private void MoveSelected(int direction)
    {
        int index = _players.SelectedIndex;
        int target = index + direction;
        if (index < 0 || target < 0 || target >= _players.Items.Count) return;

        object selectedPlayer = _players.Items[index]!;
        bool selectedChecked = _players.GetItemChecked(index);
        object otherPlayer = _players.Items[target]!;
        bool otherChecked = _players.GetItemChecked(target);

        _players.Items.RemoveAt(index);
        _players.Items.Insert(target, selectedPlayer);
        _players.SetItemChecked(target, selectedChecked);
        _players.SetItemChecked(index, otherChecked);
        _players.SelectedIndex = target;
        UpdateCount();
    }

    private void RefreshLeadershipChoices()
    {
        Player? previousCaptain = Captain;
        Player? previousKeeper = Wicketkeeper;
        List<Player> selected = _players.CheckedItems.Cast<Player>().ToList();

        _captain.Items.Clear();
        _keeper.Items.Clear();
        foreach (Player player in selected)
        {
            _captain.Items.Add(player);
            _keeper.Items.Add(player);
        }

        if (selected.Count == 0) return;
        _captain.SelectedItem = previousCaptain is not null && selected.Contains(previousCaptain) ? previousCaptain : selected[0];
        _keeper.SelectedItem = previousKeeper is not null && selected.Contains(previousKeeper) ? previousKeeper :
            selected.FirstOrDefault(player => player.Role.Contains("Wicket", StringComparison.OrdinalIgnoreCase))
            ?? selected[0];
    }

    private void UpdateCount() =>
        _countLabel.Text = $"Playing XI: {_players.CheckedItems.Count}/11  |  Batting order: top to bottom";

    private static Label MakeLabel(string text, int top, int width, int left) => new()
    {
        Text = text,
        Left = left,
        Top = top,
        Width = width,
        Height = 34,
        ForeColor = Color.FromArgb(35, 49, 66),
        TextAlign = ContentAlignment.MiddleLeft
    };

    private static Button MakeButton(string text, int left, int top, int width, int height)
    {
        var button = new Button { Text = text, Bounds = new Rectangle(left, top, width, height) };
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.BackColor = Color.FromArgb(45, 132, 112);
        button.ForeColor = Color.White;
        button.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        return button;
    }
}

/// <summary>Dialog for registering a new batter, bowler, all-rounder, or wicketkeeper.</summary>
internal sealed class AddPlayerDialog : Form
{
    private readonly TextBox _name = new();
    private readonly ComboBox _role = new();
    private readonly NumericUpDown _skill = new();

    public Player? CreatedPlayer { get; private set; }

    public AddPlayerDialog()
    {
        Text = "Add Squad Player";
        Size = new Size(390, 310);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        BackColor = Color.FromArgb(241, 246, 250);

        Controls.Add(new Label { Text = "Player name", Bounds = new Rectangle(24, 24, 130, 28) });
        _name.SetBounds(160, 24, 190, 30);
        Controls.Add(_name);
        Controls.Add(new Label { Text = "Role", Bounds = new Rectangle(24, 72, 130, 28) });
        _role.SetBounds(160, 72, 190, 30);
        _role.DropDownStyle = ComboBoxStyle.DropDownList;
        _role.Items.AddRange(["Batter", "Bowler", "All-rounder", "Wicketkeeper"]);
        _role.SelectedIndex = 0;
        Controls.Add(_role);
        Controls.Add(new Label { Text = "Skill (1-100)", Bounds = new Rectangle(24, 120, 130, 28) });
        _skill.SetBounds(160, 120, 190, 30);
        _skill.Minimum = 1;
        _skill.Maximum = 100;
        _skill.Value = 70;
        Controls.Add(_skill);

        var save = new Button { Text = "ADD TO SQUAD", Bounds = new Rectangle(90, 190, 200, 42) };
        save.BackColor = Color.FromArgb(45, 132, 112);
        save.ForeColor = Color.White;
        save.FlatStyle = FlatStyle.Flat;
        save.Click += (_, _) =>
        {
            string playerName = _name.Text.Trim();
            if (string.IsNullOrWhiteSpace(playerName))
            {
                MessageBox.Show("Enter a player name.");
                return;
            }

            CreatedPlayer = new Player(playerName, _role.SelectedItem?.ToString() ?? "Batter", (int)_skill.Value);
            DialogResult = DialogResult.OK;
            Close();
        };
        Controls.Add(save);
    }
}
