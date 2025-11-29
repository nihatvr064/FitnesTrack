namespace FitnesTrack
{
    abstract class Activity
    {
        public string ActivityName { get; set; }
        public int Duration { get; set; }
        public int CaloriesBurned { get; protected set; }

        protected Activity(string activityName, int duration)
        {
            ActivityName = activityName;
            Duration = duration;
        }

        public abstract void CalculateCalories();
    }
    class Running : Activity
    {
        public Running(string name, int duration) : base(name, duration)
        {
        }

        public override void CalculateCalories()
        {
            CaloriesBurned = Duration * 10;
            Console.WriteLine($"Running '{ActivityName}' burned {CaloriesBurned} calories in {Duration} minutes.");
        }
    }

    class Cycling : Activity
    {
        public Cycling(string name, int duration) : base(name, duration)
        {
        }

        public override void CalculateCalories()
        {
            CaloriesBurned = Duration * 8;
            Console.WriteLine($"Cycling '{ActivityName}' burned {CaloriesBurned} calories in {Duration} minutes.");
        }
    }
    abstract class Fitnes
    {
        protected int UserIndex = 0;

        public string DeviceName { get; set; }
        public int BatteryLife { get; set; }
        public int TotalSteps { get; set; }
        public string[] Users { get; set; }

        protected Activity CurrentActivity;

        protected Fitnes(string deviceName)
        {
            DeviceName = deviceName;
        }

        public abstract void TrackSteps(int totalSteps);
        public abstract void AddUsers(string user);
        public void DeleteUser(string user)
        {
            bool found = false;

            for (int i = 0; i < UserIndex; i++)
            {
                if (Users[i] == user)
                {
                    found = true;
                    for (int j = i; j < UserIndex - 1; j++)
                    {
                        Users[j] = Users[j + 1];
                    }

                    Users[UserIndex - 1] = null;
                    UserIndex--;

                    Console.WriteLine($"User {user} has been deleted.");
                    break;
                }
            }

            if (!found)
                Console.WriteLine("User not found. No user was deleted.");
        }

        public void SetCurrentActivity(Activity activity)
        {
            CurrentActivity = activity;
            Console.WriteLine($"Current activity set to: {activity.ActivityName}");
        }

        public void PrintInfo()
        {
            Console.WriteLine($"FitTrack Pro '{DeviceName}'");
            Console.WriteLine($"Battery: {BatteryLife} hours");
            Console.WriteLine($"Total steps: {TotalSteps}");
            Console.WriteLine($"Users count: {UserIndex}");

            if (CurrentActivity != null)
                Console.WriteLine($"Current Activity: {CurrentActivity.ActivityName} ({CurrentActivity.Duration} min)");
            else
                Console.WriteLine("No current activity selected.");
        }
    }

    class FitnesTrack : Fitnes
    {
        public FitnesTrack(string deviceName) : base(deviceName)
        {
            BatteryLife = 24;
            TotalSteps = 0;
            Users = new string[3];
        }

        public override void AddUsers(string user)                    
        {
            if (UserIndex >= Users.Length)
            {
                Console.WriteLine("Cannot add more users. The limit of 3 users has been reached.");
                return;
            }

            Users[UserIndex] = user;
            UserIndex++;
            Console.WriteLine($"User {user} has been added.");
        }

        public override void TrackSteps(int totalSteps)
        {
            if (totalSteps >= 1 && totalSteps <= 50000)
            {
                TotalSteps += totalSteps;
                Console.WriteLine($"Tracked {totalSteps} steps. Total steps: {TotalSteps}.");
            }
            else
                Console.WriteLine("Invalid number of steps. Please enter a value between 1 and 50,000.");
        }
    }

    class FitnesTrackPro : Fitnes
{
    public FitnesTrackPro(string deviceName) : base(deviceName)
    {
        BatteryLife = 48;
        TotalSteps = 0;
        Users = new string[5];
    }

    public override void AddUsers(string user)
    {
        if (UserIndex >= Users.Length)
        {
            Console.WriteLine("Cannot add more users. The limit of 5 users has been reached.");
            return;
        }

        Users[UserIndex] = user;
        UserIndex++;
        Console.WriteLine($"User {user} has been added.");
    }

    public override void TrackSteps(int totalSteps)
    {
        if (totalSteps >= 1 && totalSteps <= 100000)
        {
            TotalSteps += totalSteps;
            Console.WriteLine($"Tracked {totalSteps} steps. Total steps: {TotalSteps}.");
        }
        else
            Console.WriteLine("Invalid number of steps. Please enter a value between 1 and 100,000.");
    }
}
}