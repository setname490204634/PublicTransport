//
// Zapoctovy program NPRG031 
// Made by Jakub Šimek alias SetName
// June 2024
//


using PublicTransport;
namespace core
{
    public enum EventType
    {
        Arrival,
        WakeUp,
        AddTransporter,
        RemoveTransporter
    }

    public abstract class Process
    {
        public int ID; // Internal ID
        public string Name; // Name to print
        public Model Model; // reference to its model

        public abstract void HandleEvent(Event e);
    }

    public class Event
    {
        public int Time;
        public Process Process;
        public EventType Type;
        public string msg;

        public Event(int time, Process process, EventType type, string msg = "")
        {
            this.Time = time;
            this.Process = process;
            this.Type = type;
            this.msg = msg;
        }

        public string getLogText() //used for printing to file as well as text block in form
        {
            return $"time {Time}, type {Type}, process name {Process.Name}, {msg}";
        }
    }

    public class Passenger : Process
    {
        public Station Direction; //terminal station in the current direction
        public Queue<Station> StationsToGo;
        public Station CurStation;
        public Station NextStation;
        public int creationTime;
        public int startedWaiting;
        public int timeSpendWaiting;

        public Passenger(int id, string name, Station curStation, Model model, int creationTime)
        {
            this.ID = id;
            this.Name = name;
            this.CurStation = curStation;
            this.Model = model;
            this.StationsToGo = new Queue<Station>();
            this.creationTime = creationTime;
        }

        public void AddStationToGo(string name)
        {
            StationsToGo.Enqueue(Model.StationByName(name));
        }

        public bool IsAtFinalDestination()
        {
            return (StationsToGo.Count == 0);
        }

        public Station GetNextStation()
        {
            return StationsToGo.Dequeue();
        }

        public void AddRandomStationToGo()//chooses a random target that is possible to directly get to from the current station
        {
            while (true)
            {
                Station newStation = CurStation.GetRandomLine().GetRandomStation();
                if (newStation != CurStation)
                {
                    StationsToGo.Enqueue(newStation);
                    break;
                }
            }
        }

        public void GetTo(Station S)
        {
            //some BFS to find the path to S
            //here is place to add some advanced logic and make the simulation interesting
        }

        public override void HandleEvent(Event e)
        {
            switch (e.Type)
            {
                case EventType.WakeUp://arrival at the station
                    if (IsAtFinalDestination())//is at the final destination
                    {
                        Model.AddTravelTime(e.Time - creationTime);
                        Model.removePerson(this);
                    }
                    else//still has somewhere to go
                    {
                        NextStation = GetNextStation();
                        Line nextLine = CurStation.FindLineByStation(NextStation);
                        Direction = nextLine.GetDirection(CurStation, NextStation);
                        startedWaiting = e.Time;
                        CurStation.GetMeInQueue(Direction, this);
                    }
                    break;
            }
        }
    }

    public class Station : Process
    {
        public List<Station> Directions;
        public List<Line> Lines;
        public Dictionary<Station, Queue<Passenger>> Queues;

        public Station(int id, string name, Model M)
        {
            this.Model = M;
            this.ID = id;
            this.Name = name;
            this.Directions = new List<Station>();
            this.Lines = new List<Line>();
            this.Queues = new Dictionary<Station, Queue<Passenger>>();
        }

        public void AddDirectionIfPossible(Station d)//initialization
        {
            if (!Directions.Contains(d))
            {
                Directions.Add(d);
                Queues.Add(d, new Queue<Passenger>());
            }
        }

        public void AddLineIfPossible(Line l)//initialization
        {
            if (!Lines.Contains(l))
                Lines.Add(l);
        }

        public Line FindLineByStation(Station S)//if you have a station but don't know which line it is
        {
            foreach (Line l in Lines)
            {
                for (int i = 0; i < l.Stations.Count(); i++)
                {
                    if (S == l.Stations[i].s) return l;
                }
            }
            return null;
        }

