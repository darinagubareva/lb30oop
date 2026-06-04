using System;
using System.Drawing;
using System.IO;
using System.Net;
using System.Text;
using System.Windows.Forms;

namespace lb30oop
{
    public partial class Form1 : Form
    {
        private TextBox hostBox;
        private TextBox userBox;
        private TextBox passBox;
        private TextBox pathBox;
        private TextBox nameBox;
        private TextBox newNameBox;
        private TextBox appendBox;
        private ListBox listBox;
        private TreeView treeView;
        private RichTextBox logBox;
        private CheckBox fullViewCheck;

        private string settingsFile = "ftp_settings.txt";

        public Form1()
        {
            InitializeComponent();
            BuildInterface();
            LoadSettings();
        }

        private void BuildInterface()
        {
            Controls.Clear();

            Text = "ЛР30. FTP клієнт";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1180, 720);
            Font = new Font("Segoe UI", 10);

            Label title = new Label();
            title.Text = "FTP клієнт";
            title.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            title.Location = new Point(15, 10);
            title.Size = new Size(300, 40);
            Controls.Add(title);

            GroupBox settingsBox = new GroupBox();
            settingsBox.Text = "Підключення";
            settingsBox.Location = new Point(15, 60);
            settingsBox.Size = new Size(1145, 95);
            Controls.Add(settingsBox);

            AddLabel(settingsBox, "Host:", 15, 30, 45);
            hostBox = AddTextBox(settingsBox, "ftp://127.0.0.1/", 65, 27, 240);

            AddLabel(settingsBox, "User:", 320, 30, 45);
            userBox = AddTextBox(settingsBox, "user", 365, 27, 120);

            AddLabel(settingsBox, "Pass:", 500, 30, 45);
            passBox = AddTextBox(settingsBox, "12345", 545, 27, 120);
            passBox.PasswordChar = '*';

            AddLabel(settingsBox, "Шлях:", 680, 30, 55);
            pathBox = AddTextBox(settingsBox, "/", 735, 27, 170);

            Button connectButton = AddButton(settingsBox, "Підключитись", 920, 25, 130);
            connectButton.Click += connectButton_Click;

            Button saveSettingsButton = AddButton(settingsBox, "Зберегти налаштування", 920, 58, 180);
            saveSettingsButton.Click += saveSettingsButton_Click;

            Button showSettingsButton = AddButton(settingsBox, "Показати", 735, 58, 100);
            showSettingsButton.Click += showSettingsButton_Click;

            fullViewCheck = new CheckBox();
            fullViewCheck.Text = "Повний список LIST";
            fullViewCheck.Location = new Point(65, 60);
            fullViewCheck.Size = new Size(170, 25);
            fullViewCheck.Checked = true;
            settingsBox.Controls.Add(fullViewCheck);

            GroupBox listGroup = new GroupBox();
            listGroup.Text = "Список FTP";
            listGroup.Location = new Point(15, 165);
            listGroup.Size = new Size(540, 330);
            Controls.Add(listGroup);

            listBox = new ListBox();
            listBox.Location = new Point(15, 25);
            listBox.Size = new Size(510, 285);
            listBox.SelectedIndexChanged += listBox_SelectedIndexChanged;
            listGroup.Controls.Add(listBox);

            GroupBox treeGroup = new GroupBox();
            treeGroup.Text = "TreeView";
            treeGroup.Location = new Point(570, 165);
            treeGroup.Size = new Size(280, 330);
            Controls.Add(treeGroup);

            treeView = new TreeView();
            treeView.Location = new Point(15, 25);
            treeView.Size = new Size(250, 285);
            treeGroup.Controls.Add(treeView);

            GroupBox commandBox = new GroupBox();
            commandBox.Text = "FTP команди";
            commandBox.Location = new Point(865, 165);
            commandBox.Size = new Size(295, 330);
            Controls.Add(commandBox);

