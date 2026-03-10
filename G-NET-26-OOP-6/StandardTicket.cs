namespace G_NET_26_OOP_6
{
    public class StandardTicket : Ticket
    {
        public string SeatNumber { get; set; }

        public StandardTicket(string movieName, decimal price, string seatNumber): base(movieName, price)
        {
            SeatNumber = seatNumber;
        }

        public override decimal FinalPrice() => Price + (Price * 0.14m);

        public override void Print()
        {
            Console.WriteLine($"[Ticket #{TicketId}] {MovieName} | Standard | Seat: {SeatNumber} | Price: {Price} | Final: {FinalPrice():F2} | Booked: {(IsBooked ? "Yes" : "No")}");
        }

        public override object Clone() => new StandardTicket(MovieName, Price, SeatNumber);

        public override string ToString() => base.ToString() + $" | Seat: {SeatNumber}";
    }
}
