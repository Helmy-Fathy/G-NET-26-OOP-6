namespace G_NET_26_OOP_6
{
    public static class TicketExtensions
    {
        public static string ToReceipt(this Ticket ticket)
        {
            string typeName = ticket.GetType().Name;
            string status = ticket.IsBooked ? "Booked" : "Not Booked";

            return $"=========== RECEIPT ===========\n" +
                   $"  Movie    : {ticket.MovieName}\n" +
                   $"  Type     : {typeName}\n" +
                   $"  Price    : {ticket.Price}\n" +
                   $"  Final    : {ticket.FinalPrice():F2}\n" +
                   $"  Status   : {status}\n" +
                   $"==============================";
        }

        public static decimal TotalRevenue(this Ticket[] tickets)
        {
            decimal total = 0;
            foreach (var t in tickets)
                if (t != null) total += t.FinalPrice();
            return total;
        }
    }

}