            AddLabel(commandBox, "Назва:", 15, 30, 70);
            nameBox = AddTextBox(commandBox, "", 90, 27, 180);

            AddLabel(commandBox, "Нова назва:", 15, 65, 90);
            newNameBox = AddTextBox(commandBox, "", 110, 62, 160);

            AddLabel(commandBox, "Текст APPE:", 15, 100, 90);
            appendBox = AddTextBox(commandBox, "Hello FTP", 110, 97, 160);

            Button uploadButton = AddButton(commandBox, "STOR: завантажити файл", 15, 135, 255);
            uploadButton.Click += uploadButton_Click;

            Button uploadManyButton = AddButton(commandBox, "STOR: група файлів", 15, 170, 255);
            uploadManyButton.Click += uploadManyButton_Click;

            Button uploadFolderButton = AddButton(commandBox, "Завантажити папку", 15, 205, 255);
            uploadFolderButton.Click += uploadFolderButton_Click;

            Button downloadButton = AddButton(commandBox, "RETR: скачати", 15, 240, 120);
            downloadButton.Click += downloadButton_Click;

            Button deleteButton = AddButton(commandBox, "DELE: видалити", 150, 240, 120);
            deleteButton.Click += deleteButton_Click;

            Button createDirButton = AddButton(commandBox, "MKD: папка", 15, 275, 120);
            createDirButton.Click += createDirButton_Click;

            Button removeDirButton = AddButton(commandBox, "RMD: папка", 150, 275, 120);
            removeDirButton.Click += removeDirButton_Click;

            Button refreshButton = AddButton(this, "NLIST/LIST оновити", 15, 505, 150);
            refreshButton.Click += connectButton_Click;

            Button renameButton = AddButton(this, "RENAME", 175, 505, 100);
            renameButton.Click += renameButton_Click;

            Button sizeButton = AddButton(this, "SIZE", 285, 505, 80);
            sizeButton.Click += sizeButton_Click;

            Button dateButton = AddButton(this, "MDTM", 375, 505, 80);
            dateButton.Click += dateButton_Click;

            Button appendButton = AddButton(this, "APPE", 465, 505, 80);
            appendButton.Click += appendButton_Click;

            Button clearButton = AddButton(this, "Очистити лог", 555, 505, 110);
            clearButton.Click += clearButton_Click;

            logBox = new RichTextBox();
            logBox.Location = new Point(15, 545);
            logBox.Size = new Size(1145, 160);
            logBox.ReadOnly = true;
            logBox.Font = new Font("Consolas", 10);
            Controls.Add(logBox);
        }

        private Label AddLabel(Control parent, string text, int x, int y, int w)
        {
            Label label = new Label();
            label.Text = text;
            label.Location = new Point(x, y);
            label.Size = new Size(w, 25);
            parent.Controls.Add(label);
            return label;
        }

        private TextBox AddTextBox(Control parent, string text, int x, int y, int w)
        {
            TextBox box = new TextBox();
            box.Text = text;
            box.Location = new Point(x, y);
            box.Size = new Size(w, 25);
            parent.Controls.Add(box);
            return box;
        }

        private Button AddButton(Control parent, string text, int x, int y, int w)
        {
            Button button = new Button();
            button.Text = text;
            button.Location = new Point(x, y);
            button.Size = new Size(w, 30);
            parent.Controls.Add(button);
            return button;
        }

        private void connectButton_Click(object sender, EventArgs e)
        {
            LoadFtpList();
        }