        public void GetMeInQueue(Station direction, Passenger passenger)
        {
            Queues[direction].Enqueue(passenger);
        }

        public void LoadPassengers(Transporter T, int room, Station direction)//loads passengers to transporter
        {
            while (room > 0 && Queues[direction].Count != 0)
            {
                Passenger P = Queues[direction].Dequeue();
                Station S = P.NextStation;
                P.timeSpendWaiting += Model.Time - P.startedWaiting;
                T.AddPassenger(P, S);
                room--;
            }
        }

        public Line GetRandomLine()
        {
            Random rnd = new Random();
            return Lines[rnd.Next(Lines.Count)];
        }

        public int GetQueuesTotalLength()//used for statistics in forms
        {
            int count = 0;
            foreach (Queue<Passenger> q in Queues.Values)
            {
                count += q.Count;
            }
            return count;
        }

        public override void HandleEvent(Event e)
        {
            return;
        }
    }

    public class Transporter : Process
    {
        public Line Line;
        private List<(Passenger p, Station station)> passengers;
        public int Capacity;
        public int PassengersInside;
        private sbyte Dir;
        public Station Direction;
        public (Station s, int time)[] Stations;
        private int stationIndex;

        public Transporter(int id, string name, int capacity, (Station s, int time)[] S, Line L, Model M)
        {
            this.ID = id;
            this.Name = name;
            this.Capacity = capacity;
            this.Stations = S;
            this.PassengersInside = 0;
            this.passengers = new List<(Passenger p, Station station)>();
            this.Dir = 1;
            this.Direction = Stations[Stations.Length - 1].s;
            this.Line = L;
            this.Model = M;
            Event newEvent = new Event(0, this, EventType.Arrival);
            Model.ScheduleEvent(newEvent);
        }

        public override void HandleEvent(Event e)
        {
            if (stationIndex != 0 || Dir == 1)//checks if the station isnt the last in transporter life cycle
            {
                List<(Passenger p, Station station)> passengersToRemove = new List<(Passenger p, Station station)>();
                foreach (var passenger in passengers)//find passengers to remove
                {
                    if (Stations[stationIndex].s == passenger.station)
                    {
                        passengersToRemove.Add(passenger);
                        PassengersInside--;
                        passenger.p.CurStation = Stations[stationIndex].s;
                        Event passengerWakeUp = new Event(e.Time, passenger.p, EventType.WakeUp);
                        Model.ScheduleEvent(passengerWakeUp);
                    }
                }
                foreach (var passenger in passengersToRemove)//kick out passengers on their station
                {
                    passengers.Remove(passenger);
                }
                Stations[stationIndex].s.LoadPassengers(this, Capacity - PassengersInside, Direction);
            }

            if (Dir == -1 && stationIndex == 0)//This is IMPORTANT if the transporter is at the last station in its life cycle, it will not be scheduled anymore
            {
                foreach (var passenger in passengers)//kick out all passengers at the terminal
                {
                    passenger.p.CurStation = Stations[stationIndex].s;
                    Event passengerWakeUp = new Event(e.Time, passenger.p, EventType.WakeUp);
                    Model.ScheduleEvent(passengerWakeUp);
                }
                Line.RemoveTransporter(this);
                return;
            }
            if (Dir == 1)//schedule arrival at the next station
            {
                Event newEvent = new Event(Stations[stationIndex + 1].time, this, EventType.Arrival, $"to {Stations[stationIndex + Dir].s.Name}");
                Model.ScheduleEvent(newEvent);
            }
            if (Dir == -1)
            {
                Event newEvent = new Event(Stations[stationIndex].time, this, EventType.Arrival, $"to {Stations[stationIndex + Dir].s.Name}");
                Model.ScheduleEvent(newEvent);
            }

            stationIndex += Dir; // move to next station

            if (stationIndex + 1 == Stations.Length && Dir == 1)//change direction at the first terminal
            {
                this.Direction = Stations[0].s;
                Dir = -1;
            }
        }

