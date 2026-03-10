namespace G_NET_26_OOP_6
{
    public class IMAXTicket : Ticket
    {
        private bool _is3D;

        public bool Is3D
        {
            get => _is3D;
            set
            {
                if (_is3D == value) return;
                Price += value ? 30m : -30m;
                _is3D = value;
            }
        }

        public IMAXTicket(string movieName, decimal price, bool is3D): base(movieName, price)
        {
            Is3D = is3D;
        }

        public override decimal FinalPrice() => Price + (Price * 0.14m);

        public override void Print()
        {
            Console.WriteLine(
                $"[Ticket #{TicketId}] {MovieName} | IMAX | 3D: {(Is3D ? "Yes" : "No")} " +
                $"| Price: {Price} | Final: {FinalPrice():F2} | Booked: {(IsBooked ? "Yes" : "No")}");
        }

        public override object Clone()
        {
            decimal basePrice = Is3D ? Price - 30m : Price;
            return new IMAXTicket(MovieName, basePrice, Is3D);
        }

        public override string ToString() => base.ToString() + $" | IMAX 3D: {(Is3D ? "Yes" : "No")}";
    }
}
