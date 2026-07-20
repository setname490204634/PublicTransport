using core;
using PublicTransport.tests;
using System.Windows.Forms;

namespace PublicTransport
{
    public partial class Form1 : Form
    {
        const bool runTests = false;//for any release change to false

        public Model M;
        const int textBoxLines = 30;
        Queue<string> lines = new Queue<string>();// Text lines to print, not to be confused with model lines
        private bool filesLoaded = false;
        private bool running = false;
        string logFilePath;
        string csvFilePath;
        private bool logFile = false;

        public Form1()
        {
            InitializeComponent();
            this.Text = "Public Transport Simulator";
        }

        private void form1_Load(object sender, EventArgs e)
        {
            if (runTests)
            {
                Tests.RunAllTests();
            }
        }

        private void chooseDataFolder(object sender, EventArgs e) // Loads transport system from folder
        {
            using (FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog())
            {
                if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
                {
                    string selectedPath = folderBrowserDialog.SelectedPath;
                    this.Text = Path.GetFileName(selectedPath);
                    this.M = new Model(Path.GetFileName(selectedPath), this);
                    fileLoader.processFolder(selectedPath, M, this);
                }
            }
        }

        public void addLineToList(string line)
        {
            LineComboBox.Items.Add(line);
        }

        public void addLog(string message)//add log to print
        {
            ConsoleF.Text = "";
            if (logFile)
            {
                File.AppendAllText(logFilePath, message + "\n");
            }
            if (lines.Count >= textBoxLines)
            {
                lines.Dequeue();
            }
            lines.Enqueue(message);
        }

        public void addCSVlog(string line)
        {
            if (logFile)
            {
                File.AppendAllText(csvFilePath, line + "\n");
            }
        }

        public void logAll()//print last [textBoxLines] lines of log
        {
            ConsoleF.Text = "";
            List<string> linesList = lines.ToList();

            for (int i = 0; i < linesList.Count; i++)
            {
                ConsoleF.Text += linesList[i] + Environment.NewLine;
            }
        }

        public void setFilesLoeaded(bool b)
        {
            filesLoaded = b;
        }

        public void setTime(int time)//change the displayed time
        {
            this.formTime.Text = time.ToString();
        }

        private void addPersonsAcrossAllStations(object sender, EventArgs e)//adds persons to random stations
        {
            if (check(passengersToAdd.Text))
            {
                M.AddPersons(Int32.Parse(passengersToAdd.Text));
            }
            else return;
        }

        private void runSteps(object sender, EventArgs e)//run the simulation
        {
            if (check(steps.Text))
            {
                M.NextSteps(Int32.Parse(steps.Text) - 1);
            }
            else return;
        }

        private bool check(string number = "0")//this function prevents wrong input from user
        {
            try
            {
                Int32.Parse(number);
            }
            catch (FormatException)
            {
                MessageBox.Show($"{number} is not a number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!filesLoaded)
            {
                MessageBox.Show($"Files are missing or file loading failed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private void lineSelectedIndexChanged(object sender, EventArgs e)//changes station ComboBox options and displays line parameters
        {
            if (LineComboBox.SelectedItem != null && M.Lines.ContainsKey(LineComboBox.SelectedItem.ToString()))
            {
                string selectedLineName = LineComboBox.SelectedItem.ToString();
                Line selectedLine = M.Lines[selectedLineName];
                period.Text = selectedLine.period.ToString();
                capacity.Text = selectedLine.Capacity.ToString();
                stationComboBox.Items.Clear();
                for (int i = 0; i < selectedLine.Stations.Length; i++)
                {
                    stationComboBox.Items.Add(selectedLine.Stations[i].s.Name);
                }
            }
            else
            {
                period.Text = "";
                capacity.Text = "";
                MessageBox.Show($"Invalid line", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void changeLineParameters(object sender, EventArgs e)//changes line parameters based on user input in text boxes
        {
            if (LineComboBox.SelectedItem != null && M.Lines.ContainsKey(LineComboBox.SelectedItem.ToString()))
            {
                string selectedLineName = LineComboBox.SelectedItem.ToString();
                Line selectedLine = M.Lines[selectedLineName];
                if (!check(period.Text))
                    return;
                if (!check(capacity.Text))
                    return;
                selectedLine.period = Int32.Parse(period.Text);
                selectedLine.Capacity = Int32.Parse(capacity.Text);
                addLog($"time {M.Time}, type ParameterChange, process name {selectedLine.Name}, period changed to {selectedLine.period}");
                addLog($"time {M.Time}, type ParameterChange, process name {selectedLine.Name}, capacity changed to  {selectedLine.Capacity}");
            }
            else
            {
                MessageBox.Show($"Invalid line", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void stationSelectedIndexChanged(object sender, EventArgs e)
        {
            if (stationComboBox.SelectedIndex != null && M.Stations.ContainsKey(stationComboBox.SelectedItem.ToString()))
            {
                Station S = M.StationByName(stationComboBox.SelectedItem.ToString());
                label10.Text = S.GetQueuesTotalLength().ToString();
            }
            else
            {
                MessageBox.Show($"Invalid station", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void toStationAdd(object sender, EventArgs e)//adds passengers heading to chosen station
        {
            if (stationComboBox.SelectedItem != null && M.Stations.ContainsKey(stationComboBox.SelectedItem.ToString()))
            {
                Station S = M.StationByName(stationComboBox.SelectedItem.ToString());
                if (!check(label10.Text.ToString()))
                    return;

                int count = Int32.Parse(from.Text);
                M.AddPersons(count, S);
                label10.Text = S.GetQueuesTotalLength().ToString();
            }
            else
            {
                MessageBox.Show($"Invalid station", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void fromStationAdd(object sender, EventArgs e)//adds passengers to chosen station heading to random stations
        {
            if (stationComboBox.SelectedItem != null && M.Stations.ContainsKey(stationComboBox.SelectedItem.ToString()))
            {
                Station S = M.StationByName(stationComboBox.SelectedItem.ToString());
                if (!check(label10.Text.ToString()))
                    return;
                label10.Text = S.GetQueuesTotalLength().ToString();
                int count = Int32.Parse(to.Text);
                M.AddPersonsTravelingTo(count, S);
            }
            else
            {
                MessageBox.Show($"Invalid station", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void chooseLogFolder(object sender, EventArgs e)//sets log folder and creates files in it
        {
            using (FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog())
            {
                if (folderBrowserDialog.ShowDialog() == DialogResult.OK && check())
                {
                    string selectedPath = folderBrowserDialog.SelectedPath;
                    logFile = true;
                    string customText = this.Text;
                    string dateTimeString = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
                    string logFileName = $"{customText}_{dateTimeString}.txt";
                    string csvFileName = $"{customText}_{dateTimeString}.csv";
                    logFilePath = Path.Combine(selectedPath, logFileName);
                    csvFilePath = Path.Combine(selectedPath, csvFileName);
                    File.AppendAllText(csvFilePath, "time, average travel time, average time spend waiting, curently waiting, total passenger count\n");
                    MessageBox.Show("Files created at: " + selectedPath);
                }
            }
        }
    }
}