        private void LoadFtpList()
        {
            listBox.Items.Clear();
            treeView.Nodes.Clear();

            try
            {
                string method = fullViewCheck.Checked
                    ? WebRequestMethods.Ftp.ListDirectoryDetails
                    : WebRequestMethods.Ftp.ListDirectory;

                FtpWebRequest request = CreateRequest(pathBox.Text, method);

                using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                using (Stream stream = response.GetResponseStream())
                using (StreamReader reader = new StreamReader(stream))
                {
                    TreeNode root = new TreeNode(pathBox.Text);
                    treeView.Nodes.Add(root);

                    while (!reader.EndOfStream)
                    {
                        string line = reader.ReadLine();
                        listBox.Items.Add(line);

                        string name = ExtractName(line);
                        if (name != "" && name != "." && name != "..")
                        {
                            root.Nodes.Add(name);
                        }
                    }

                    root.Expand();
                    AddLog("LIST/NLIST виконано. " + response.StatusDescription);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка підключення: " + ex.Message);
                AddLog("Помилка: " + ex.Message);
            }
        }

        private FtpWebRequest CreateRequest(string remotePath, string method)
        {
            string uri = BuildUri(remotePath);

            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(uri);
            request.Credentials = new NetworkCredential(userBox.Text, passBox.Text);
            request.Method = method;
            request.UseBinary = true;
            request.KeepAlive = false;
            request.UsePassive = true;

            return request;
        }

        private string BuildUri(string remotePath)
        {
            string host = hostBox.Text.Trim();

            if (!host.StartsWith("ftp://"))
            {
                host = "ftp://" + host;
            }

            if (!host.EndsWith("/"))
            {
                host += "/";
            }

            remotePath = remotePath.Trim();

            if (remotePath == "" || remotePath == "/")
            {
                return host;
            }

            if (remotePath.StartsWith("/"))
            {
                remotePath = remotePath.Substring(1);
            }

            return host + remotePath;
        }

        private string CurrentFolder()
        {
            string p = pathBox.Text.Trim();

            if (p == "")
            {
                return "/";
            }

            if (!p.EndsWith("/"))
            {
                p += "/";
            }

            return p;
        }

        private string SelectedRemotePath()
        {
            string name = nameBox.Text.Trim();

            if (name == "")
            {
                return CurrentFolder();
            }

            return CurrentFolder() + name;
        }

        private string ExtractName(string line)
        {
            if (line == null)
            {
                return "";
            }

            line = line.Trim();

            if (!fullViewCheck.Checked)
            {
                return line;
            }

            string[] parts = line.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length == 0)
            {
                return "";
            }

            return parts[parts.Length - 1];
        }

