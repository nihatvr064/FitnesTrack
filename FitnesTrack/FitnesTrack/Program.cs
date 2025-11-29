namespace FitnesTrack
{


    class Program
    {
        static void Main(string[] args)
        {
            Fitnes basic = new FitnesTrack("Basic Model");
            Fitnes pro = new FitnesTrackPro("Nihat's Pro Tracker");


            basic.AddUsers("Medina");
            basic.AddUsers("Aliye");
            basic.TrackSteps(10000);
            basic.TrackSteps(60000);
            Activity morningRun = new Running("Morning Run", 30);
            morningRun.CalculateCalories();
            basic.SetCurrentActivity(morningRun);
            basic.PrintInfo();
            basic.PrintInfo();
            var k = new string('-', 20);
            Console.WriteLine(k);

            pro.AddUsers("Ibrahim");
            pro.AddUsers("Emin");
            pro.AddUsers("Fuad");
            pro.AddUsers("Gulu");
            pro.AddUsers("Nezrin");
            pro.AddUsers("Renat");
            pro.TrackSteps(80000);
            pro.TrackSteps(15000);
            pro.TrackSteps(120000);
            Activity cycling = new Cycling("Evening Ride", 45);
            cycling.CalculateCalories();
            pro.SetCurrentActivity(cycling);
            pro.DeleteUser("Aysel");
            pro.PrintInfo();
        }
    }

}
