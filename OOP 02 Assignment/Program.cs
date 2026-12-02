namespace OOP_02_Assignment
{
    internal class Program
    {
        static bool isParsed;
        static void ReadBaseData(out string trackingCode, out string description, out decimal weight, out decimal deliveryFee, out DeliveryAddress destination)
        {
            
            Console.Write("TrackingCode: ");
            trackingCode = Console.ReadLine();
            Console.Write("Description: ");
            description = Console.ReadLine();
            do
            {
                Console.Write("Weight:");
                isParsed = decimal.TryParse(Console.ReadLine(), out weight);
            } while (!isParsed);
            do
            {
                Console.Write("DeliveryFee:");
                isParsed = decimal.TryParse(Console.ReadLine(), out deliveryFee);
            } while (!isParsed);
            Console.Write("City:");
            string? city = Console.ReadLine();

            Console.Write("Street: ");
            string? street = Console.ReadLine();

            int buildingNumber;
            do
            {
                Console.Write("Building Number: ");
                isParsed = int.TryParse(Console.ReadLine(), out buildingNumber);
            } while (!isParsed);

            destination = new DeliveryAddress(city!, street!, buildingNumber);

        }
        static StandardShipment CreateStandardShipment()
        {
            Console.WriteLine("=== Enter Standard Shipment Data ===");
            ReadBaseData(out string trackingCode, out string description, out decimal weight, out decimal deliveryFee, out DeliveryAddress destination);
            return new StandardShipment(trackingCode, description, weight, deliveryFee, destination);
        }
        static ExpressShipment CreateExpressShipment()
        {
            Console.WriteLine("\n=== Enter Express Shipment Data ===");
            ReadBaseData(out string trackingCode, out string description, out decimal weight, out decimal deliveryFee, out DeliveryAddress destination);
            decimal extraFee;
            
            do
            {
                Console.Write("Enter ExtraFee:");
                isParsed = decimal.TryParse(Console.ReadLine(), out extraFee);
            } while (!isParsed);
            return new ExpressShipment(trackingCode, description, weight, deliveryFee, destination, extraFee);
        }
        static InternationalShipment CreateInternationalShipment()
        {
            Console.WriteLine("\n=== Enter International Shipment Data ===");
            ReadBaseData(out string trackingCode, out string description, out decimal weight, out decimal deliveryFee, out DeliveryAddress destination);
         string destinationCountry;
         decimal customsFee;
         Console.Write("Enter the DestinationCountry: ");
            destinationCountry = Console.ReadLine()!;
         do
         {
          Console.Write("Enter CustomsFee:");
          isParsed = decimal.TryParse(Console.ReadLine(), out customsFee);
         } while (!isParsed);
            return new InternationalShipment(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee);

        }

        static void Main(string[] args)
        {
            #region Q01
            //Answer the following questions:
            //a) What is the difference between a class and a struct?

            // Value Type: Class ==> Reference type - Struct ==> Value type
            // Stored in: Class ==> Heap - Struct ==> Stack
            //Assignment: Class ==> Copies the reference - Stack ==> Copies the vlaue
            //Default CTOR: Class ==> Provided if none defiend - stack==> Always exists parameterless CTOR
            // Class ==> Can be Null - Struct ==> Cannot be null

            //b) Why are classes more suitable than structs for large applications?
            // Classes best for modeling real world entities :
            // They support inheritance which is essential for organizing complex related object hierarchies.
            //They use reference semantics avoiding the overhead of copying large amounts of data when passed around.
            #endregion

            #region Q02
            //Consider the following code:
            //a) Which class is the parent class? 
            // Answer ==> shipment class
            //b) Which class is the child class?
            // Answer ==> ExpressShipment class
            //c) What members are inherited by ExpressShipment?
            // Answer ==> The public property "TrackingCode"
            //d) Why is inheritance better than duplicating the same code in multiple classes?
            //because it centralizes shared behavior in a parent class so updates happen in one place instead of across many copies.
            #endregion

            DeliveryCenter deliveryCenter = new DeliveryCenter();
            Console.WriteLine("Enter Delivery Center Name: ");
            deliveryCenter.CenterName = Console.ReadLine()!;
            StandardShipment standardShipment = CreateStandardShipment();
            ExpressShipment expressShipment= CreateExpressShipment();
            InternationalShipment internationalShipment= CreateInternationalShipment();
            deliveryCenter.AddShipment(standardShipment);
            deliveryCenter.AddShipment(expressShipment);
            deliveryCenter.AddShipment(internationalShipment);

            Console.Clear();
            Console.WriteLine("====================================");
            Console.WriteLine($"Delivery Center: {deliveryCenter.CenterName}");
            Console.WriteLine("====================================");
            for (int i = 0; i < 3; i++)
            {
                deliveryCenter[i].PrintShipment();
            }

            Console.Write("Enter a tracking code to search: ");
            string? searchCode = Console.ReadLine();
            Shipment? foundShipment = deliveryCenter[searchCode!];

            if (foundShipment != null)
            {
                Console.WriteLine("Shipment Found:");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }
            Console.Write("Enter a tracking code to remove: ");
            string? removercode = Console.ReadLine();
            if (deliveryCenter.RemoveShipment(removercode!))
            {
                Console.WriteLine("Shipment removed successfully.");
            }
            else
            {
                Console.WriteLine("Shipment not found, nothing removed.");
            }

            Console.WriteLine("--- Remaining Shipments ---");
            deliveryCenter.PrintAllShipments();

        }
    }
}
