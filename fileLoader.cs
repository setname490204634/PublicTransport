using core;
using PublicTransport.tests;

namespace PublicTransport
{
    public class fileLoader
    {
        public static void processFolder(string folderPath, Model M, Form1 F)
        {
            try
            {
                string[] files = Directory.GetFiles(folderPath, "*.txt");

                foreach (string file in files)
                {
                    string content = File.ReadAllText(file);
                    string name = Path.GetFileName(file).Split('.')[0];
                    M.ProcessFileContent(name, content);
                }
                F.setFilesLoeaded(true);
                foreach (var line in M.Lines.Keys)
                {
                    F.addLineToList(line);
                }
                M.InitializeSimulation();
            }
            catch (Exception ex)
            {
                F.setFilesLoeaded(false);
                MessageBox.Show($"Error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void processFolderTests(string folderPath, Model M)
        {
            string[] files = Directory.GetFiles(folderPath, "*.txt");
            foreach (string file in files)
            {
                string content = File.ReadAllText(file);
                string name = Path.GetFileName(file).Split('.')[0];
                M.ProcessFileContent(name, content);
            }
            M.InitializeSimulation();
        }
    }
}