        public void AddPassenger(Passenger P, Station S)
        {
            PassengersInside++;
            passengers.Add((P, S));
        }
    }

    public class Line : Process
    {
        //represents the entire line, for example, line A in Prague
        public List<Transporter> Transporters; //list of all transporters
        private int transporterIndex;
        public int period;//how far apart the transporters should leave
        public int Capacity;// 1200 - max number of passengers in one transporter
        public Station[] Terminals; // 0 - last station in file, 1 - first station in file
        public (Station s, int time)[] Stations; // array of stations with travel time data

        public Line(string name, string data, Model M)
        {
            Transporters = new List<Transporter>();
            string[] lines = data.Split('\n');
            this.Name = name;
            this.Model = M;
            this.period = Int32.Parse(lines[0].Trim());
            this.Capacity = Int32.Parse(lines[1].Trim());

            this.Stations = new (Station, int)[lines.Length - 4];
            this.Terminals = new Station[2];

            //this piece of code is ugly because of the reference to terminals, it's for the greater good later

            //let the model create the stations
            Model.AddStationIfPossible(lines[2].Trim(), null, null, this);
            Model.AddStationIfPossible(lines[3].Trim(), null, null, this);

            //from the model get station back and set them as terminals
            this.Terminals[0] = Model.StationByName(lines[2].Trim());
            this.Terminals[1] = Model.StationByName(lines[3].Trim());

            //cross reference the terminals
            Terminals[0].AddDirectionIfPossible(Terminals[1]);
            Terminals[1].AddDirectionIfPossible(Terminals[0]);

            //put the terminals into the line schedule
            this.Stations[0].s = Terminals[1];
            this.Stations[0].time = Int32.Parse(lines[4].Split(',')[1].Trim());
            this.Stations[lines.Length - 5].s = Terminals[0];
            this.Stations[lines.Length - 5].time = Int32.Parse(lines[lines.Length - 1].Split(',')[1].Trim());

            //for each station between terminals process them normally
            for (int i = 5; i < lines.Length - 1; i++)
            {
                string[] temp = lines[i].Split(',');
                Model.AddStationIfPossible(temp[0], Terminals[0], Terminals[1], this);
                this.Stations[i - 4].s = Model.StationByName(temp[0]);
                this.Stations[i - 4].time = Int32.Parse(temp[1].Trim());
            }
        }

        public override void HandleEvent(Event e)
        {
            switch (e.Type)
            {
                case EventType.AddTransporter:
                    AddTransporter();
                    break;
                case EventType.RemoveTransporter:
                    break;
            }
        }

        public Station GetDirection(Station from, Station to)
        {
            int fromIndex = -1;
            int toIndex = -1;
            for (int i = 0; i < Stations.Length; i++)
            {
                if (Stations[i].s == from)
                    fromIndex = i;
                if (Stations[i].s == to)
                    toIndex = i;
            }

            //if (fromIndex == toIndex || fromIndex == -1 || toIndex == -1)
            //{
            //    int y = 0;//cause error for checking
            //    int x = 10 / y;
            //    return Terminals[0];
            //}
            if (fromIndex < toIndex)
            {
                return Terminals[0];
            }
            else
            {
                return Terminals[1];
            }
        }

        public Station GetRandomStation()
        {
            Random rnd = new Random();
            return Stations[rnd.Next(Stations.Length)].s;
        }

        public void AddTransporter()//adds transporter and automatically schedules adding of another in [period] time
        {
            Transporter T = new Transporter(transporterIndex, this.Name + " " + transporterIndex, Capacity, Stations, this, this.Model);
            Transporters.Add(T);
            Event newEvent = new Event(period, this, EventType.AddTransporter);
            Model.ScheduleEvent(newEvent);
            transporterIndex++;
        }

