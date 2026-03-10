

namespace G_NET_26_OOP_6
{
    public class VIPTicket : Ticket
    {
        public bool LoungeAccess { get; set; }
        public decimal ServiceFee { get; } = 50m;

        public VIPTicket(string movieName, decimal price, bool loungeAccess): base(movieName, price)
        {
            LoungeAccess = loungeAccess;
        }

        public override decimal FinalPrice() => (Price + ServiceFee) * 1.14m;

        public override void Print()
        {
            Console.WriteLine(
                $"[Ticket #{TicketId}] {MovieName} | VIP | Lounge: {(LoungeAccess ? "Yes" : "No")} " +
                $"| Fee: {ServiceFee} | Price: {Price} | Final: {FinalPrice():F2} | Booked: {(IsBooked ? "Yes" : "No")}");
        }

        public override object Clone() => new VIPTicket(MovieName, Price, LoungeAccess);

        public override string ToString() => base.ToString() + $" | Lounge: {(LoungeAccess ? "Yes" : "No")} | Service Fee: {ServiceFee}";
    }
}
