namespace MathStrikeCricket.Forms;

public sealed partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

    // These named controls form an editable design-time preview.
    // At runtime ShowLevelSelection replaces the preview with the live campaign controls.
    private Label lblDesignerTitle = null!;
    private Label lblDesignerProgress = null!;
    private Label lblDesignerBatch = null!;
    private Button btnDesignerLevel01 = null!;
    private Button btnDesignerLevel02 = null!;
    private Button btnDesignerLevel03 = null!;
    private Button btnDesignerLevel04 = null!;
    private Button btnDesignerLevel05 = null!;
    private Button btnDesignerLocked = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        lblDesignerTitle = new Label();
        lblDesignerProgress = new Label();
        lblDesignerBatch = new Label();
        btnDesignerLevel01 = new Button();
        btnDesignerLevel02 = new Button();
        btnDesignerLevel03 = new Button();
        btnDesignerLevel04 = new Button();
        btnDesignerLevel05 = new Button();
        btnDesignerLocked = new Button();

        SuspendLayout();

        // Main window properties.
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 246, 250);
        ClientSize = new Size(1180, 860);
        Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        ForeColor = Color.FromArgb(35, 49, 66);
        MinimumSize = new Size(1020, 850);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "MathStrike Cricket";

        // The header and content surface are real controls and can be edited in Designer.
        var header = new Label
        {
            Name = "lblMainHeader",
            Text = "MATHSTRIKE CRICKET",
            Dock = DockStyle.Top,
            Height = 76,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 23F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 116, 165),
            BackColor = Color.FromArgb(241, 246, 250)
        };

        _content.Name = "pnlGameContent";
        _content.Dock = DockStyle.Fill;
        _content.Padding = new Padding(34);
        _content.AutoScroll = true;
        _content.BackColor = Color.FromArgb(241, 246, 250);

        // White campaign card preview. The live game builds the real level list at runtime.
        var previewCard = new Panel
        {
            Name = "pnlDesignerCampaignCard",
            BackColor = Color.White,
            Location = new Point(145, 20),
            Size = new Size(820, 760),
            Anchor = AnchorStyles.Top
        };

        lblDesignerTitle.Name = "lblDesignerTitle";
        lblDesignerTitle.Text = "SELECT A LEVEL";
        lblDesignerTitle.SetBounds(30, 18, 760, 48);
        lblDesignerTitle.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
        lblDesignerTitle.ForeColor = Color.FromArgb(35, 49, 66);
        lblDesignerTitle.TextAlign = ContentAlignment.MiddleCenter;

        lblDesignerProgress.Name = "lblDesignerProgress";
        lblDesignerProgress.Text = "Completed: 1/10    •    Unlocked: 5/10";
        lblDesignerProgress.SetBounds(30, 70, 760, 32);
        lblDesignerProgress.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblDesignerProgress.TextAlign = ContentAlignment.MiddleCenter;

        lblDesignerBatch.Name = "lblDesignerBatch";
        lblDesignerBatch.Text = "BATCH 1: 1/5 completed • 4 matches remaining to unlock the next five.";
        lblDesignerBatch.SetBounds(25, 108, 770, 32);
        lblDesignerBatch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblDesignerBatch.TextAlign = ContentAlignment.MiddleCenter;

        ConfigureLevelPreviewButton(btnDesignerLevel01, "btnDesignerLevel01", "LEVEL 01  ✓ COMPLETED\r\n2007 • India vs Pakistan", 55, 155, true);
        ConfigureLevelPreviewButton(btnDesignerLevel02, "btnDesignerLevel02", "LEVEL 02\r\n2025 • India vs Pakistan", 420, 155, true);
        ConfigureLevelPreviewButton(btnDesignerLevel03, "btnDesignerLevel03", "LEVEL 03\r\n2017 • Pakistan vs India", 55, 270, true);
        ConfigureLevelPreviewButton(btnDesignerLevel04, "btnDesignerLevel04", "LEVEL 04\r\n1992 • Pakistan vs England", 420, 270, true);
        ConfigureLevelPreviewButton(btnDesignerLevel05, "btnDesignerLevel05", "LEVEL 05\r\n2011 • India vs Sri Lanka", 55, 385, true);
        ConfigureLevelPreviewButton(btnDesignerLocked, "btnDesignerLocked", "LEVEL 06 • LOCKED\r\nComplete the previous five levels", 420, 385, false);

        previewCard.Controls.AddRange(new Control[]
        {
            lblDesignerTitle,
            lblDesignerProgress,
            lblDesignerBatch,
            btnDesignerLevel01,
            btnDesignerLevel02,
            btnDesignerLevel03,
            btnDesignerLevel04,
            btnDesignerLevel05,
            btnDesignerLocked
        });

        _content.Controls.Add(previewCard);
        Controls.Add(_content);
        Controls.Add(header);
        ResumeLayout(false);
        PerformLayout();
    }

    private static void ConfigureLevelPreviewButton(
        Button button,
        string controlName,
        string text,
        int left,
        int top,
        bool enabled)
    {
        button.Name = controlName;
        button.Text = text;
        button.SetBounds(left, top, 340, 82);
        button.Enabled = enabled;
        button.BackColor = enabled
            ? Color.FromArgb(45, 132, 112)
            : Color.FromArgb(224, 230, 236);
        button.ForeColor = enabled ? Color.White : Color.FromArgb(105, 115, 125);
        button.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.UseVisualStyleBackColor = false;
    }
}
