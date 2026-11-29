using MathStrikeCricket.Models;

namespace MathStrikeCricket.Forms;

/// <summary>
/// Lets the user choose exactly eleven players from a team's squad.
/// </summary>
public sealed class PlayerSelectionForm : Form
{
    private readonly CheckedListBox _players = new();
    private readonly Label _countLabel = new();

    public IReadOnlyList<Player> SelectedPlayers =>
        _players.CheckedItems.Cast<Player>().ToList().AsReadOnly();

    public PlayerSelectionForm(Team team)
    {
        Text = $"Select Playing XI - {team.Name}";
        Size = new Size(520, 650);
        MinimumSize = new Size(480, 560);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(14, 22, 38);
        ForeColor = Color.White;
        Font = new Font("Segoe UI", 10F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        var title = new Label
        {
            Text = $"{team.Name.ToUpperInvariant()} - PLAYING XI",
            Dock = DockStyle.Top,
            Height = 68,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 17F, FontStyle.Bold),
            ForeColor = Color.FromArgb(105, 190, 255)
        };

        _players.SetBounds(34, 90, 435, 420);
        _players.BackColor = Color.FromArgb(27, 39, 60);
        _players.ForeColor = Color.White;
        _players.BorderStyle = BorderStyle.FixedSingle;
        _players.CheckOnClick = true;
        _players.Font = new Font("Segoe UI", 11F);

        foreach (Player player in team.Squad)
            _players.Items.Add(player, _players.Items.Count < 11);

        _players.ItemCheck += (_, e) =>
        {
            // Do not allow more than eleven selected players.
            if (e.NewValue == CheckState.Checked && _players.CheckedItems.Count >= 11)
                e.NewValue = CheckState.Unchecked;

            BeginInvoke(new Action(UpdateCount));
        };

        _countLabel.SetBounds(34, 520, 435, 28);
        _countLabel.TextAlign = ContentAlignment.MiddleCenter;
        _countLabel.ForeColor = Color.LightSkyBlue;
        UpdateCount();

        var confirm = new Button
        {
            Text = "CONFIRM PLAYING XI",
            Bounds = new Rectangle(90, 555, 340, 42),
            DialogResult = DialogResult.None,
            BackColor = Color.FromArgb(42, 142, 220),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold)
        };
        confirm.FlatAppearance.BorderSize = 0;
        confirm.Click += (_, _) =>
        {
            if (_players.CheckedItems.Count != 11)
            {
                MessageBox.Show("Select exactly 11 players to continue.", "Playing XI",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        };

        Controls.Add(title);
        Controls.Add(_players);
        Controls.Add(_countLabel);
        Controls.Add(confirm);
        AcceptButton = confirm;
    }

    private void UpdateCount() =>
        _countLabel.Text = $"Selected: {_players.CheckedItems.Count}/11 players";
}
