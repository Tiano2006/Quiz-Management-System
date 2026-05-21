using MySqlConnector;
using System;
using System.Drawing;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using static QuizMasterPro.LoginForm;

namespace QuizMasterPro
{
    internal static class Program
    {
        public static string Conn =
            "server=localhost;port=3306;user id=root;password=;database=quiz_system_v2;";

        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                using MySqlConnection con = new(Conn);
                con.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database Connection Failed\n\n" + ex.Message);

                return;
            }

            Application.Run(new LoginForm());
        }

        public static string HashPassword(string input)
        {
            using SHA256 sha = SHA256.Create();

            byte[] bytes =
                sha.ComputeHash(
                    Encoding.UTF8.GetBytes(input));

            StringBuilder sb = new();

            foreach (byte b in bytes)
                sb.Append(b.ToString("x2"));

            return sb.ToString();
        }
    }

    // =====================================================
    // LOGIN FORM
    // =====================================================

    public class LoginForm : Form
    {
        TextBox txtEmail = new();
        TextBox txtPass = new();

        public class Question
        {
            public int Id;
            public string Text;
            public string A;
            public string B;
            public string C;
            public string D;
            public string Answer;
        }

        public LoginForm()
        {
            Text = "QuizMaster Pro";

            Width = 1000;
            Height = 600;

            StartPosition =
                FormStartPosition.CenterScreen;

            FormBorderStyle =
                FormBorderStyle.FixedSingle;

            MaximizeBox = false;

            BackColor =
                Color.FromArgb(230, 238, 250);

            // LEFT PANEL
            Panel left = new()
            {
                Dock = DockStyle.Left,
                Width = 450,
                BackColor =
                    Color.FromArgb(36, 52, 89)
            };

            Controls.Add(left);

            Label title = new()
            {
                Text = "QuizMaster Pro",
                ForeColor = Color.White,
                Font = new Font(
                    "Segoe UI",
                    28,
                    FontStyle.Bold),
                AutoSize = true,
                Location = new Point(70, 120)
            };

            left.Controls.Add(title);

            Label sub = new()
            {
                Text = "Modern Quiz Management System",
                ForeColor = Color.WhiteSmoke,
                Font = new Font("Segoe UI", 12),
                AutoSize = true,
                Location = new Point(75, 180)
            };

            left.Controls.Add(sub);

            // LOGIN CARD
            Panel card = new()
            {
                Size = new Size(380, 420),
                BackColor = Color.White,
                Location = new Point(530, 80)
            };

            Controls.Add(card);

            Label login = new()
            {
                Text = "Login Account",
                Font = new Font(
                    "Segoe UI",
                    20,
                    FontStyle.Bold),
                AutoSize = true,
                Location = new Point(90, 40)
            };

            card.Controls.Add(login);

            Label l1 = new()
            {
                Text = "Email",
                Location = new Point(40, 120),
                Font = new Font("Segoe UI", 10)
            };

            card.Controls.Add(l1);

            txtEmail.Location = new Point(40, 145);
            txtEmail.Width = 290;
            txtEmail.Font = new Font("Segoe UI", 11);

            card.Controls.Add(txtEmail);

            Label l2 = new()
            {
                Text = "Password",
                Location = new Point(40, 200),
                Font = new Font("Segoe UI", 10)
            };

            card.Controls.Add(l2);

            txtPass.Location = new Point(40, 225);
            txtPass.Width = 290;
            txtPass.Font = new Font("Segoe UI", 11);
            txtPass.PasswordChar = '*';

            card.Controls.Add(txtPass);

            // LOGIN BUTTON
            Button btnLogin = new()
            {
                Text = "LOGIN",
                Width = 290,
                Height = 45,
                Location = new Point(40, 300),
                BackColor =
                    Color.FromArgb(76, 110, 245),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font(
                    "Segoe UI",
                    11,
                    FontStyle.Bold)
            };

            btnLogin.FlatAppearance.BorderSize = 0;

            btnLogin.Click += Login_Click;

            card.Controls.Add(btnLogin);

            // REGISTER BUTTON
            Button btnRegister = new()
            {
                Text = "CREATE ACCOUNT",
                Width = 290,
                Height = 45,
                Location = new Point(40, 355),
                BackColor = Color.White,
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat
            };

            btnRegister.Click += (s, e) =>
            {
                RegisterForm reg = new();
                reg.Show();
                this.Hide();
            };

            card.Controls.Add(btnRegister);
        }

        // LOGIN
        void Login_Click(object sender, EventArgs e)
        {
            if (txtEmail.Text.Trim() == "" ||
                txtPass.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Please enter email and password");

                return;
            }

            try
            {
                using MySqlConnection con =
                    new(Program.Conn);

                con.Open();

                string sql =
                    "SELECT * FROM users " +
                    "WHERE email=@u AND password=@p";

                using MySqlCommand cmd =
                    new(sql, con);

                cmd.Parameters.AddWithValue(
                    "@u",
                    txtEmail.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@p",
                    Program.HashPassword(
                        txtPass.Text.Trim()));

                using MySqlDataReader rd =
                    cmd.ExecuteReader();

                if (rd.Read())
                {
                    int userId =
                        Convert.ToInt32(rd["id"]);

                    string name =
                        rd["name"].ToString();

                    string role =
                        rd["role"].ToString();

                    rd.Close();

                    this.Hide();

                    if (role == "admin")
                    {
                        new AdminDashboard(
                            userId,
                            name).Show();
                    }
                    else
                    {
                        new StudentDashboard(
                            userId,
                            name).Show();
                    }
                }
                else
                {
                    MessageBox.Show(
                        "Invalid Email or Password");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Login Error\n\n" + ex.Message);
            }
        }
    }

    // =====================================================
    // REGISTER FORM
    // =====================================================

    public class RegisterForm : Form
    {
        TextBox txtFull = new();
        TextBox txtEmail = new();
        TextBox txtPass = new();

        ComboBox cbRole = new();

        public RegisterForm()
        {
            Text = "Create Account";

            Width = 550;
            Height = 650;

            StartPosition =
                FormStartPosition.CenterScreen;

            BackColor = Color.White;

            Label title = new()
            {
                Text = "Create Account",
                Font = new Font(
                    "Segoe UI",
                    24,
                    FontStyle.Bold),
                AutoSize = true,
                Location = new Point(120, 40)
            };

            Controls.Add(title);

            AddLabel("Full Name", 130);
            txtFull = AddTextBox(160);

            AddLabel("Email", 220);
            txtEmail = AddTextBox(250);

            AddLabel("Password", 310);
            txtPass = AddTextBox(340);

            txtPass.PasswordChar = '*';

            AddLabel("Role", 400);

            cbRole.Location =
                new Point(90, 430);

            cbRole.Width = 350;

            cbRole.Items.AddRange(
                new string[]
                {
                    "student",
                    "admin"
                });

            cbRole.SelectedIndex = 0;

            Controls.Add(cbRole);

            Button btn = new()
            {
                Text = "CREATE ACCOUNT",
                Width = 350,
                Height = 45,
                Location = new Point(90, 500),
                BackColor =
                    Color.FromArgb(0, 180, 216),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btn.Click += Register_Click;

            Controls.Add(btn);
        }

        void AddLabel(string text, int top)
        {
            Controls.Add(new Label()
            {
                Text = text,
                Location = new Point(90, top),
                Font = new Font("Segoe UI", 10)
            });
        }

        TextBox AddTextBox(int top)
        {
            TextBox txt = new()
            {
                Width = 350,
                Location = new Point(90, top),
                Font = new Font("Segoe UI", 11)
            };

            Controls.Add(txt);

            return txt;
        }

        // REGISTER
        void Register_Click(object sender, EventArgs e)
        {
            try
            {
                using MySqlConnection con =
                    new(Program.Conn);

                con.Open();

                string sql =
                    "INSERT INTO users " +
                    "(name,email,password,role) " +
                    "VALUES(@f,@u,@p,@r)";

                using MySqlCommand cmd =
                    new(sql, con);

                cmd.Parameters.AddWithValue(
                    "@f",
                    txtFull.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@u",
                    txtEmail.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@p",
                    Program.HashPassword(
                        txtPass.Text.Trim()));

                cmd.Parameters.AddWithValue(
                    "@r",
                    cbRole.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show(
                    "Account Created Successfully");

                new LoginForm().Show();

                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Register Error\n\n" + ex.Message);
            }
        }
    }

    // =====================================================
    // ADMIN DASHBOARD
    // =====================================================

    public class AdminDashboard : Form
    {
        int currentAdminId;
        string currentAdminName;

        DataGridView grid = new();

        public AdminDashboard(
            int userId,
            string user)
        {
            currentAdminId = userId;
            currentAdminName = user;

            Text = "Admin Dashboard";

            WindowState =
                FormWindowState.Maximized;

            BackColor =
                Color.FromArgb(240, 244, 255);

            // SIDEBAR
            Panel side = new()
            {
                Dock = DockStyle.Left,
                Width = 250,
                BackColor =
                    Color.FromArgb(36, 52, 89)
            };

            Controls.Add(side);

            Label logo = new()
            {
                Text = "QuizMaster Pro",
                ForeColor = Color.White,
                Font = new Font(
                    "Segoe UI",
                    20,
                    FontStyle.Bold),
                AutoSize = true,
                Location = new Point(25, 40)
            };

            side.Controls.Add(logo);

            Label admin = new()
            {
                Text = $"Admin\n{user}",
                ForeColor = Color.WhiteSmoke,
                Font = new Font(
                    "Segoe UI",
                    12),
                AutoSize = true,
                Location = new Point(25, 100)
            };

            side.Controls.Add(admin);

            Button btnLoadAttempts =
                CreateButton(
                    "Load Attempts",
                    220);

            btnLoadAttempts.Click +=
                (s, e) => LoadAttempts();

            side.Controls.Add(
                btnLoadAttempts);

            Button btnLoadUsers =
                CreateButton(
                    "Load Users",
                    280);

            btnLoadUsers.Click +=
                (s, e) => LoadUsers();

            side.Controls.Add(
                btnLoadUsers);

            Button btnLogout =
                CreateButton(
                    "Logout",
                    340);

            btnLogout.Click +=
                (s, e) =>
                {
                    new LoginForm().Show();
                    this.Close();
                };

            side.Controls.Add(btnLogout);

            // TITLE
            Label title = new()
            {
                Text = "Admin Dashboard",
                Font = new Font(
                    "Segoe UI",
                    28,
                    FontStyle.Bold),
                AutoSize = true,
                Location = new Point(300, 40)
            };

            Controls.Add(title);

            // GRID
            grid.Location =
                new Point(300, 120);

            grid.Size =
                new Size(1150, 600);

            grid.BackgroundColor =
                Color.White;

            grid.BorderStyle =
                BorderStyle.None;

            grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            grid.RowTemplate.Height = 35;

            grid.Font =
                new Font("Segoe UI", 10);

            Controls.Add(grid);

            LoadAttempts();
        }

        // CREATE BUTTON
        Button CreateButton(
            string text,
            int top)
        {
            return new Button()
            {
                Text = text,
                Width = 190,
                Height = 45,
                Location =
                    new Point(25, top),
                BackColor =
                    Color.FromArgb(
                        76,
                        110,
                        245),
                ForeColor =
                    Color.White,
                FlatStyle =
                    FlatStyle.Flat,
                Font = new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Bold)
            };
        }

        // LOAD USERS
        void LoadUsers()
        {
            try
            {
                using MySqlConnection con =
                    new(Program.Conn);

                con.Open();

                string sql =
                    "SELECT id,name,email,role " +
                    "FROM users";

                using MySqlDataAdapter da =
                    new(sql, con);

                System.Data.DataTable dt =
                    new();

                da.Fill(dt);

                grid.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        // LOAD ATTEMPTS
        void LoadAttempts()
        {
            try
            {
                using MySqlConnection con =
                    new(Program.Conn);

                con.Open();

                string sql =
                    "SELECT a.id, " +
                    "u.name AS Student, " +
                    "subject_id AS Subject, " +
                    "a.difficulty, " +
                    "a.score, " +
                    "a.total_items " +
                    "FROM attempts a " +
                    "INNER JOIN users u " +
                    "ON a.user_id=u.id " +
                    "INNER JOIN subjects s " +
                    "ON a.subject_id=s.id";

                using MySqlDataAdapter da =
                    new(sql, con);

                System.Data.DataTable dt =
                    new();

                da.Fill(dt);

                grid.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }
    }

    // =====================================================
    // STUDENT DASHBOARD
    // =====================================================

    public class StudentDashboard : Form
    {
        List<Question> questions = new();
        int currentIndex = 0;
        int score = 0;
        int subjectId = 0;

        Label lblQuestion = new();
        RadioButton rA = new();
        RadioButton rB = new();
        RadioButton rC = new();
        RadioButton rD = new();
        Button btnNext = new();

        void LoadQuestions(int subjectId)
        {
            questions.Clear();

            using MySqlConnection con = new(Program.Conn);
            con.Open();

            string sql =
                "SELECT * FROM questions " +
                "WHERE subject_id=@id AND difficulty=@diff";

            using MySqlCommand cmd = new(sql, con);

            cmd.Parameters.AddWithValue("@id", subjectId);
            cmd.Parameters.AddWithValue("@diff", cbDifficulty.Text.ToLower());

            using MySqlDataReader rd = cmd.ExecuteReader();

            while (rd.Read())
            {
                questions.Add(new Question
                {
                    Id = Convert.ToInt32(rd["id"]),
                    Text = rd["question_text"].ToString(),
                    A = rd["option_a"].ToString(),
                    B = rd["option_b"].ToString(),
                    C = rd["option_c"].ToString(),
                    D = rd["option_d"].ToString(),
                    Answer = rd["correct_option"].ToString()
                });
            }
        }

        void BuildQuizUI()
        {
            Panel quiz = new()
            {
                Size = new Size(800, 400),
                Location = new Point(700, 180),
                BackColor = Color.White
            };

            if (lblQuestion.Parent != null)
                return;

            Controls.Add(quiz);

            lblQuestion = new Label()
            {
                Text = "Question",
                Font = new Font(
                    "Segoe UI",
                    14,
                    FontStyle.Bold),

                AutoSize = true,
                Location = new Point(20, 20)
            };

            quiz.Controls.Add(lblQuestion);

            rA = new RadioButton()
            {
                Location = new Point(20, 80),
                Width = 600
            };

            rB = new RadioButton()
            {
                Location = new Point(20, 120),
                Width = 600
            };

            rC = new RadioButton()
            {
                Location = new Point(20, 160),
                Width = 600
            };

            rD = new RadioButton()
            {
                Location = new Point(20, 200),
                Width = 600
            };

            quiz.Controls.Add(rA);
            quiz.Controls.Add(rB);
            quiz.Controls.Add(rC);
            quiz.Controls.Add(rD);

            btnNext = new Button()
            {
                Text = "NEXT",
                Width = 200,
                Height = 40,
                Location = new Point(20, 260),
                BackColor =
                    Color.FromArgb(0, 180, 216),

                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnNext.Click +=
                (s, e) => NextQuestion();

            quiz.Controls.Add(btnNext);
        }

        void ShowQuestion()
        {
            var q = questions[currentIndex];

            lblQuestion.Text = q.Text;

            rA.Text = q.A;
            rB.Text = q.B;
            rC.Text = q.C;
            rD.Text = q.D;

            rA.Checked =
            rB.Checked =
            rC.Checked =
            rD.Checked = false;
        }

        void NextQuestion()
        {
            var q = questions[currentIndex];

            string answer = "";

            if (rA.Checked) answer = "A";
            else if (rB.Checked) answer = "B";
            else if (rC.Checked) answer = "C";
            else if (rD.Checked) answer = "D";

            if (answer == q.Answer.Trim().ToUpper())
                score++;

            currentIndex++;

            if (currentIndex < questions.Count)
            {
                ShowQuestion();
            }
            else
            {
                SaveResult();

                MessageBox.Show(
                    $"Finished!\nScore: {score}/{questions.Count}");
            }
        }

        void SaveResult()
        {
            using MySqlConnection con =
                new(Program.Conn);

            con.Open();

            string sql =
                "INSERT INTO attempts " +
                "(user_id,subject_id,difficulty,score,total_items) " +
                "VALUES(@u,@s,@d,@sc,@t)";

            using MySqlCommand cmd =
                new(sql, con);

            cmd.Parameters.AddWithValue(
                "@u",
                currentUserId);

            cmd.Parameters.AddWithValue(
                "@s",
                subjectId);

            cmd.Parameters.AddWithValue(
                "@d",
                cbDifficulty.Text);

            cmd.Parameters.AddWithValue(
                "@sc",
                score);

            cmd.Parameters.AddWithValue(
                "@t",
                questions.Count);

            cmd.ExecuteNonQuery();
        }

        int currentUserId;
        string currentUserName;

        ComboBox cbSubject = new();
        ComboBox cbDifficulty = new();
        ComboBox cbItems = new();

        public StudentDashboard(
            int userId,
            string user)
        {
            currentUserId = userId;
            currentUserName = user;

            Text = "Student Dashboard";

            WindowState =
                FormWindowState.Maximized;

            BackColor =
                Color.FromArgb(240, 244, 255);

            Label title = new()
            {
                Text = $"Welcome Student\n{user}",
                Font = new Font(
                    "Segoe UI",
                    28,
                    FontStyle.Bold),
                AutoSize = true,
                Location = new Point(50, 50)
            };

            Controls.Add(title);

            Panel quizPanel = new()
            {
                Size = new Size(600, 350),
                Location = new Point(50, 180),
                BackColor = Color.White
            };

            Controls.Add(quizPanel);

            AddQuizLabel(
                quizPanel,
                "Subject",
                40);

            cbSubject =
                AddCombo(quizPanel, 70);

            cbSubject.Items.AddRange(
                new string[]
                {
                    "Math",
                    "Science",
                    "Filipino"
                });

            cbSubject.SelectedIndex = 0;

            AddQuizLabel(
                quizPanel,
                "Difficulty",
                130);

            cbDifficulty =
                AddCombo(quizPanel, 160);

            cbDifficulty.Items.AddRange(
                new string[]
                {
                    "Easy",
                    "Medium",
                    "Hard"
                });

            cbDifficulty.SelectedIndex = 0;

            AddQuizLabel(
                quizPanel,
                "Items",
                220);

            cbItems =
                AddCombo(quizPanel, 250);

            cbItems.Items.AddRange(
                new string[]
                {
                    "20",
                    "30",
                    "50"
                });

            cbItems.SelectedIndex = 0;

            Button btnQuiz = new()
            {
                Text = "START QUIZ",
                Width = 200,
                Height = 45,
                Location = new Point(20, 300),
                BackColor =
                    Color.FromArgb(0, 180, 216),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnQuiz.Click += StartQuiz;

            quizPanel.Controls.Add(btnQuiz);
        }

        void AddQuizLabel(
            Control c,
            string text,
            int top)
        {
            c.Controls.Add(new Label()
            {
                Text = text,
                Location = new Point(20, top),
                Font = new Font("Segoe UI", 10)
            });
        }

        ComboBox AddCombo(
            Control c,
            int top)
        {
            ComboBox cb = new()
            {
                Width = 500,
                Location = new Point(20, top),
                Font = new Font("Segoe UI", 11),
                DropDownStyle =
                    ComboBoxStyle.DropDownList
            };

            c.Controls.Add(cb);

            return cb;
        }

        public class QuizForm : Form
        {
            int userId;
            string userName;
            List<LoginForm.Question> questions;
            int index = 0;
            int score = 0;

            Label lblQ = new();
            RadioButton a = new();
            RadioButton b = new();
            RadioButton c = new();
            RadioButton d = new();

            Button btnNext = new();

            public QuizForm(int uid, string name, List<LoginForm.Question> q)
            {
                userId = uid;
                userName = name;
                questions = q;

                Text = "Quiz Window";
                Size = new Size(800, 500);
                StartPosition = FormStartPosition.CenterScreen;

                BuildUI();
                ShowQ();
            }

            void BuildUI()
            {
                lblQ = new Label()
                {
                    Location = new Point(30, 30),
                    Size = new Size(700, 60),
                    Font = new Font("Segoe UI", 12, FontStyle.Bold)
                };

                Controls.Add(lblQ);

                a = new RadioButton() { Location = new Point(30, 120), Width = 600 };
                b = new RadioButton() { Location = new Point(30, 160), Width = 600 };
                c = new RadioButton() { Location = new Point(30, 200), Width = 600 };
                d = new RadioButton() { Location = new Point(30, 240), Width = 600 };

                Controls.Add(a);
                Controls.Add(b);
                Controls.Add(c);
                Controls.Add(d);

                btnNext = new Button()
                {
                    Text = "NEXT",
                    Location = new Point(30, 300),
                    Width = 200,
                    BackColor = Color.SteelBlue,
                    ForeColor = Color.White
                };

                btnNext.Click += Next;
                Controls.Add(btnNext);
            }

            void ShowQ()
            {
                var q = questions[index];

                lblQ.Text = q.Text;
                a.Text = "A. " + q.A;
                b.Text = "B. " + q.B;
                c.Text = "C. " + q.C;
                d.Text = "D. " + q.D;
            }

            void Next(object sender, EventArgs e)
            {
                var q = questions[index];

                string ans = "";
                if (a.Checked) ans = "A";
                else if (b.Checked) ans = "B";
                else if (c.Checked) ans = "C";
                else if (d.Checked) ans = "D";

                if (ans == q.Answer.Trim().ToUpper())
                    score++;

                index++;

                if (index < questions.Count)
                {
                    ShowQ();
                }
                else
                {
                    MessageBox.Show($"Score: {score}/{questions.Count}");

                    // 👉 LOGOUT AFTER QUIZ
                    this.Hide();
                    new LoginForm().Show();
                }
            }
        }

        // START QUIZ
        void StartQuiz(object sender, EventArgs e)
        {
            try
            {
                using MySqlConnection con = new(Program.Conn);
                con.Open();

                string getSubject =
                    "SELECT id FROM subjects WHERE name=@name";

                using MySqlCommand cmd = new(getSubject, con);
                cmd.Parameters.AddWithValue("@name", cbSubject.Text);

                object result = cmd.ExecuteScalar();

                if (result == null)
                {
                    MessageBox.Show("Subject not found");
                    return;
                }

                subjectId = Convert.ToInt32(result);

                LoadQuestions(subjectId);

                if (questions.Count > int.Parse(cbItems.Text))
                {
                    questions = questions.Take(int.Parse(cbItems.Text)).ToList();
                }

                if (questions.Count == 0)
                {
                    MessageBox.Show("No questions found!");
                    return;
                }

                // 👉 OPEN QUIZ FORM
                QuizForm qf = new QuizForm(
                    currentUserId,
                    currentUserName,
                    questions
                );

                qf.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}