        public void RemoveTransporter(Transporter T)
        {
            Transporters.Remove(T);
            Model.ScheduleEvent(new Event(0, this, EventType.RemoveTransporter, $" {T.Name} removed")); // just to log event
        }
    }

    public class Model
    {
        public string Name { get; set; }
        public Dictionary<string, Station> Stations { get; set; }
        public Dictionary<string, Line> Lines { get; set; }
        private int StationIndex;
        public List<Passenger> Passengers { get; set; }
        int passengerIndex;
        public EventHandler EventHandler { get; }
        public int Time; // time that the simulation is curently at
        private Form1 Form { get; set; }
        private Random rnd;
        private int totalTravelTimeInTimeUnit;
        private int removedPassengersInTimeUnit;

        public Model(string name, Form1 form)
        {
            rnd = new Random();
            Name = name;
            Lines = new Dictionary<string, Line>();
            Stations = new Dictionary<string, Station>();
            StationIndex = 0;
            Passengers = new List<Passenger>();
            passengerIndex = 0;
            EventHandler = new EventHandler();
            int Time = 0;
            Form = form;
        }

        public void AddStationIfPossible(string name, Station terminal1, Station terminal2, Line L)
        {
            if (!Stations.ContainsKey(name))
            {
                Station S = new Station(StationIndex, name, this);
                if (terminal1 != null)
                    S.AddDirectionIfPossible(terminal1);
                if (terminal2 != null)
                    S.AddDirectionIfPossible(terminal2);
                S.AddLineIfPossible(L);
                Stations.Add(name, S);
                StationIndex++;
            }
            else
            {
                Station S = StationByName(name);
                if (terminal1 != null)
                    S.AddDirectionIfPossible(terminal1);
                if (terminal2 != null)
                    S.AddDirectionIfPossible(terminal2);
                S.AddLineIfPossible(L);
            }
        }

        public void ProcessFileContent(string name, string content)
        {
            Line L = new Line(name, content, this);
            Lines.Add(name, L);
        }

        public void AddPersons(int count, Station S = null)
        {
            if (S == null)
            {
                for (int i = 0; i < count; i++)
                {
                    Passenger newPassenger = new Passenger(i, "Person " + (i + passengerIndex), GetRandomStation(), this, Time);
                    newPassenger.AddRandomStationToGo();
                    Passengers.Add(newPassenger);
                    Event E = new Event(0, newPassenger, EventType.WakeUp);
                    E.Process.HandleEvent(E);
                }
                passengerIndex += count;
                Form.addLog($"time {Time}, type addPersons, process name {Name}, added {count} persons to random stations");
                Form.logAll();
            }
            else
            {
                for (int i = 0; i < count; i++)
                {
                    Passenger newPassenger = new Passenger(i, "Person " + (i + passengerIndex), S, this, Time);
                    newPassenger.AddRandomStationToGo();
                    Passengers.Add(newPassenger);
                    Event E = new Event(0, newPassenger, EventType.WakeUp);
                    E.Process.HandleEvent(E);
                }
                passengerIndex += count;
                Form.addLog($"time {Time}, type addPersons, process name {Name}, added {count} persons to {S.Name}");
                Form.logAll();
            }
        }

        public void AddPersonsTravelingTo(int count, Station S)//across all lines conected to S adds pasengers traveling to S
        {
            for (int i = 0; i < count; i++)
            {
                Line L = S.GetRandomLine();
                Station randomStation = L.GetRandomStation();
                while (true)
                {
                    if (randomStation != S)
                        break;
                    randomStation = L.GetRandomStation();
                }
                Passenger newPassenger = new Passenger(i, "Person " + (i + passengerIndex), randomStation, this, Time);
                newPassenger.AddStationToGo(S.Name);
                Passengers.Add(newPassenger);
                Event E = new Event(0, newPassenger, EventType.WakeUp);
                E.Process.HandleEvent(E);
            }
            passengerIndex += count;
            Form.addLog($"time {Time}, type addPersons, process name {Name}, added {count} persons traveling to {S.Name}");
            Form.logAll();
        }

