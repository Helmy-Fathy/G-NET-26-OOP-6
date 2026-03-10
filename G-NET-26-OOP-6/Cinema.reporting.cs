namespace G_NET_26_OOP_6
{
    public partial class Cinema
    {
        public void PrintAllTickets()
        {
            Console.WriteLine("\n--- All Tickets (from Cinema.Reporting) ---");
            foreach (Ticket t in _tickets)
            {
                if (t != null)
                    t.Print();   
            }
        }

        public int CountBooked()
        {
            int count = 0;
            foreach (var t in _tickets)
                if (t != null && t.IsBooked) count++;
            return count;
        }

        public decimal TotalRevenue()
        {
            decimal total = 0;
            foreach (var t in _tickets)
                if (t != null) total += t.FinalPrice();
            return total;
        }

        public void PrintStats()
        {
            Console.WriteLine($"\n--- Cinema Stats ---");
            Console.WriteLine($"Total Tickets : {Ticket.GetTotalTickets()}");
            Console.WriteLine($"Booked        : {CountBooked()}");
            Console.WriteLine($"Total Revenue : {TotalRevenue():F2}");
        }
    }
}
