namespace G_NET_26_OOP_6
{
    public partial class Cinema
    {
        private Ticket[] _tickets = new Ticket[20];
        private Projector _projector;

        public string CinemaName { get; }

        public Cinema(string cinemaName, string projectorModel)
        {
            CinemaName = cinemaName;
            _projector = new Projector(projectorModel);
        }

        public bool AddTicket(Ticket t)
        {
            for (int i = 0; i < _tickets.Length; i++)
            {
                if (_tickets[i] == null)
                {
                    _tickets[i] = t;
                    return true;
                }
            }
            Console.WriteLine("Cinema is full. Cannot add more tickets.");
            return false;
        }

        public bool BookTicket(int ticketId)
        {
            foreach (var t in _tickets)
                if (t != null && t.TicketId == ticketId)
                    return t.Book();

            Console.WriteLine($"Ticket #{ticketId} not found.");
            return false;
        }

        public bool CancelTicket(int ticketId)
        {
            foreach (var t in _tickets)
                if (t != null && t.TicketId == ticketId)
                    return t.Cancel();

            Console.WriteLine($"Ticket #{ticketId} not found.");
            return false;
        }

        public void OpenCinema()
        {
            Console.WriteLine("=== Cinema Opened ===");
            _projector.Start();
        }

        public void CloseCinema()
        {
            _projector.Stop();
            Console.WriteLine("=== Cinema Closed ===");
        }

        public override string ToString() => $"Cinema: {CinemaName} | {_projector}";
    }
}