        public void removePerson(Passenger P)
        {
            Passengers.Remove(P);
        }

        public Station GetRandomStation()
        {
            List<string> stationKeys = new List<string>(Stations.Keys);
            string randomStationKey = stationKeys[rnd.Next(stationKeys.Count)];
            return Stations[randomStationKey];
        }

        public Station StationByName(string name)
        {
            try
            {
                return Stations[name];
            }
            catch (KeyNotFoundException ex)
            {
                MessageBox.Show($"Error: No station with name {name}. {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public void ScheduleEvent(Event e)
        {
            e.Time += Time;
            EventHandler.AddEvent(e);
        }

        public void InitializeSimulation()
        {
            List<string> linesKeys = new List<string>(Lines.Keys);
            foreach (string line in linesKeys)
            {
                Event newEvent = new Event(0, Lines[line], EventType.AddTransporter);
                ScheduleEvent(newEvent);
            }
        }

        public void NextSteps(int steps)
        {
            totalTravelTimeInTimeUnit = 0;
            removedPassengersInTimeUnit = 0;
            steps += Time;
            int previousTime = Time;
            while (Time <= steps)
            {
                if (Time != previousTime)//add line in csv file
                {
                    previousTime = Time;
                    string log = (Time - 1).ToString() + ", ";//time

                    if (removedPassengersInTimeUnit == 0)
                    {
                        log += "null, ";
                    }
                    else
                    {
                        double travelTime = totalTravelTimeInTimeUnit / removedPassengersInTimeUnit;//passengers who finished and their total time spend traveling
                        totalTravelTimeInTimeUnit = 0;
                        removedPassengersInTimeUnit = 0;
                        log += travelTime.ToString() + ", ";
                    }

                    if (Passengers.Count == 0)
                    {
                        log += "null, ";
                    }
                    else
                    {
                        double avgWaitTime = 0;//passengers and their current time spend waiting
                        foreach (Passenger P in Passengers)
                        {
                            avgWaitTime += P.timeSpendWaiting;
                        }
                        avgWaitTime /= Passengers.Count;
                        log += avgWaitTime.ToString() + ", ";
                    }

                    int curentlyWaiting = 0;//waiting and total
                    foreach (KeyValuePair<string, Station> S in Stations)
                    {
                        curentlyWaiting += S.Value.GetQueuesTotalLength();
                    }
                    log += curentlyWaiting.ToString() + ", " + Passengers.Count.ToString();
                    Form.addCSVlog(log);
                }
                if (EventHandler.CountOfEvents != 0)
                {
                    Event e = EventHandler.GetEvent();
                    Time = e.Time;
                    Form.addLog(e.getLogText());
                    e.Process.HandleEvent(e);
                }
                else//no events to schedule
                {
                    Form.addLog("SIMULATION FINISHED");
                    Form.logAll();
                    return;
                }
            }
            Form.setTime(Time);
            Form.logAll();
        }

        public void AddTravelTime(int time)//used for csv logs
        {
            totalTravelTimeInTimeUnit += time;
            removedPassengersInTimeUnit += 1;
        }
    }

    public class EventHandler
    {
        public int CountOfEvents { get; private set; }
        private PriorityQueue<Event, int> eventQueue;

        public EventHandler()
        {
            this.eventQueue = new PriorityQueue<Event, int>();
        }

        public void AddEvent(Event e)
        {
            this.CountOfEvents++;
            this.eventQueue.Enqueue(e, e.Time);
        }

        public Event GetEvent()
        {
            var firstEvent = this.eventQueue.Dequeue();
            this.CountOfEvents--;
            return firstEvent;
        }
    }
}