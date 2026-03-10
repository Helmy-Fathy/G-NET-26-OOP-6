namespace G_NET_26_OOP_6
{
    public class Projector
    {
        public string Model { get; }
        public bool IsRunning { get; private set; }

        public Projector(string model)
        {
            Model = model;
            IsRunning = false;
        }

        public void Start()
        {
            IsRunning = true;
            Console.WriteLine("Projector ON");
        }

        public void Stop()
        {
            IsRunning = false;
            Console.WriteLine("Projector OFF");
        }

        public override string ToString() => $"Projector [{Model}] — {(IsRunning ? "ON" : "OFF")}";
    }

}
