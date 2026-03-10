

namespace G_NET_26_OOP_6
{
    public abstract class Ticket : IPrintable, IBookable, ICloneable
    {
        private static int _counter = 0;
        private string _movieName;
        private decimal _price;

        public int TicketId { get; }
        public bool IsBooked { get; private set; }

        public string MovieName
        {
            get => _movieName;
            set { if (!string.IsNullOrWhiteSpace(value)) _movieName = value; }
        }

        public decimal Price
        {
            get => _price;
            set { if (value > 0) _price = value; }
        }

        protected Ticket(string movieName, decimal price)
        {
            _counter++;
            TicketId = _counter;
            MovieName = movieName;
            Price = price;
            IsBooked = false;
        }

        public abstract decimal FinalPrice();

        public abstract void Print();

        public bool Book()
        {
            if (IsBooked)
            {
                Console.WriteLine($"[Ticket #{TicketId}] is already booked.");
                return false;
            }
            IsBooked = true;
            return true;
        }

        public bool Cancel()
        {
            if (!IsBooked)
            {
                Console.WriteLine($"[Ticket #{TicketId}] is not booked — nothing to cancel.");
                return false;
            }
            IsBooked = false;
            return true;
        }

        public string Label() => $"{MovieName} — Final: {FinalPrice():F2}";

        public static int GetTotalTickets() => _counter;

        public abstract object Clone();

        public override string ToString() => $"Ticket #{TicketId} | {MovieName} | Price: {Price} | Final: {FinalPrice():F2} | Booked: {(IsBooked ? "Yes" : "No")}";
    }
}
