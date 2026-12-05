using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Tipid
{
    public class MainAppForm : Form
    {
        private readonly CultureInfo _ph = new("en-PH");
        private RoundedPanel _topNav = null!;
        private Button _navDashboard = null!;
        private Button _navBudget = null!;
        private RoundedButton _btnProfile = null!;

        private Panel _pnlDashboard = null!;
        private Panel _pnlBudget = null!;

        // Dashboard controls
        private Label _lblDashBalance = null!;
        private Label _lblDashIncome = null!;
        private Label _lblDashIncomeSub = null!;
        private Label _lblDashExpense = null!;
        private Label _lblDashExpenseSub = null!;
        private Panel _pnlDonutCanvas = null!;
        private FlowLayoutPanel _flpCategoryBars = null!;
        private FlowLayoutPanel _flpDashTransactions = null!;

        // Budget controls
        private Label _lblBudTotal = null!;
        private Label _lblBudTotalSub = null!;
        private Label _lblBudRemaining = null!;
        private Label _lblBudRemainingSub = null!;
        private Label _lblBudSpending = null!;
        private Label _lblBudSpendingSub = null!;
        private FlowLayoutPanel _flpBudgetOrganizer = null!;
        private FlowLayoutPanel _flpBudgetTransactions = null!;

        // Record Transaction controls
        private TransactionType _recordType = TransactionType.Expense;
        private RoundedButton _btnTypeExpense = null!;
        private RoundedButton _btnTypeIncome = null!;
        private TextBox _txtAmount = null!;
        private TextBox _txtDescription = null!;
        private ComboBox _cmbCategory = null!;
        private DateTimePicker _dtpDate = null!;

        // Filter state
        private string _txFilter = "All";
        private RoundedButton _btnFilterAll = null!;
        private RoundedButton _btnFilterIncome = null!;
        private RoundedButton _btnFilterExpense = null!;

        // Add Monthly Budget controls
        private DateTimePicker _dtpBudgetMonth = null!;
        private TextBox _txtBudgetAmount = null!;

        private readonly Dictionary<string, Color> _categoryColors = new()
        {
            ["Bills"] = Color.FromArgb(37, 99, 235),
            ["Food"] = Color.FromArgb(239, 68, 68),
            ["Shopping"] = Color.FromArgb(245, 158, 11),
            ["Transportation"] = Color.FromArgb(100, 116, 139),
            ["Home Maintenance"] = Color.FromArgb(14, 165, 233),
            ["Insurance"] = Color.FromArgb(139, 92, 246),
            ["Savings"] = Color.FromArgb(16, 185, 129)
        };

        public MainAppForm()
        {
            InitializeComponent();
            SwitchTab(isDashboard: true);
            RefreshAll();
        }

        private void InitializeComponent()
        {
            ClientSize = new Size(1220, 780);
            MinimumSize = new Size(1100, 720);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(248, 250, 252);
            Text = "Tipid — Personal Financial Management";

            BuildTopNav();
            BuildDashboardView();
            BuildBudgetView();
        }

        private void BuildTopNav()
        {
            _topNav = new RoundedPanel
            {
                Dock = DockStyle.Top,
                Height = 68,
                BorderRadius = 0,
                BorderSize = 1,
                BorderColor = Color.FromArgb(229, 231, 235),
                UseGradient = true,
                GradientLeft = Color.FromArgb(207, 234, 214),
                GradientRight = Color.FromArgb(248, 207, 150)
            };

            var lblBrand = new Label
            {
                Text = "TIPID",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(17, 24, 39),
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(28, 19)
            };

            _navDashboard = new Button
            {
                Text = "Dashboard",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(17, 24, 39),
                Location = new Point(140, 16),
                Size = new Size(105, 36),
                Cursor = Cursors.Hand
            };
            _navDashboard.FlatAppearance.BorderSize = 0;
            _navDashboard.Click += (s, e) => SwitchTab(true);

            _navBudget = new Button
            {
                Text = "Budget",
                Font = new Font("Segoe UI", 10.5F),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(75, 85, 99),
                Location = new Point(252, 16),
                Size = new Size(90, 36),
                Cursor = Cursors.Hand
            };
            _navBudget.FlatAppearance.BorderSize = 0;
            _navBudget.Click += (s, e) => SwitchTab(false);

            string initials = DataStore.CurrentUser?.Name.Length > 0
                ? DataStore.CurrentUser.Name[0].ToString().ToUpper()
                : "U";

            _btnProfile = new RoundedButton
            {
                Text = $"{initials} · Sign Out",
                Size = new Size(125, 36),
                Location = new Point(1068, 16),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BorderRadius = 18,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(17, 24, 39),
                BorderSize = 1,
                BorderColor = Color.FromArgb(209, 213, 219),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };
            _btnProfile.Click += (s, e) =>
            {
                DataStore.CurrentUser = null;
                Close();
            };

            _topNav.Controls.AddRange(new Control[] { lblBrand, _navDashboard, _navBudget, _btnProfile });
            Controls.Add(_topNav);
        }

        private void BuildDashboardView()
        {
            _pnlDashboard = new Panel { Dock = DockStyle.Fill, Padding = new Padding(28, 22, 28, 24), AutoScroll = true };

            var kpi1 = CreateKpiCard(28, 22, 370, "TOTAL BALANCE", out _lblDashBalance, out var sub1);
            sub1.Text = "Net available funds across all records";
            var kpi2 = CreateKpiCard(422, 22, 370, "TOTAL INCOME", out _lblDashIncome, out _lblDashIncomeSub);
            var kpi3 = CreateKpiCard(816, 22, 370, "TOTAL EXPENSE", out _lblDashExpense, out _lblDashExpenseSub);

            var cardBreakdown = new RoundedPanel { Location = new Point(28, 168), Size = new Size(650, 500), BorderRadius = 16 };
            var lblBkTitle = new Label { Text = "Spending Breakdown", Font = new Font("Segoe UI", 13F, FontStyle.Bold), Location = new Point(22, 18), AutoSize = true };
            var lblBkSub = new Label { Text = "Expenses distributed by category", Font = new Font("Segoe UI", 9.5F), ForeColor = Color.FromArgb(107, 114, 128), Location = new Point(22, 44), AutoSize = true };

            _pnlDonutCanvas = new Panel { Location = new Point(195, 76), Size = new Size(240, 220), BackColor = Color.White };
            _pnlDonutCanvas.Paint += PnlDonutCanvas_Paint;

            _flpCategoryBars = new FlowLayoutPanel
            {
                Location = new Point(22, 308),
                Size = new Size(606, 174),
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true
            };
            cardBreakdown.Controls.AddRange(new Control[] { lblBkTitle, lblBkSub, _pnlDonutCanvas, _flpCategoryBars });

            var cardTx = new RoundedPanel { Location = new Point(700, 168), Size = new Size(486, 500), BorderRadius = 16 };
            var lblTxTitle = new Label { Text = "Recent Transactions", Font = new Font("Segoe UI", 13F, FontStyle.Bold), Location = new Point(22, 18), AutoSize = true };
            var lblTxSub = new Label { Text = "Showing all transactions", Font = new Font("Segoe UI", 9.5F), ForeColor = Color.FromArgb(107, 114, 128), Location = new Point(22, 44), AutoSize = true };

            _flpDashTransactions = new FlowLayoutPanel
            {
                Location = new Point(18, 76),
                Size = new Size(450, 406),
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true
            };
            cardTx.Controls.AddRange(new Control[] { lblTxTitle, lblTxSub, _flpDashTransactions });

            _pnlDashboard.Controls.AddRange(new Control[] { kpi1, kpi2, kpi3, cardBreakdown, cardTx });
            Controls.Add(_pnlDashboard);
            _pnlDashboard.BringToFront();
        }

        private void BuildBudgetView()
        {
            _pnlBudget = new Panel { Dock = DockStyle.Fill, Padding = new Padding(28, 22, 28, 24), AutoScroll = true };

            var kpi1 = CreateKpiCard(28, 22, 370, "TOTAL BUDGET", out _lblBudTotal, out _lblBudTotalSub);
            var kpi2 = CreateKpiCard(422, 22, 370, "REMAINING BUDGET", out _lblBudRemaining, out _lblBudRemainingSub);
            var kpi3 = CreateKpiCard(816, 22, 370, "TOTAL SPENDING", out _lblBudSpending, out _lblBudSpendingSub);

            var cardOrganizer = new RoundedPanel { Location = new Point(28, 166), Size = new Size(470, 285), BorderRadius = 16 };
            cardOrganizer.Controls.Add(new Label { Text = "Budget Organizer", Font = new Font("Segoe UI", 13F, FontStyle.Bold), Location = new Point(22, 16), AutoSize = true });
            _flpBudgetOrganizer = new FlowLayoutPanel { Location = new Point(18, 52), Size = new Size(434, 218), FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true };
            cardOrganizer.Controls.Add(_flpBudgetOrganizer);

            var cardRecord = new RoundedPanel { Location = new Point(518, 166), Size = new Size(668, 285), BorderRadius = 16 };
            cardRecord.Controls.Add(new Label { Text = "Record Transaction", Font = new Font("Segoe UI", 13F, FontStyle.Bold), Location = new Point(22, 16), AutoSize = true });
            cardRecord.Controls.Add(new Label { Text = "Record your spending or income", Font = new Font("Segoe UI", 9F), ForeColor = Color.FromArgb(107, 114, 128), Location = new Point(22, 42), AutoSize = true });

            _btnTypeExpense = new RoundedButton { Text = "Expense", Size = new Size(100, 32), Location = new Point(436, 22), BorderRadius = 8, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            _btnTypeIncome = new RoundedButton { Text = "Income", Size = new Size(100, 32), Location = new Point(542, 22), BorderRadius = 8, BackColor = Color.FromArgb(243, 244, 246), ForeColor = Color.FromArgb(55, 65, 81), Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            _btnTypeExpense.Click += (s, e) => SetRecordType(TransactionType.Expense);
            _btnTypeIncome.Click += (s, e) => SetRecordType(TransactionType.Income);

            cardRecord.Controls.Add(new Label { Text = "Amount (₱):", Font = new Font("Segoe UI", 9F, FontStyle.Bold), Location = new Point(24, 78), AutoSize = true });
            _txtAmount = new TextBox { Location = new Point(24, 100), Size = new Size(290, 28), Font = new Font("Segoe UI", 10.5F), Text = "0.00" };

            cardRecord.Controls.Add(new Label { Text = "Description:", Font = new Font("Segoe UI", 9F, FontStyle.Bold), Location = new Point(342, 78), AutoSize = true });
            _txtDescription = new TextBox { Location = new Point(342, 100), Size = new Size(300, 28), Font = new Font("Segoe UI", 10.5F), PlaceholderText = "e.g. Starbucks Coffee, Meralco" };

            cardRecord.Controls.Add(new Label { Text = "Category:", Font = new Font("Segoe UI", 9F, FontStyle.Bold), Location = new Point(24, 142), AutoSize = true });
            _cmbCategory = new ComboBox { Location = new Point(24, 164), Size = new Size(290, 28), Font = new Font("Segoe UI", 10.5F), DropDownStyle = ComboBoxStyle.DropDown };
            _cmbCategory.Items.AddRange(new object[] { "Food", "Bills", "Shopping", "Transportation", "Home Maintenance", "Insurance", "Savings", "Income" });
            _cmbCategory.SelectedIndex = 0;

            cardRecord.Controls.Add(new Label { Text = "Date:", Font = new Font("Segoe UI", 9F, FontStyle.Bold), Location = new Point(342, 142), AutoSize = true });
            _dtpDate = new DateTimePicker { Location = new Point(342, 164), Size = new Size(300, 28), Font = new Font("Segoe UI", 10F), Format = DateTimePickerFormat.Short };

            var btnAddTx = new RoundedButton { Text = "Add Transaction", Size = new Size(200, 40), Location = new Point(234, 222), BorderRadius = 20 };
            btnAddTx.Click += BtnAddTx_Click;

            cardRecord.Controls.AddRange(new Control[] { _btnTypeExpense, _btnTypeIncome, _txtAmount, _txtDescription, _cmbCategory, _dtpDate, btnAddTx });

            var cardBudTx = new RoundedPanel { Location = new Point(28, 468), Size = new Size(760, 220), BorderRadius = 16 };
            cardBudTx.Controls.Add(new Label { Text = "Recent Transactions", Font = new Font("Segoe UI", 13F, FontStyle.Bold), Location = new Point(22, 14), AutoSize = true });

            _btnFilterAll = new RoundedButton { Text = "All", Size = new Size(72, 28), Location = new Point(500, 14), BorderRadius = 8, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            _btnFilterIncome = new RoundedButton { Text = "Income", Size = new Size(80, 28), Location = new Point(578, 14), BorderRadius = 8, BackColor = Color.FromArgb(243, 244, 246), ForeColor = Color.FromArgb(55, 65, 81), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            _btnFilterExpense = new RoundedButton { Text = "Expense", Size = new Size(82, 28), Location = new Point(664, 14), BorderRadius = 8, BackColor = Color.FromArgb(243, 244, 246), ForeColor = Color.FromArgb(55, 65, 81), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            _btnFilterAll.Click += (s, e) => SetTxFilter("All");
            _btnFilterIncome.Click += (s, e) => SetTxFilter("Income");
            _btnFilterExpense.Click += (s, e) => SetTxFilter("Expense");

            _flpBudgetTransactions = new FlowLayoutPanel { Location = new Point(18, 52), Size = new Size(724, 154), FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true };
            cardBudTx.Controls.AddRange(new Control[] { _btnFilterAll, _btnFilterIncome, _btnFilterExpense, _flpBudgetTransactions });

            var cardAddBudget = new RoundedPanel { Location = new Point(806, 468), Size = new Size(380, 220), BorderRadius = 16 };
            cardAddBudget.Controls.Add(new Label { Text = "Add Budget For Month", Font = new Font("Segoe UI", 12.5F, FontStyle.Bold), Location = new Point(20, 16), AutoSize = true });
            cardAddBudget.Controls.Add(new Label { Text = "Month:", Font = new Font("Segoe UI", 9F, FontStyle.Bold), Location = new Point(20, 54), AutoSize = true });
            _dtpBudgetMonth = new DateTimePicker { Location = new Point(20, 74), Size = new Size(338, 28), Format = DateTimePickerFormat.Custom, CustomFormat = "MMMM yyyy", Value = new DateTime(2025, 10, 1) };
            cardAddBudget.Controls.Add(new Label { Text = "Amount (₱):", Font = new Font("Segoe UI", 9F, FontStyle.Bold), Location = new Point(20, 110), AutoSize = true });
            _txtBudgetAmount = new TextBox { Location = new Point(20, 130), Size = new Size(338, 28), Text = "50280.50" };
            var btnSaveBudget = new RoundedButton { Text = "Add Budget", Size = new Size(180, 36), Location = new Point(100, 170), BorderRadius = 18 };
            btnSaveBudget.Click += BtnSaveBudget_Click;
            cardAddBudget.Controls.AddRange(new Control[] { _dtpBudgetMonth, _txtBudgetAmount, btnSaveBudget });

            _pnlBudget.Controls.AddRange(new Control[] { kpi1, kpi2, kpi3, cardOrganizer, cardRecord, cardBudTx, cardAddBudget });
            Controls.Add(_pnlBudget);
        }

        private RoundedPanel CreateKpiCard(int x, int y, int width, string title, out Label valueLbl, out Label subLbl)
        {
            var card = new RoundedPanel { Location = new Point(x, y), Size = new Size(width, 126), BorderRadius = 16 };
            var lblT = new Label { Text = title, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), ForeColor = Color.FromArgb(107, 114, 128), Location = new Point(22, 18), AutoSize = true };
            valueLbl = new Label { Text = "₱0.00", Font = new Font("Segoe UI", 21F, FontStyle.Bold), ForeColor = Color.FromArgb(17, 24, 39), Location = new Point(20, 44), AutoSize = true };
            subLbl = new Label { Text = "", Font = new Font("Segoe UI", 9F), ForeColor = Color.FromArgb(107, 114, 128), Location = new Point(22, 88), AutoSize = true };
            card.Controls.AddRange(new Control[] { lblT, valueLbl, subLbl });
            return card;
        }

        private void SwitchTab(bool isDashboard)
        {
            _pnlDashboard.Visible = isDashboard;
            _pnlBudget.Visible = !isDashboard;
            _navDashboard.Font = new Font("Segoe UI", 10.5F, isDashboard ? FontStyle.Bold : FontStyle.Regular);
            _navDashboard.ForeColor = isDashboard ? Color.FromArgb(17, 24, 39) : Color.FromArgb(75, 85, 99);
            _navBudget.Font = new Font("Segoe UI", 10.5F, !isDashboard ? FontStyle.Bold : FontStyle.Regular);
            _navBudget.ForeColor = !isDashboard ? Color.FromArgb(17, 24, 39) : Color.FromArgb(75, 85, 99);
        }

        private void SetRecordType(TransactionType type)
        {
            _recordType = type;
            _btnTypeExpense.BackColor = type == TransactionType.Expense ? Color.FromArgb(17, 24, 39) : Color.FromArgb(243, 244, 246);
            _btnTypeExpense.ForeColor = type == TransactionType.Expense ? Color.White : Color.FromArgb(55, 65, 81);
            _btnTypeIncome.BackColor = type == TransactionType.Income ? Color.FromArgb(17, 24, 39) : Color.FromArgb(243, 244, 246);
            _btnTypeIncome.ForeColor = type == TransactionType.Income ? Color.White : Color.FromArgb(55, 65, 81);
            if (type == TransactionType.Income) _cmbCategory.Text = "Income";
            else if (_cmbCategory.Text == "Income") _cmbCategory.SelectedIndex = 0;
        }

        private void SetTxFilter(string filter)
        {
            _txFilter = filter;
            StyleFilterBtn(_btnFilterAll, filter == "All");
            StyleFilterBtn(_btnFilterIncome, filter == "Income");
            StyleFilterBtn(_btnFilterExpense, filter == "Expense");
            RefreshTransactionsLists();
        }

        private static void StyleFilterBtn(RoundedButton btn, bool active)
        {
            btn.BackColor = active ? Color.FromArgb(17, 24, 39) : Color.FromArgb(243, 244, 246);
            btn.ForeColor = active ? Color.White : Color.FromArgb(55, 65, 81);
        }

        private void BtnAddTx_Click(object? sender, EventArgs e)
        {
            if (DataStore.CurrentUser == null) return;
            if (!decimal.TryParse(_txtAmount.Text.Trim(), out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Please enter a valid amount greater than 0.", "Invalid Amount", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(_txtDescription.Text))
            {
                MessageBox.Show("Please enter a description.", "Missing Description", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataStore.AddTransaction(DataStore.CurrentUser.Id, _txtDescription.Text, _cmbCategory.Text, _recordType, amount, _dtpDate.Value.Date);
            _txtAmount.Text = "0.00";
            _txtDescription.Clear();
            RefreshAll();
        }

        private void BtnSaveBudget_Click(object? sender, EventArgs e)
        {
            if (DataStore.CurrentUser == null) return;
            if (!decimal.TryParse(_txtBudgetAmount.Text.Trim(), out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Please enter a valid monthly budget.", "Invalid Budget", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string key = _dtpBudgetMonth.Value.ToString("yyyy-MM");
            DataStore.SetMonthlyBudget(DataStore.CurrentUser.Id, key, amount);
            RefreshAll();
        }

        private void RefreshAll()
        {
            if (DataStore.CurrentUser == null) return;
            var txs = DataStore.GetUserTransactions(DataStore.CurrentUser.Id);
            decimal income = txs.Where(t => t.Type == TransactionType.Income).Sum(t => t.Amount);
            decimal expense = txs.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Amount);
            decimal balance = income - expense;

            _lblDashBalance.Text = balance.ToString("C2", _ph);
            _lblDashIncome.Text = income.ToString("C2", _ph);
            _lblDashIncomeSub.Text = $"{txs.Count(t => t.Type == TransactionType.Income)} income entries recorded";
            _lblDashExpense.Text = expense.ToString("C2", _ph);
            _lblDashExpenseSub.Text = $"{txs.Count(t => t.Type == TransactionType.Expense)} expense entries recorded";

            string activeMonthKey = _dtpBudgetMonth.Value.ToString("yyyy-MM");
            decimal budget = DataStore.GetMonthlyBudget(DataStore.CurrentUser.Id, activeMonthKey);
            decimal remaining = budget - expense;

            _lblBudTotal.Text = budget.ToString("C2", _ph);
            _lblBudTotalSub.Text = $"Total budget for {_dtpBudgetMonth.Value:MMMM yyyy}";
            _lblBudRemaining.Text = remaining.ToString("C2", _ph);
            _lblBudRemainingSub.Text = remaining >= 0 ? "Within budget target" : "Budget exceeded";
            _lblBudSpending.Text = expense.ToString("C2", _ph);
            _lblBudSpendingSub.Text = budget > 0 ? $"{(expense / budget * 100):0.#}% of monthly budget" : "No monthly budget set";

            RefreshCategoryBreakdown(txs, expense);
            RefreshBudgetOrganizer(txs, budget > 0 ? budget : expense);
            RefreshTransactionsLists();
            _pnlDonutCanvas.Invalidate();
        }

        private void RefreshCategoryBreakdown(List<TransactionRecord> txs, decimal totalExpense)
        {
            _flpCategoryBars.Controls.Clear();
            var grouped = txs.Where(t => t.Type == TransactionType.Expense)
                .GroupBy(t => t.Category)
                .Select(g => new { Category = g.Key, Total = g.Sum(x => x.Amount) })
                .OrderByDescending(x => x.Total);

            foreach (var item in grouped)
            {
                decimal pct = totalExpense > 0 ? (item.Total / totalExpense) * 100m : 0m;
                Color c = _categoryColors.TryGetValue(item.Category, out var found) ? found : Color.Gray;

                var row = new Panel { Size = new Size(585, 36) };
                var dot = new Panel { Size = new Size(10, 10), Location = new Point(4, 12), BackColor = c };
                var lblName = new Label { Text = item.Category, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Location = new Point(22, 7), Size = new Size(140, 20) };
                var barBg = new Panel { Location = new Point(170, 13), Size = new Size(250, 8), BackColor = Color.FromArgb(229, 231, 235) };
                var barFill = new Panel { Location = new Point(0, 0), Size = new Size((int)(250 * Math.Min(1.0, (double)pct / 100.0)), 8), BackColor = c };
                barBg.Controls.Add(barFill);

                var lblAmt = new Label
                {
                    Text = $"{item.Total.ToString("C2", _ph)}  ({pct:0.0}%)",
                    Font = new Font("Segoe UI", 9F),
                    TextAlign = ContentAlignment.MiddleRight,
                    Location = new Point(425, 7),
                    Size = new Size(155, 20)
                };
                row.Controls.AddRange(new Control[] { dot, lblName, barBg, lblAmt });
                _flpCategoryBars.Controls.Add(row);
            }
        }

        private void RefreshBudgetOrganizer(List<TransactionRecord> txs, decimal denominator)
        {
            _flpBudgetOrganizer.Controls.Clear();
            var categories = new[] { "Bills", "Home Maintenance", "Food", "Transportation", "Insurance", "Savings", "Shopping" };

            foreach (var cat in categories)
            {
                decimal catTotal = txs.Where(t => t.Type == TransactionType.Expense && t.Category == cat).Sum(t => t.Amount);
                decimal pct = denominator > 0 ? (catTotal / denominator) * 100m : 0m;
                var row = new Panel { Size = new Size(410, 34) };
                row.Controls.Add(new Label { Text = cat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Location = new Point(6, 7), Size = new Size(220, 20) });
                row.Controls.Add(new Label { Text = $"{pct:0.#}%", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = Color.FromArgb(217, 119, 6), TextAlign = ContentAlignment.MiddleRight, Location = new Point(310, 7), Size = new Size(90, 20) });
                _flpBudgetOrganizer.Controls.Add(row);
            }
        }

        private void RefreshTransactionsLists()
        {
            if (DataStore.CurrentUser == null) return;
            var all = DataStore.GetUserTransactions(DataStore.CurrentUser.Id);

            PopulateTxPanel(_flpDashTransactions, all, 425);

            var filtered = _txFilter switch
            {
                "Income" => all.Where(t => t.Type == TransactionType.Income).ToList(),
                "Expense" => all.Where(t => t.Type == TransactionType.Expense).ToList(),
                _ => all
            };
            PopulateTxPanel(_flpBudgetTransactions, filtered, 695);
        }

        private void PopulateTxPanel(FlowLayoutPanel panel, List<TransactionRecord> items, int rowWidth)
        {
            panel.Controls.Clear();
            foreach (var tx in items)
            {
                var row = new Panel { Size = new Size(rowWidth, 48), BackColor = Color.White };
                row.Controls.Add(new Label { Text = tx.Title, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Location = new Point(4, 4), Size = new Size(rowWidth - 150, 20) });
                row.Controls.Add(new Label { Text = $"{tx.Date:MMMM d, yyyy} · {tx.Category}", Font = new Font("Segoe UI", 8.5F), ForeColor = Color.FromArgb(107, 114, 128), Location = new Point(4, 24), Size = new Size(rowWidth - 150, 18) });

                bool isInc = tx.Type == TransactionType.Income;
                string sign = isInc ? "+ " : "- ";
                var lblAmt = new Label
                {
                    Text = sign + tx.Amount.ToString("C2", _ph),
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    ForeColor = isInc ? Color.FromArgb(22, 163, 74) : Color.FromArgb(220, 38, 38),
                    TextAlign = ContentAlignment.MiddleRight,
                    Location = new Point(rowWidth - 140, 12),
                    Size = new Size(134, 24)
                };
                row.Controls.Add(lblAmt);
                panel.Controls.Add(row);
            }
        }

        private void PnlDonutCanvas_Paint(object? sender, PaintEventArgs e)
        {
            if (DataStore.CurrentUser == null) return;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            var expenses = DataStore.GetUserTransactions(DataStore.CurrentUser.Id)
                .Where(t => t.Type == TransactionType.Expense)
                .GroupBy(t => t.Category)
                .Select(g => new { Category = g.Key, Total = g.Sum(x => x.Amount) })
                .ToList();

            decimal sum = expenses.Sum(x => x.Total);
            Rectangle rect = new Rectangle(25, 10, 190, 190);

            if (sum <= 0)
            {
                using var emptyBrush = new SolidBrush(Color.FromArgb(229, 231, 235));
                e.Graphics.FillEllipse(emptyBrush, rect);
            }
            else
            {
                float startAngle = -90f;
                foreach (var slice in expenses)
                {
                    float sweep = (float)(slice.Total / sum * 360m);
                    Color c = _categoryColors.TryGetValue(slice.Category, out var found) ? found : Color.Gray;
                    using var brush = new SolidBrush(c);
                    e.Graphics.FillPie(brush, rect, startAngle, sweep);
                    startAngle += sweep;
                }
            }

            Rectangle hole = new Rectangle(68, 53, 104, 104);
            using var holeBrush = new SolidBrush(Color.White);
            e.Graphics.FillEllipse(holeBrush, hole);
        }
    }
}