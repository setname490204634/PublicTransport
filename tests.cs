using core;

namespace PublicTransport.tests
{
    public class Tests
    {
        public static void RunAllTests()
        {
            testDataExists();
            ModelLoading();
            Transporters();
            Stations();
        }

        public static void testDataExists()
        {
            string currentDirectory = Directory.GetCurrentDirectory();
            string folderPath = Path.Combine(currentDirectory, "testData\\Praha");

            bool folderExists = Directory.Exists(folderPath);
            string[] files = Directory.GetFiles(folderPath);

            if (!folderExists)
            {
                throw new Exception("folder with test data is missing");
            }
        }

        public static void ModelLoading()
        {
            string currentDirectory = Directory.GetCurrentDirectory();
            string folderPath = Path.Combine(currentDirectory, "testData\\Praha");

            Form1 F = new Form1();
            Model M = new Model(Path.GetFileName(folderPath), F);
            fileLoader.processFolderTests(folderPath, M);

            if (M.Lines.Count <= 0)
            {
                throw new Exception("Lines are not loaded");
            }
            if (M.Passengers.Count != 0)
            {
                throw new Exception($"Passengers count is {M.Passengers.Count}, Expected 0");
            }
            M.AddPersons(0);
            if (M.Passengers.Count != 0)
            {
                throw new Exception($"Passengers count is {M.Passengers.Count}, Expected 0");
            }
            M.AddPersons(100);
            if (M.Passengers.Count != 100)
            {
                throw new Exception($"Passengers count is {M.Passengers.Count}, Expected 100");
            }
            if (M.Time != 0)
            {
                throw new Exception($"Time is {M.Time}, Expected 0");
            }
        }
        public static void Transporters()
        {
            string currentDirectory = Directory.GetCurrentDirectory();
            string folderPath = Path.Combine(currentDirectory, "testData\\Praha");

            Form1 F = new Form1();
            Model M = new Model(Path.GetFileName(folderPath), F);
            fileLoader.processFolderTests(folderPath, M);
            M.NextSteps(1);

            if (M.Lines["A"].Transporters.Count == 0)
            {
                throw new Exception($"no transporters added");
            }
            if (M.Lines["C"].Transporters.Count == 0)
            {
                throw new Exception($"no transporters added");
            }

            M.NextSteps(1000);

            if (M.Lines["A"].Transporters.Count > 100)//transporter is only removed once its back so that also test if transportes move
            {
                throw new Exception($"transporters are not being removed");
            }
        }
        public static void Stations()
        {
            string currentDirectory = Directory.GetCurrentDirectory();
            string folderPath = Path.Combine(currentDirectory, "testData\\Praha");

            Form1 F = new Form1();
            Model M = new Model(Path.GetFileName(folderPath), F);
            fileLoader.processFolderTests(folderPath, M);

            foreach (Station S in M.Stations.Values)
            {
                if (S.Directions.Count == 0)
                {
                    throw new Exception($"station {S.Name} is missing directions");
                }
            }

            Station Florenc = M.StationByName("Florenc");
            if (Florenc.Directions.Count != 4)
            {
                throw new Exception($"2 lines are have common staion {Florenc.Name} and its missing directions");
            }

            Passenger P = new Passenger(1, "Martin", Florenc, M, 0);
            Florenc.GetMeInQueue(Florenc.Directions[0], P);
            if (Florenc.Queues[Florenc.Directions[0]].Count != 1)
            {
                throw new Exception($"passenger at {Florenc.Name} is not in queue");
            }
        }
    }
}