        private void listBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox.SelectedItem != null)
            {
                nameBox.Text = ExtractName(listBox.SelectedItem.ToString());
            }
        }

        private void uploadButton_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Усі файли|*.*";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                UploadFile(dialog.FileName, CurrentFolder() + Path.GetFileName(dialog.FileName));
                LoadFtpList();
            }
        }

        private void uploadManyButton_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Усі файли|*.*";
            dialog.Multiselect = true;

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                foreach (string file in dialog.FileNames)
                {
                    UploadFile(file, CurrentFolder() + Path.GetFileName(file));
                }

                LoadFtpList();
            }
        }

        private void uploadFolderButton_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog dialog = new FolderBrowserDialog();

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                string folderName = Path.GetFileName(dialog.SelectedPath);
                string remoteFolder = CurrentFolder() + folderName;

                CreateDirectory(remoteFolder);
                UploadFolder(dialog.SelectedPath, remoteFolder);

                LoadFtpList();
                MessageBox.Show("Папку завантажено");
            }
        }

        private void UploadFolder(string localFolder, string remoteFolder)
        {
            foreach (string file in Directory.GetFiles(localFolder))
            {
                string remoteFile = remoteFolder + "/" + Path.GetFileName(file);
                UploadFile(file, remoteFile);
            }

            foreach (string dir in Directory.GetDirectories(localFolder))
            {
                string newRemoteFolder = remoteFolder + "/" + Path.GetFileName(dir);
                CreateDirectory(newRemoteFolder);
                UploadFolder(dir, newRemoteFolder);
            }
        }

        private void UploadFile(string localFile, string remoteFile)
        {
            try
            {
                FtpWebRequest request = CreateRequest(remoteFile, WebRequestMethods.Ftp.UploadFile);
                byte[] data = File.ReadAllBytes(localFile);

                using (Stream stream = request.GetRequestStream())
                {
                    stream.Write(data, 0, data.Length);
                }

                using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                {
                    AddLog("STOR: " + Path.GetFileName(localFile) + " | " + response.StatusDescription);
                }
            }
            catch (Exception ex)
            {
                AddLog("Помилка STOR: " + ex.Message);
                MessageBox.Show("Помилка завантаження: " + ex.Message);
            }
        }

        private void downloadButton_Click(object sender, EventArgs e)
        {
            if (nameBox.Text.Trim() == "")
            {
                MessageBox.Show("Виберіть або введіть назву файлу");
                return;
            }

            SaveFileDialog dialog = new SaveFileDialog();
            dialog.FileName = nameBox.Text.Trim();

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    FtpWebRequest request = CreateRequest(SelectedRemotePath(), WebRequestMethods.Ftp.DownloadFile);

                    using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                    using (Stream ftpStream = response.GetResponseStream())
                    using (FileStream fileStream = new FileStream(dialog.FileName, FileMode.Create))
                    {
                        ftpStream.CopyTo(fileStream);
                        AddLog("RETR: файл скачано. " + response.StatusDescription);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка скачування: " + ex.Message);
                    AddLog("Помилка RETR: " + ex.Message);
                }
            }
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            if (nameBox.Text.Trim() == "")
            {
                MessageBox.Show("Введіть назву файлу");
                return;
            }

            ExecuteSimpleCommand(SelectedRemotePath(), WebRequestMethods.Ftp.DeleteFile, "DELE");
            LoadFtpList();
        }

        private void createDirButton_Click(object sender, EventArgs e)
        {
            if (nameBox.Text.Trim() == "")
            {
                MessageBox.Show("Введіть назву папки");
                return;
            }

            CreateDirectory(SelectedRemotePath());
            LoadFtpList();
        }

        private void CreateDirectory(string remotePath)
        {
            try
            {
                ExecuteSimpleCommand(remotePath, WebRequestMethods.Ftp.MakeDirectory, "MKD");
            }
            catch
            {
            }
        }

        private void removeDirButton_Click(object sender, EventArgs e)
        {
            if (nameBox.Text.Trim() == "")
            {
                MessageBox.Show("Введіть назву папки");
                return;
            }

            ExecuteSimpleCommand(SelectedRemotePath(), WebRequestMethods.Ftp.RemoveDirectory, "RMD");
            LoadFtpList();
        }

        private void renameButton_Click(object sender, EventArgs e)
        {
            if (nameBox.Text.Trim() == "" || newNameBox.Text.Trim() == "")
            {
                MessageBox.Show("Введіть стару і нову назву");
                return;
            }

            try
            {
                FtpWebRequest request = CreateRequest(SelectedRemotePath(), WebRequestMethods.Ftp.Rename);
                request.RenameTo = newNameBox.Text.Trim();

                using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                {
                    AddLog("RENAME: " + response.StatusDescription);
                }

                LoadFtpList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка перейменування: " + ex.Message);
                AddLog("Помилка RENAME: " + ex.Message);
            }
        }

        private void sizeButton_Click(object sender, EventArgs e)
        {
            if (nameBox.Text.Trim() == "")
            {
                MessageBox.Show("Введіть назву файлу");
                return;
            }

            try
            {
                FtpWebRequest request = CreateRequest(SelectedRemotePath(), WebRequestMethods.Ftp.GetFileSize);

                using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                {
                    AddLog("SIZE: " + nameBox.Text + " = " + response.ContentLength + " байт");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка SIZE: " + ex.Message);
                AddLog("Помилка SIZE: " + ex.Message);
            }
        }

        private void dateButton_Click(object sender, EventArgs e)
        {
            if (nameBox.Text.Trim() == "")
            {
                MessageBox.Show("Введіть назву файлу");
                return;
            }

            try
            {
                FtpWebRequest request = CreateRequest(SelectedRemotePath(), WebRequestMethods.Ftp.GetDateTimestamp);

                using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                {
                    AddLog("MDTM: дата зміни = " + response.LastModified);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка MDTM: " + ex.Message);
                AddLog("Помилка MDTM: " + ex.Message);
            }
        }

        private void appendButton_Click(object sender, EventArgs e)
        {
            if (nameBox.Text.Trim() == "")
            {
                MessageBox.Show("Введіть назву файлу");
                return;
            }

            try
            {
                FtpWebRequest request = CreateRequest(SelectedRemotePath(), WebRequestMethods.Ftp.AppendFile);
                byte[] data = Encoding.UTF8.GetBytes(appendBox.Text + Environment.NewLine);

                using (Stream stream = request.GetRequestStream())
                {
                    stream.Write(data, 0, data.Length);
                }

                using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                {
                    AddLog("APPE: текст додано. " + response.StatusDescription);
                }

                LoadFtpList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка APPE: " + ex.Message);
                AddLog("Помилка APPE: " + ex.Message);
            }
        }

        private void ExecuteSimpleCommand(string remotePath, string method, string commandName)
        {
            try
            {
                FtpWebRequest request = CreateRequest(remotePath, method);

                using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                {
                    AddLog(commandName + ": " + response.StatusDescription);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка " + commandName + ": " + ex.Message);
                AddLog("Помилка " + commandName + ": " + ex.Message);
            }
        }

        private void saveSettingsButton_Click(object sender, EventArgs e)
        {
            SaveSettings();
            MessageBox.Show("Налаштування збережено");
        }

        private void SaveSettings()
        {
            string[] lines =
            {
                hostBox.Text,
                userBox.Text,
                passBox.Text,
                pathBox.Text,
                fullViewCheck.Checked.ToString()
            };

            File.WriteAllLines(settingsFile, lines, Encoding.UTF8);
            AddLog("Налаштування збережено у файл " + settingsFile);
        }

        private void LoadSettings()
        {
            if (!File.Exists(settingsFile))
            {
                return;
            }

            try
            {
                string[] lines = File.ReadAllLines(settingsFile, Encoding.UTF8);

                if (lines.Length >= 5)
                {
                    hostBox.Text = lines[0];
                    userBox.Text = lines[1];
                    passBox.Text = lines[2];
                    pathBox.Text = lines[3];
                    fullViewCheck.Checked = bool.Parse(lines[4]);
                }

                AddLog("Налаштування завантажено");
            }
            catch
            {
            }
        }

        private void showSettingsButton_Click(object sender, EventArgs e)
        {
            Form form = new Form();
            form.Text = "Налаштування FTP клієнта";
            form.StartPosition = FormStartPosition.CenterParent;
            form.ClientSize = new Size(430, 250);
            form.Font = new Font("Segoe UI", 10);

            RichTextBox box = new RichTextBox();
            box.Dock = DockStyle.Fill;
            box.ReadOnly = true;
            box.Font = new Font("Consolas", 10);
            box.Text =
                "Host: " + hostBox.Text + "\n" +
                "User: " + userBox.Text + "\n" +
                "Password: " + passBox.Text + "\n" +
                "Path: " + pathBox.Text + "\n" +
                "Full LIST: " + fullViewCheck.Checked + "\n" +
                "Settings file: " + Path.GetFullPath(settingsFile);

            form.Controls.Add(box);
            form.ShowDialog();
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            logBox.Clear();
        }

        private void AddLog(string text)
        {
            string line = "[" + DateTime.Now.ToString("HH:mm:ss") + "] " + text + "\n";
            logBox.AppendText(line);
            logBox.SelectionStart = logBox.Text.Length;
            logBox.ScrollToCaret();
        }
    }
}